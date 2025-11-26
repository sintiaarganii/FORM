namespace FORM.View
{
    partial class AddBarang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txt_id = new TextBox();
            txt_jml = new TextBox();
            txt_nama = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            lbl_add = new Label();
            pictureBox_barang = new PictureBox();
            btn_upload = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox_barang).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 116);
            label1.Name = "label1";
            label1.Size = new Size(95, 28);
            label1.TabIndex = 0;
            label1.Text = "Id Barang";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(94, 227);
            label2.Name = "label2";
            label2.Size = new Size(153, 28);
            label2.TabIndex = 1;
            label2.Text = "Jumlah Barang : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(94, 171);
            label3.Name = "label3";
            label3.Size = new Size(144, 28);
            label3.TabIndex = 2;
            label3.Text = "Nama Barang : ";
            // 
            // txt_id
            // 
            txt_id.Location = new Point(244, 120);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(284, 27);
            txt_id.TabIndex = 3;
            // 
            // txt_jml
            // 
            txt_jml.Location = new Point(244, 231);
            txt_jml.Name = "txt_jml";
            txt_jml.Size = new Size(284, 27);
            txt_jml.TabIndex = 4;
            // 
            // txt_nama
            // 
            txt_nama.Location = new Point(244, 179);
            txt_nama.Name = "txt_nama";
            txt_nama.Size = new Size(284, 27);
            txt_nama.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveCaption;
            btnSave.Location = new Point(434, 313);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += button2_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.ActiveCaption;
            btnBack.Location = new Point(334, 313);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lbl_add
            // 
            lbl_add.AutoSize = true;
            lbl_add.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_add.Location = new Point(244, 32);
            lbl_add.Name = "lbl_add";
            lbl_add.Size = new Size(259, 41);
            lbl_add.TabIndex = 9;
            lbl_add.Text = "Add Data Barang";
            // 
            // pictureBox_barang
            // 
            pictureBox_barang.Location = new Point(669, 116);
            pictureBox_barang.Name = "pictureBox_barang";
            pictureBox_barang.Size = new Size(135, 139);
            pictureBox_barang.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_barang.TabIndex = 10;
            pictureBox_barang.TabStop = false;
            // 
            // btn_upload
            // 
            btn_upload.BackColor = SystemColors.ActiveCaption;
            btn_upload.Location = new Point(669, 276);
            btn_upload.Name = "btn_upload";
            btn_upload.Size = new Size(135, 28);
            btn_upload.TabIndex = 11;
            btn_upload.Text = "Upload";
            btn_upload.UseVisualStyleBackColor = false;
            btn_upload.Click += btn_upload_Click;
            // 
            // AddBarang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 450);
            Controls.Add(btn_upload);
            Controls.Add(pictureBox_barang);
            Controls.Add(lbl_add);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(txt_nama);
            Controls.Add(txt_jml);
            Controls.Add(txt_id);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddBarang";
            Text = "AddBarang";
            Load += AddBarang_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox_barang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        public TextBox txt_id;
        public TextBox txt_jml;
        public TextBox txt_nama;
        private Button btnSave;
        private Button btnBack;
        private Label lbl_add;
        public PictureBox pictureBox_barang;
        private Button btn_upload;
    }
}