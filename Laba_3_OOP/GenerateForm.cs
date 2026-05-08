namespace Laba_3_OOP
{
    // Форма для генерации тестовых .txt-файлов в кодировке windows-1251.
    // Открывается из главной формы по кнопке "Сгенерировать тестовые файлы".
    public partial class GenerateForm : Form
    {
        private readonly TestFileGenerator _generator = new();
        private CancellationTokenSource? _cts;

        public GenerateForm()
        {
            InitializeComponent();
        }

        // Кнопка выбора папки куда генерировать
        private void buttonBrowse_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            dialog.Description = "Выберите папку для тестовых файлов";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxFolder.Text = dialog.SelectedPath;
            }
        }

        // Запуск генерации
        private async void buttonGenerate_Click(object? sender, EventArgs e)
        {
            // Проверяем что выбрали папку
            if (string.IsNullOrWhiteSpace(textBoxFolder.Text))
            {
                MessageBox.Show("Выбери папку для генерации.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int count = (int)numCount.Value;
            int lines = (int)numLines.Value;

            SetUiBusy(true);
            progressBar.Value = 0;
            progressBar.Maximum = count;
            labelStatus.Text = "Генерирую...";

            _cts = new CancellationTokenSource();
            var progress = new Progress<ProgressInfo>(OnProgress);

            try
            {
                await _generator.GenerateAsync(textBoxFolder.Text, count, lines, progress, _cts.Token);
                labelStatus.Text = $"Готово: {count} файлов";
                MessageBox.Show($"Сгенерировано {count} файлов в папке\n{textBoxFolder.Text}",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                labelStatus.Text = "Отменено";
            }
            catch (Exception ex)
            {
                labelStatus.Text = "Ошибка";
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void buttonCancel_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            buttonCancel.Enabled = false;
            labelStatus.Text = "Отменяю...";
        }

        private void OnProgress(ProgressInfo info)
        {
            if (info.Total > 0)
            {
                progressBar.Maximum = info.Total;
                progressBar.Value = Math.Min(info.Processed, info.Total);
                labelStatus.Text = $"Создано: {info.Processed} / {info.Total}";
            }
        }

        private void SetUiBusy(bool busy)
        {
            buttonGenerate.Enabled = !busy;
            buttonBrowse.Enabled = !busy;
            numCount.Enabled = !busy;
            numLines.Enabled = !busy;
            buttonCancel.Enabled = busy;
        }
    }
}
