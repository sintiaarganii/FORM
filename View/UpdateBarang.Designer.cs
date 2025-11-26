namespace FORM.View
{
    partial class UpdateBarang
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
            btnBack = new Button();
            btnSave_update = new Button();
            txt_nama = new TextBox();
            txt_jml = new TextBox();
            txt_id = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lbl_update = new Label();
            pictureBox_barang = new PictureBox();
            btn_upload = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox_barang).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.ActiveCaption;
            btnBack.Location = new Point(376, 318);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 17;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSave_update
            // 
            btnSave_update.BackColor = SystemColors.ActiveCaption;
            btnSave_update.Location = new Point(479, 318);
            btnSave_update.Name = "btnSave_update";
            btnSave_update.Size = new Size(94, 29);
            btnSave_update.TabIndex = 16;
            btnSave_update.Text = "Save";
            btnSave_update.UseVisualStyleBackColor = false;
            btnSave_update.Click += btnSave_update_Click;
            // 
            // txt_nama
            // 
            txt_nama.Location = new Point(289, 180);
            txt_nama.Name = "txt_nama";
            txt_nama.Size = new Size(284, 27);
            txt_nama.TabIndex = 14;
            // 
            // txt_jml
            // 
            txt_jml.Location = new Point(289, 236);
            txt_jml.Name = "txt_jml";
            txt_jml.Size = new Size(284, 27);
            txt_jml.TabIndex = 13;
            // 
            // txt_id
            // 
            txt_id.Location = new Point(289, 125);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(284, 27);
            txt_id.TabIndex = 12;
            txt_id.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(115, 180);
            label3.Name = "label3";
            label3.Size = new Size(144, 28);
            label3.TabIndex = 11;
            label3.Text = "Nama Barang : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(115, 232);
            label2.Name = "label2";
            label2.Size = new Size(153, 28);
            label2.TabIndex = 10;
            label2.Text = "Jumlah Barang : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(115, 121);
            label1.Name = "label1";
            label1.Size = new Size(95, 28);
            label1.TabIndex = 9;
            label1.Text = "Id Barang";
            // 
            // lbl_update
            // 
            lbl_update.AutoSize = true;
            lbl_update.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_update.Location = new Point(246, 38);
            lbl_update.Name = "lbl_update";
            lbl_update.Size = new Size(342, 46);
            lbl_update.TabIndex = 18;
            lbl_update.Text = "Update Data Barang";
            // 
            // pictureBox_barang
            // 
            pictureBox_barang.Location = new Point(685, 121);
            pictureBox_barang.Name = "pictureBox_barang";
            pictureBox_barang.Size = new Size(135, 139);
            pictureBox_barang.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_barang.TabIndex = 19;
            pictureBox_barang.TabStop = false;
            // 
            // btn_upload
            // 
            btn_upload.BackColor = SystemColors.ActiveCaption;
            btn_upload.Location = new Point(685, 266);
            btn_upload.Name = "btn_upload";
            btn_upload.Size = new Size(135, 28);
            btn_upload.TabIndex = 20;
            btn_upload.Text = "Upload";
            btn_upload.UseVisualStyleBackColor = false;
            btn_upload.Click += btn_upload_Click;
            // 
            // UpdateBarang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 421);
            Controls.Add(btn_upload);
            Controls.Add(pictureBox_barang);
            Controls.Add(lbl_update);
            Controls.Add(btnBack);
            Controls.Add(btnSave_update);
            Controls.Add(txt_nama);
            Controls.Add(txt_jml);
            Controls.Add(txt_id);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "UpdateBarang";
            Text = "UpdateBarang";
            Load += UpdateBarang_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox_barang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnSave_update;
        public TextBox txt_nama;
        public TextBox txt_jml;
        public TextBox txt_id;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lbl_update;
        public PictureBox pictureBox_barang;
        private Button btn_upload;
    }
}