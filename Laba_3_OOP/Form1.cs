namespace Laba_3_OOP
{
    // Главная форма приложения. Связывает интерфейс с классом-конвертером.
    public partial class Form1 : Form
    {
        // Конвертер живёт всё время жизни формы — внутри он stateless, можно так.
        private readonly EncodingConverter _converter = new();

        // Источник отмены — пересоздаём перед каждым запуском, иначе после Cancel
        // токен останется "сгоревшим" и второй запуск сразу прервётся.
        private CancellationTokenSource? _cts;

        public Form1()
        {
            InitializeComponent();
        }

        // Кнопка "Выбрать папку..." для исходной папки
        private void buttonBrowseSource_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            dialog.Description = "Выберите папку с .txt-файлами в кодировке Windows-1251";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxSource.Text = dialog.SelectedPath;
            }
        }

        // Кнопка "Выбрать папку..." для целевой папки
        private void buttonBrowseTarget_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            dialog.Description = "Выберите папку для сохранения файлов в UTF-8";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxTarget.Text = dialog.SelectedPath;
            }
        }

        // Если включили "перезаписать на месте" — поле и кнопка для целевой папки не нужны.
        private void checkBoxInPlace_CheckedChanged(object? sender, EventArgs e)
        {
            bool inPlace = checkBoxInPlace.Checked;
            textBoxTarget.Enabled = !inPlace;
            buttonBrowseTarget.Enabled = !inPlace;
            if (inPlace)
            {
                textBoxTarget.Text = string.Empty;
            }
        }

        // Запуск конвертации — основной обработчик
        private async void buttonStart_Click(object? sender, EventArgs e)
        {
            // Простейшие проверки ввода — без них пользователь может запустить вхолостую.
            if (string.IsNullOrWhiteSpace(textBoxSource.Text) || !Directory.Exists(textBoxSource.Text))
            {
                MessageBox.Show("Сначала выбери исходную папку.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? target = checkBoxInPlace.Checked ? null : textBoxTarget.Text;
            if (!checkBoxInPlace.Checked && string.IsNullOrWhiteSpace(target))
            {
                MessageBox.Show("Укажи папку для результата или поставь галочку 'перезаписать на месте'.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Если галочки нет и пути совпадают — это по сути та же "in place", но
            // через временный файл. Чтобы не путаться, лучше попросить пользователя выбрать.
            if (!checkBoxInPlace.Checked &&
                string.Equals(textBoxSource.Text, target, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Целевая папка совпадает с исходной. Поставь галочку 'перезаписать на месте' " +
                    "или выбери другую папку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Готовим UI к работе: блокируем настройки, разрешаем "Отмена".
            SetUiBusy(true);
            textBoxLog.Clear();
            progressBar.Value = 0;
            progressBar.Maximum = 100;
            labelStatus.Text = "Работаю...";

            // Создаём свежий токен отмены для этого запуска.
            _cts = new CancellationTokenSource();

            // Создаём прогресс-репортер. IProgress сам пробрасывает вызовы в UI-поток,
            // если создан в UI-потоке — поэтому можно спокойно трогать контролы.
            var progress = new Progress<ProgressInfo>(OnProgress);

            try
            {
                var result = await _converter.ConvertDirectoryAsync(
                    textBoxSource.Text,
                    target,
                    progress,
                    _cts.Token);

                // Финальный отчёт после успешного завершения.
                AppendLog("------------------------------------------");
                AppendLog($"Готово. Всего: {result.Total}, успех: {result.Success}, ошибок: {result.Failed}.");
                labelStatus.Text = $"Готово: {result.Success}/{result.Total}";

                MessageBox.Show($"Обработка завершена.\nВсего файлов: {result.Total}\n" +
                    $"Успешно: {result.Success}\nОшибок: {result.Failed}",
                    "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                // Пользователь нажал "Отмена" — это штатная ситуация, не ошибка.
                AppendLog("------------------------------------------");
                AppendLog("Операция отменена пользователем.");
                labelStatus.Text = "Отменено";
            }
            catch (Exception ex)
            {
                // Что-то пошло совсем не так — показываем сообщение.
                AppendLog($"Критическая ошибка: {ex.Message}");
                labelStatus.Text = "Ошибка";
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // В любом случае возвращаем UI в нормальное состояние.
                SetUiBusy(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        // Кнопка "Отмена" — просто говорим токену "хватит".
        private void buttonCancel_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            buttonCancel.Enabled = false;
            labelStatus.Text = "Отменяю...";
        }

        // Открывает форму генерации тестовых файлов.
        private void buttonGenerate_Click(object? sender, EventArgs e)
        {
            using var form = new GenerateForm();
            form.ShowDialog(this);
        }

        // Метод-приёмник прогресса — обновляет прогрессбар, статус и лог.
        // Вызывается уже в UI-потоке благодаря Progress<T>.
        private void OnProgress(ProgressInfo info)
        {
            if (info.Total > 0)
            {
                progressBar.Maximum = info.Total;
                progressBar.Value = Math.Min(info.Processed, info.Total);
                labelStatus.Text = $"Обработано: {info.Processed} / {info.Total}";
            }
            if (!string.IsNullOrEmpty(info.Message))
            {
                AppendLog(info.Message);
            }
        }

        // Просто добавляет строку в лог. Auto-scroll вниз.
        private void AppendLog(string line)
        {
            textBoxLog.AppendText(line + Environment.NewLine);
        }

        // Включает/выключает контролы во время работы.
        // Чтобы пользователь не мог запустить второй раз пока первый ещё идёт.
        private void SetUiBusy(bool busy)
        {
            buttonStart.Enabled = !busy;
            buttonBrowseSource.Enabled = !busy;
            buttonBrowseTarget.Enabled = !busy && !checkBoxInPlace.Checked;
            checkBoxInPlace.Enabled = !busy;
            buttonGenerate.Enabled = !busy;
            buttonCancel.Enabled = busy;
        }
    }
}
