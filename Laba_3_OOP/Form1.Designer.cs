namespace Laba_3_OOP
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Все контролы формы. Сделал чтобы расположение было удобное и читаемое.
        private Label labelSource;
        private TextBox textBoxSource;
        private Button buttonBrowseSource;

        private Label labelTarget;
        private TextBox textBoxTarget;
        private Button buttonBrowseTarget;
        private CheckBox checkBoxInPlace;

        private Button buttonStart;
        private Button buttonCancel;
        private Button buttonGenerate;

        private ProgressBar progressBar;
        private Label labelStatus;
        private TextBox textBoxLog;

        private void InitializeComponent()
        {
            this.labelSource = new Label();
            this.textBoxSource = new TextBox();
            this.buttonBrowseSource = new Button();
            this.labelTarget = new Label();
            this.textBoxTarget = new TextBox();
            this.buttonBrowseTarget = new Button();
            this.checkBoxInPlace = new CheckBox();
            this.buttonStart = new Button();
            this.buttonCancel = new Button();
            this.buttonGenerate = new Button();
            this.progressBar = new ProgressBar();
            this.labelStatus = new Label();
            this.textBoxLog = new TextBox();

            // labelSource — подпись для строки исходной папки
            this.labelSource.AutoSize = true;
            this.labelSource.Location = new System.Drawing.Point(12, 15);
            this.labelSource.Text = "Папка с .txt-файлами (Windows-1251):";

            // textBoxSource — путь к исходной папке
            this.textBoxSource.Location = new System.Drawing.Point(12, 35);
            this.textBoxSource.Size = new System.Drawing.Size(580, 23);
            this.textBoxSource.ReadOnly = true;

            // buttonBrowseSource — кнопка "обзор" для исходной папки
            this.buttonBrowseSource.Location = new System.Drawing.Point(598, 34);
            this.buttonBrowseSource.Size = new System.Drawing.Size(180, 25);
            this.buttonBrowseSource.Text = "Выбрать папку...";
            this.buttonBrowseSource.Click += new EventHandler(this.buttonBrowseSource_Click);

            // checkBoxInPlace — галочка "перезаписать на месте"
            this.checkBoxInPlace.AutoSize = true;
            this.checkBoxInPlace.Location = new System.Drawing.Point(12, 70);
            this.checkBoxInPlace.Text = "Перезаписать исходные файлы (без отдельной папки)";
            this.checkBoxInPlace.CheckedChanged += new EventHandler(this.checkBoxInPlace_CheckedChanged);

            // labelTarget — подпись для целевой папки
            this.labelTarget.AutoSize = true;
            this.labelTarget.Location = new System.Drawing.Point(12, 95);
            this.labelTarget.Text = "Папка для результата (UTF-8):";

            // textBoxTarget — путь к целевой папке
            this.textBoxTarget.Location = new System.Drawing.Point(12, 115);
            this.textBoxTarget.Size = new System.Drawing.Size(580, 23);
            this.textBoxTarget.ReadOnly = true;

            // buttonBrowseTarget — кнопка "обзор" для целевой папки
            this.buttonBrowseTarget.Location = new System.Drawing.Point(598, 114);
            this.buttonBrowseTarget.Size = new System.Drawing.Size(180, 25);
            this.buttonBrowseTarget.Text = "Выбрать папку...";
            this.buttonBrowseTarget.Click += new EventHandler(this.buttonBrowseTarget_Click);

            // buttonStart — кнопка запуска конвертации
            this.buttonStart.Location = new System.Drawing.Point(12, 155);
            this.buttonStart.Size = new System.Drawing.Size(180, 35);
            this.buttonStart.Text = "Конвертировать";
            this.buttonStart.Click += new EventHandler(this.buttonStart_Click);

            // buttonCancel — кнопка отмены
            this.buttonCancel.Location = new System.Drawing.Point(200, 155);
            this.buttonCancel.Size = new System.Drawing.Size(180, 35);
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Enabled = false;
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // buttonGenerate — открыть форму генерации тестовых файлов
            this.buttonGenerate.Location = new System.Drawing.Point(598, 155);
            this.buttonGenerate.Size = new System.Drawing.Size(180, 35);
            this.buttonGenerate.Text = "Сгенерировать тестовые файлы";
            this.buttonGenerate.Click += new EventHandler(this.buttonGenerate_Click);

            // progressBar — полоса прогресса
            this.progressBar.Location = new System.Drawing.Point(12, 205);
            this.progressBar.Size = new System.Drawing.Size(766, 25);

            // labelStatus — текстовый статус (например "5 / 100")
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(12, 240);
            this.labelStatus.Text = "Готов к работе";

            // textBoxLog — лог обработки
            this.textBoxLog.Location = new System.Drawing.Point(12, 265);
            this.textBoxLog.Size = new System.Drawing.Size(766, 175);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.ScrollBars = ScrollBars.Vertical;
            this.textBoxLog.ReadOnly = true;
            this.textBoxLog.Font = new System.Drawing.Font("Consolas", 9F);

            // Form1 — настройки самой формы
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 455);
            this.Text = "Лаба №3 — Конвертер кодировок (Windows-1251 → UTF-8)";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Добавляем контролы на форму
            this.Controls.Add(this.labelSource);
            this.Controls.Add(this.textBoxSource);
            this.Controls.Add(this.buttonBrowseSource);
            this.Controls.Add(this.checkBoxInPlace);
            this.Controls.Add(this.labelTarget);
            this.Controls.Add(this.textBoxTarget);
            this.Controls.Add(this.buttonBrowseTarget);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.textBoxLog);
        }

        #endregion
    }
}
