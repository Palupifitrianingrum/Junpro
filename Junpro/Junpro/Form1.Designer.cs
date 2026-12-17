namespace Junpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl = new Label();
            textBox1 = new TextBox();
            lblTitle = new Label();
            labelTitle = new Label();
            gbDev = new GroupBox();
            cbStatus = new ComboBox();
            cbProyek = new ComboBox();
            tbDev = new TextBox();
            lblStatus = new Label();
            lblProyek = new Label();
            lblDev = new Label();
            gbKinerja = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            textBox3 = new TextBox();
            tbFitur = new TextBox();
            lblBug = new Label();
            lblFitur = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            groupBox1 = new GroupBox();
            dgPerform = new DataGridView();
            gbDev.SuspendLayout();
            gbKinerja.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgPerform).BeginInit();
            SuspendLayout();
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.BorderStyle = BorderStyle.FixedSingle;
            lbl.Location = new Point(29, 60);
            lbl.Name = "lbl";
            lbl.Size = new Size(41, 17);
            lbl.TabIndex = 0;
            lbl.Text = "LOGO";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(328, 51);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(0, 23);
            textBox1.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(246, 54);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(204, 15);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Developer Team Performance Tracker";
            // 
            // labelTitle
            // 
            labelTitle.AutoEllipsis = true;
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(311, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(60, 15);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "[AppTitle]";
            labelTitle.Click += labelTitle_Click;
            // 
            // gbDev
            // 
            gbDev.Controls.Add(cbStatus);
            gbDev.Controls.Add(cbProyek);
            gbDev.Controls.Add(tbDev);
            gbDev.Controls.Add(lblStatus);
            gbDev.Controls.Add(lblProyek);
            gbDev.Controls.Add(lblDev);
            gbDev.Location = new Point(12, 125);
            gbDev.Name = "gbDev";
            gbDev.Size = new Size(654, 139);
            gbDev.TabIndex = 4;
            gbDev.TabStop = false;
            gbDev.Text = "DATA DEVELOPER";
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "full time", "freelance" });
            cbStatus.Location = new Point(155, 97);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(234, 23);
            cbStatus.TabIndex = 5;
            cbStatus.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Items.AddRange(new object[] { "Web Company Profile", "Sistem Parkir QR", "IoT Agriculture App", "E-Commerce Startup", "AI Fraud Detection" });
            cbProyek.Location = new Point(154, 61);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(235, 23);
            cbProyek.TabIndex = 4;
            cbProyek.SelectedIndexChanged += cbProyek_SelectedIndexChanged;
            // 
            // tbDev
            // 
            tbDev.Location = new Point(154, 25);
            tbDev.Name = "tbDev";
            tbDev.Size = new Size(235, 23);
            tbDev.TabIndex = 3;
            tbDev.TextChanged += tbDev_TextChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(17, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status Kontrak";
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(17, 64);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(69, 15);
            lblProyek.TabIndex = 1;
            lblProyek.Text = "Pilih Proyek";
            lblProyek.Click += lblProyek_Click;
            // 
            // lblDev
            // 
            lblDev.AutoSize = true;
            lblDev.Location = new Point(17, 29);
            lblDev.Name = "lblDev";
            lblDev.Size = new Size(95, 15);
            lblDev.TabIndex = 0;
            lblDev.Text = "Nama Developer";
            // 
            // gbKinerja
            // 
            gbKinerja.Controls.Add(label2);
            gbKinerja.Controls.Add(label1);
            gbKinerja.Controls.Add(textBox3);
            gbKinerja.Controls.Add(tbFitur);
            gbKinerja.Controls.Add(lblBug);
            gbKinerja.Controls.Add(lblFitur);
            gbKinerja.Location = new Point(15, 281);
            gbKinerja.Name = "gbKinerja";
            gbKinerja.Size = new Size(651, 125);
            gbKinerja.TabIndex = 5;
            gbKinerja.TabStop = false;
            gbKinerja.Text = "DATA KINERJA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(430, 81);
            label2.Name = "label2";
            label2.Size = new Size(153, 15);
            label2.TabIndex = 5;
            label2.Text = "(Jumlah bug yg ditemukan)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(424, 41);
            label1.Name = "label1";
            label1.Size = new Size(164, 15);
            label1.TabIndex = 4;
            label1.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(122, 76);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(264, 23);
            textBox3.TabIndex = 3;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(122, 35);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(264, 23);
            tbFitur.TabIndex = 2;
            tbFitur.TextChanged += textBox2_TextChanged;
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Location = new Point(18, 76);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(69, 15);
            lblBug.TabIndex = 1;
            lblBug.Text = "Jumlah Bug";
            lblBug.Click += lblBug_Click;
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(18, 32);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(69, 15);
            lblFitur.TabIndex = 0;
            lblFitur.Text = "Fitur Selesai";
            // 
            // button1
            // 
            button1.Location = new Point(53, 425);
            button1.Name = "button1";
            button1.Size = new Size(125, 23);
            button1.TabIndex = 6;
            button1.Text = "INSERT";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(222, 425);
            button2.Name = "button2";
            button2.Size = new Size(132, 23);
            button2.TabIndex = 7;
            button2.Text = "UPDATE";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(388, 425);
            button3.Name = "button3";
            button3.Size = new Size(159, 23);
            button3.TabIndex = 8;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgPerform);
            groupBox1.Location = new Point(23, 474);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(643, 160);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "DAFTAR PERFORMA TIM";
            // 
            // dgPerform
            // 
            dgPerform.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgPerform.Location = new Point(6, 22);
            dgPerform.Name = "dgPerform";
            dgPerform.Size = new Size(637, 128);
            dgPerform.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 646);
            Controls.Add(groupBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(gbKinerja);
            Controls.Add(gbDev);
            Controls.Add(labelTitle);
            Controls.Add(lblTitle);
            Controls.Add(textBox1);
            Controls.Add(lbl);
            Name = "Form1";
            Text = "Form1";
            gbDev.ResumeLayout(false);
            gbDev.PerformLayout();
            gbKinerja.ResumeLayout(false);
            gbKinerja.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgPerform).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl;
        private TextBox textBox1;
        private Label lblTitle;
        private Label labelTitle;
        private GroupBox gbDev;
        private Label lblStatus;
        private Label lblProyek;
        private Label lblDev;
        private ComboBox cbStatus;
        private ComboBox cbProyek;
        private TextBox tbDev;
        private GroupBox gbKinerja;
        private TextBox tbFitur;
        private Label lblBug;
        private Label lblFitur;
        private TextBox textBox3;
        private Label label2;
        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox groupBox1;
        private DataGridView dgPerform;
    }
}
