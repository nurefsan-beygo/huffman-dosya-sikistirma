namespace huffman1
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
            button1 = new Button();
            txtDosya = new TextBox();
            txtBoyut = new TextBox();
            cboDTuru = new ComboBox();
            label1 = new Label();
            rtbDosyaIcerik = new RichTextBox();
            rtbAyikla = new RichTextBox();
            rtbDosyaSikistir = new RichTextBox();
            rtbKodlar = new RichTextBox();
            rtbBinary = new RichTextBox();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Dosya Aç";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtDosya
            // 
            txtDosya.Location = new Point(112, 12);
            txtDosya.Name = "txtDosya";
            txtDosya.Size = new Size(538, 27);
            txtDosya.TabIndex = 1;
            // 
            // txtBoyut
            // 
            txtBoyut.Location = new Point(656, 14);
            txtBoyut.Name = "txtBoyut";
            txtBoyut.Size = new Size(125, 27);
            txtBoyut.TabIndex = 2;
            // 
            // cboDTuru
            // 
            cboDTuru.FormattingEnabled = true;
            cboDTuru.Items.AddRange(new object[] { "ASCII", "BINARY" });
            cboDTuru.Location = new Point(187, 77);
            cboDTuru.Name = "cboDTuru";
            cboDTuru.Size = new Size(228, 28);
            cboDTuru.TabIndex = 3;
            cboDTuru.SelectedIndexChanged += cboDTuru_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 77);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 4;
            label1.Text = "Metin";
            // 
            // rtbDosyaIcerik
            // 
            rtbDosyaIcerik.Cursor = Cursors.SizeWE;
            rtbDosyaIcerik.Location = new Point(22, 111);
            rtbDosyaIcerik.Name = "rtbDosyaIcerik";
            rtbDosyaIcerik.Size = new Size(393, 228);
            rtbDosyaIcerik.TabIndex = 5;
            rtbDosyaIcerik.Text = "";
            // 
            // rtbAyikla
            // 
            rtbAyikla.Location = new Point(22, 345);
            rtbAyikla.Name = "rtbAyikla";
            rtbAyikla.Size = new Size(393, 228);
            rtbAyikla.TabIndex = 6;
            rtbAyikla.Text = "";
            // 
            // rtbDosyaSikistir
            // 
            rtbDosyaSikistir.Location = new Point(553, 111);
            rtbDosyaSikistir.Name = "rtbDosyaSikistir";
            rtbDosyaSikistir.Size = new Size(393, 94);
            rtbDosyaSikistir.TabIndex = 7;
            rtbDosyaSikistir.Text = "";
            rtbDosyaSikistir.TextChanged += rtbDosyaSikistir_TextChanged;
            // 
            // rtbKodlar
            // 
            rtbKodlar.Location = new Point(553, 345);
            rtbKodlar.Name = "rtbKodlar";
            rtbKodlar.Size = new Size(393, 228);
            rtbKodlar.TabIndex = 8;
            rtbKodlar.Text = "";
            // 
            // rtbBinary
            // 
            rtbBinary.Location = new Point(553, 241);
            rtbBinary.Name = "rtbBinary";
            rtbBinary.Size = new Size(393, 98);
            rtbBinary.TabIndex = 9;
            rtbBinary.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(552, 86);
            label2.Name = "label2";
            label2.Size = new Size(252, 20);
            label2.TabIndex = 10;
            label2.Text = "Sıkıştırılmış Metin Kodu (İkili Sistem):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(553, 218);
            label3.Name = "label3";
            label3.Size = new Size(216, 20);
            label3.TabIndex = 11;
            label3.Text = "Sıkıştırılmış Metin Kodu (ASCII):";
            // 
            // button2
            // 
            button2.Location = new Point(421, 139);
            button2.Name = "button2";
            button2.Size = new Size(126, 35);
            button2.TabIndex = 12;
            button2.Text = "Sıkıştır>>>";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(421, 382);
            button3.Name = "button3";
            button3.Size = new Size(126, 34);
            button3.TabIndex = 13;
            button3.Text = "  <<<Ayıkla";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(958, 594);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(rtbBinary);
            Controls.Add(rtbKodlar);
            Controls.Add(rtbDosyaSikistir);
            Controls.Add(rtbAyikla);
            Controls.Add(rtbDosyaIcerik);
            Controls.Add(label1);
            Controls.Add(cboDTuru);
            Controls.Add(txtBoyut);
            Controls.Add(txtDosya);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Huffman Metodu ile Dosya Sıkıştırma";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtDosya;
        private TextBox txtBoyut;
        private ComboBox cboDTuru;
        private Label label1;
        private RichTextBox rtbDosyaIcerik;
        private RichTextBox rtbAyikla;
        private RichTextBox rtbDosyaSikistir;
        private RichTextBox rtbKodlar;
        private RichTextBox rtbBinary;
        private Label label2;
        private Label label3;
        private Button button2;
        private Button button3;
    }
}
