namespace Kütüphane_Otomasyonu
{
    partial class UserPage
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserPage));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btn_kitapAra = new System.Windows.Forms.Button();
            this.btn_dataYenile = new System.Windows.Forms.Button();
            this.txt_secilenKitapId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_CikisYap = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.kitapId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapİsim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapYazar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapDil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapYayınevi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapTur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapAdet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapSayfa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapBasimYil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_kitapAra
            // 
            this.btn_kitapAra.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_kitapAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kitapAra.Location = new System.Drawing.Point(217, 124);
            this.btn_kitapAra.Name = "btn_kitapAra";
            this.btn_kitapAra.Size = new System.Drawing.Size(174, 39);
            this.btn_kitapAra.TabIndex = 0;
            this.btn_kitapAra.Text = "Ara";
            this.btn_kitapAra.UseVisualStyleBackColor = false;
            this.btn_kitapAra.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_dataYenile
            // 
            this.btn_dataYenile.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_dataYenile.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_dataYenile.Location = new System.Drawing.Point(458, 124);
            this.btn_dataYenile.Name = "btn_dataYenile";
            this.btn_dataYenile.Size = new System.Drawing.Size(167, 39);
            this.btn_dataYenile.TabIndex = 0;
            this.btn_dataYenile.Text = "Yenile";
            this.btn_dataYenile.UseVisualStyleBackColor = false;
            this.btn_dataYenile.Click += new System.EventHandler(this.btn_dataYenile_Click);
            // 
            // txt_secilenKitapId
            // 
            this.txt_secilenKitapId.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_secilenKitapId.Location = new System.Drawing.Point(348, 53);
            this.txt_secilenKitapId.Name = "txt_secilenKitapId";
            this.txt_secilenKitapId.Size = new System.Drawing.Size(161, 29);
            this.txt_secilenKitapId.TabIndex = 1;
            this.txt_secilenKitapId.TextChanged += new System.EventHandler(this.txt_secilenKitapId_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(223, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ara :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btn_CikisYap
            // 
            this.btn_CikisYap.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_CikisYap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_CikisYap.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_CikisYap.ImageKey = "Ionic-Ionicons-Log-out-outline.512.png";
            this.btn_CikisYap.ImageList = this.ımageList1;
            this.btn_CikisYap.Location = new System.Drawing.Point(638, 679);
            this.btn_CikisYap.Name = "btn_CikisYap";
            this.btn_CikisYap.Size = new System.Drawing.Size(185, 53);
            this.btn_CikisYap.TabIndex = 4;
            this.btn_CikisYap.UseVisualStyleBackColor = false;
            this.btn_CikisYap.Click += new System.EventHandler(this.btn_CikisYap_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "Ionic-Ionicons-Log-out-outline.512.png");
            this.ımageList1.Images.SetKeyName(1, "recycle_4113293.png");
            this.ımageList1.Images.SetKeyName(2, "zoom_11713219.png");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(500, 691);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "Çıkış Yap";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kitapId,
            this.kitapİsim,
            this.kitapYazar,
            this.kitapDil,
            this.kitapYayınevi,
            this.kitapTur,
            this.kitapAdet,
            this.kitapSayfa,
            this.kitapBasimYil});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Default;
            this.dataGridView1.Location = new System.Drawing.Point(12, 233);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 45;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.Size = new System.Drawing.Size(824, 358);
            this.dataGridView1.TabIndex = 6;
            // 
            // kitapId
            // 
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.150944F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapId.DefaultCellStyle = dataGridViewCellStyle1;
            this.kitapId.HeaderText = "ID";
            this.kitapId.MinimumWidth = 6;
            this.kitapId.Name = "kitapId";
            this.kitapId.Width = 80;
            // 
            // kitapİsim
            // 
            this.kitapİsim.HeaderText = "İSİM";
            this.kitapİsim.MinimumWidth = 6;
            this.kitapİsim.Name = "kitapİsim";
            this.kitapİsim.Width = 80;
            // 
            // kitapYazar
            // 
            this.kitapYazar.HeaderText = "YAZAR";
            this.kitapYazar.MinimumWidth = 6;
            this.kitapYazar.Name = "kitapYazar";
            this.kitapYazar.Width = 80;
            // 
            // kitapDil
            // 
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapDil.DefaultCellStyle = dataGridViewCellStyle2;
            this.kitapDil.HeaderText = "DİL";
            this.kitapDil.MinimumWidth = 6;
            this.kitapDil.Name = "kitapDil";
            this.kitapDil.Width = 80;
            // 
            // kitapYayınevi
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.18868F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapYayınevi.DefaultCellStyle = dataGridViewCellStyle3;
            this.kitapYayınevi.HeaderText = "YAYINEVİ";
            this.kitapYayınevi.MinimumWidth = 6;
            this.kitapYayınevi.Name = "kitapYayınevi";
            this.kitapYayınevi.Width = 95;
            // 
            // kitapTur
            // 
            this.kitapTur.HeaderText = "TÜR";
            this.kitapTur.MinimumWidth = 6;
            this.kitapTur.Name = "kitapTur";
            this.kitapTur.Width = 80;
            // 
            // kitapAdet
            // 
            this.kitapAdet.HeaderText = "ADET";
            this.kitapAdet.MinimumWidth = 6;
            this.kitapAdet.Name = "kitapAdet";
            this.kitapAdet.Width = 80;
            // 
            // kitapSayfa
            // 
            this.kitapSayfa.HeaderText = "SAYFA";
            this.kitapSayfa.MinimumWidth = 6;
            this.kitapSayfa.Name = "kitapSayfa";
            this.kitapSayfa.Width = 80;
            // 
            // kitapBasimYil
            // 
            this.kitapBasimYil.HeaderText = "BASIM YILI";
            this.kitapBasimYil.MinimumWidth = 6;
            this.kitapBasimYil.Name = "kitapBasimYil";
            this.kitapBasimYil.Width = 80;
            // 
            // UserPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(848, 766);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_CikisYap);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_secilenKitapId);
            this.Controls.Add(this.btn_dataYenile);
            this.Controls.Add(this.btn_kitapAra);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "UserPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserPage";
            this.Load += new System.EventHandler(this.UserPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_kitapAra;
        private System.Windows.Forms.Button btn_dataYenile;
        private System.Windows.Forms.TextBox txt_secilenKitapId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_CikisYap;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapId;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapİsim;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapYazar;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapDil;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapYayınevi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapTur;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapAdet;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapSayfa;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapBasimYil;
    }
}