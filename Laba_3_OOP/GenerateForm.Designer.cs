namespace Laba_3_OOP
{
    partial class GenerateForm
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

        // Контролы формы генерации
        private Label labelFolder;
        private TextBox textBoxFolder;
        private Button buttonBrowse;

        private Label labelCount;
        private NumericUpDown numCount;

        private Label labelLines;
        private NumericUpDown numLines;

        private Button buttonGenerate;
        private Button buttonCancel;

        private ProgressBar progressBar;
        private Label labelStatus;

        private void InitializeComponent()
        {
            this.labelFolder = new Label();
            this.textBoxFolder = new TextBox();
            this.buttonBrowse = new Button();
            this.labelCount = new Label();
            this.numCount = new NumericUpDown();
            this.labelLines = new Label();
            this.numLines = new NumericUpDown();
            this.buttonGenerate = new Button();
            this.buttonCancel = new Button();
            this.progressBar = new ProgressBar();
            this.labelStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLines)).BeginInit();

            // labelFolder — подпись для папки
            this.labelFolder.AutoSize = true;
            this.labelFolder.Location = new System.Drawing.Point(12, 15);
            this.labelFolder.Text = "Папка для генерации файлов:";

            // textBoxFolder — путь к папке
            this.textBoxFolder.Location = new System.Drawing.Point(12, 35);
            this.textBoxFolder.Size = new System.Drawing.Size(380, 23);
            this.textBoxFolder.ReadOnly = true;

            // buttonBrowse — кнопка обзора
            this.buttonBrowse.Location = new System.Drawing.Point(398, 34);
            this.buttonBrowse.Size = new System.Drawing.Size(110, 25);
            this.buttonBrowse.Text = "Обзор...";
            this.buttonBrowse.Click += new EventHandler(this.buttonBrowse_Click);

            // labelCount — подпись "сколько файлов"
            this.labelCount.AutoSize = true;
            this.labelCount.Location = new System.Drawing.Point(12, 75);
            this.labelCount.Text = "Количество файлов:";

            // numCount — число файлов для генерации
            this.numCount.Location = new System.Drawing.Point(150, 73);
            this.numCount.Size = new System.Drawing.Size(80, 23);
            this.numCount.Minimum = 1;
            this.numCount.Maximum = 10000;
            this.numCount.Value = 50;

            // labelLines — подпись "строк в файле"
            this.labelLines.AutoSize = true;
            this.labelLines.Location = new System.Drawing.Point(260, 75);
            this.labelLines.Text = "Строк в файле:";

            // numLines — число строк в одном файле
            this.numLines.Location = new System.Drawing.Point(370, 73);
            this.numLines.Size = new System.Drawing.Size(80, 23);
            this.numLines.Minimum = 1;
            this.numLines.Maximum = 100000;
            this.numLines.Value = 100;

            // buttonGenerate — кнопка запуска
            this.buttonGenerate.Location = new System.Drawing.Point(12, 110);
            this.buttonGenerate.Size = new System.Drawing.Size(150, 35);
            this.buttonGenerate.Text = "Сгенерировать";
            this.buttonGenerate.Click += new EventHandler(this.buttonGenerate_Click);

            // buttonCancel — кнопка отмены
            this.buttonCancel.Location = new System.Drawing.Point(170, 110);
            this.buttonCancel.Size = new System.Drawing.Size(150, 35);
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Enabled = false;
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 160);
            this.progressBar.Size = new System.Drawing.Size(496, 25);

            // labelStatus
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(12, 195);
            this.labelStatus.Text = "Готов к генерации";

            // GenerateForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 230);
            this.Text = "Генерация тестовых файлов в Windows-1251";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            this.Controls.Add(this.labelFolder);
            this.Controls.Add(this.textBoxFolder);
            this.Controls.Add(this.buttonBrowse);
            this.Controls.Add(this.labelCount);
            this.Controls.Add(this.numCount);
            this.Controls.Add(this.labelLines);
            this.Controls.Add(this.numLines);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.labelStatus);

            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLines)).EndInit();
        }
    }
}
