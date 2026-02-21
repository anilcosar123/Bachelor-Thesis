namespace WindowsFormsApp1
{
    partial class Mainpage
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
            this.itemsdatagrid = new System.Windows.Forms.DataGridView();
            this.categoriesGroupbox = new System.Windows.Forms.GroupBox();
            this.yazitahtasiradiobtn = new System.Windows.Forms.RadioButton();
            this.sanatsalradiobtn = new System.Windows.Forms.RadioButton();
            this.okulradiobtn = new System.Windows.Forms.RadioButton();
            this.ofisradiobtn = new System.Windows.Forms.RadioButton();
            this.kalemradiobtn = new System.Windows.Forms.RadioButton();
            this.kagitradibtn = new System.Windows.Forms.RadioButton();
            this.dosyalamaradiobtn = new System.Windows.Forms.RadioButton();
            this.defterradiobtn = new System.Windows.Forms.RadioButton();
            this.Editbtn = new System.Windows.Forms.Button();
            this.Deletebtn = new System.Windows.Forms.Button();
            this.Addbtn = new System.Windows.Forms.Button();
            this.logoutbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.itemsdatagrid)).BeginInit();
            this.categoriesGroupbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // itemsdatagrid
            // 
            this.itemsdatagrid.AllowUserToAddRows = false;
            this.itemsdatagrid.AllowUserToDeleteRows = false;
            this.itemsdatagrid.AllowUserToResizeColumns = false;
            this.itemsdatagrid.AllowUserToResizeRows = false;
            this.itemsdatagrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.itemsdatagrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.itemsdatagrid.BackgroundColor = System.Drawing.SystemColors.ButtonShadow;
            this.itemsdatagrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemsdatagrid.EnableHeadersVisualStyles = false;
            this.itemsdatagrid.Location = new System.Drawing.Point(241, 19);
            this.itemsdatagrid.Name = "itemsdatagrid";
            this.itemsdatagrid.ReadOnly = true;
            this.itemsdatagrid.RowHeadersVisible = false;
            this.itemsdatagrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemsdatagrid.Size = new System.Drawing.Size(916, 405);
            this.itemsdatagrid.TabIndex = 0;
            this.itemsdatagrid.TabStop = false;
            // 
            // categoriesGroupbox
            // 
            this.categoriesGroupbox.Controls.Add(this.yazitahtasiradiobtn);
            this.categoriesGroupbox.Controls.Add(this.sanatsalradiobtn);
            this.categoriesGroupbox.Controls.Add(this.okulradiobtn);
            this.categoriesGroupbox.Controls.Add(this.ofisradiobtn);
            this.categoriesGroupbox.Controls.Add(this.kalemradiobtn);
            this.categoriesGroupbox.Controls.Add(this.kagitradibtn);
            this.categoriesGroupbox.Controls.Add(this.dosyalamaradiobtn);
            this.categoriesGroupbox.Controls.Add(this.defterradiobtn);
            this.categoriesGroupbox.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.categoriesGroupbox.Location = new System.Drawing.Point(13, 13);
            this.categoriesGroupbox.Name = "categoriesGroupbox";
            this.categoriesGroupbox.Size = new System.Drawing.Size(213, 242);
            this.categoriesGroupbox.TabIndex = 1;
            this.categoriesGroupbox.TabStop = false;
            this.categoriesGroupbox.Text = "Categories";
            // 
            // yazitahtasiradiobtn
            // 
            this.yazitahtasiradiobtn.AutoSize = true;
            this.yazitahtasiradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.yazitahtasiradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.yazitahtasiradiobtn.Location = new System.Drawing.Point(7, 209);
            this.yazitahtasiradiobtn.Name = "yazitahtasiradiobtn";
            this.yazitahtasiradiobtn.Size = new System.Drawing.Size(196, 20);
            this.yazitahtasiradiobtn.TabIndex = 7;
            this.yazitahtasiradiobtn.TabStop = true;
            this.yazitahtasiradiobtn.Text = "Yazı Tahtası ve Aksesuarları";
            this.yazitahtasiradiobtn.UseVisualStyleBackColor = true;
            this.yazitahtasiradiobtn.CheckedChanged += new System.EventHandler(this.Yazitahtasiradiobtn_CheckedChanged);
            // 
            // sanatsalradiobtn
            // 
            this.sanatsalradiobtn.AutoSize = true;
            this.sanatsalradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.sanatsalradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.sanatsalradiobtn.Location = new System.Drawing.Point(7, 183);
            this.sanatsalradiobtn.Name = "sanatsalradiobtn";
            this.sanatsalradiobtn.Size = new System.Drawing.Size(152, 20);
            this.sanatsalradiobtn.TabIndex = 6;
            this.sanatsalradiobtn.TabStop = true;
            this.sanatsalradiobtn.Text = "Sanatsal Malzemeler";
            this.sanatsalradiobtn.UseVisualStyleBackColor = true;
            this.sanatsalradiobtn.CheckedChanged += new System.EventHandler(this.Sanatsalradiobtn_CheckedChanged);
            // 
            // okulradiobtn
            // 
            this.okulradiobtn.AutoSize = true;
            this.okulradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.okulradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.okulradiobtn.Location = new System.Drawing.Point(7, 157);
            this.okulradiobtn.Name = "okulradiobtn";
            this.okulradiobtn.Size = new System.Drawing.Size(107, 20);
            this.okulradiobtn.TabIndex = 5;
            this.okulradiobtn.TabStop = true;
            this.okulradiobtn.Text = "Okul Kırtasiye";
            this.okulradiobtn.UseVisualStyleBackColor = true;
            this.okulradiobtn.CheckedChanged += new System.EventHandler(this.Okulradiobtn_CheckedChanged);
            // 
            // ofisradiobtn
            // 
            this.ofisradiobtn.AutoSize = true;
            this.ofisradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ofisradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ofisradiobtn.Location = new System.Drawing.Point(7, 131);
            this.ofisradiobtn.Name = "ofisradiobtn";
            this.ofisradiobtn.Size = new System.Drawing.Size(103, 20);
            this.ofisradiobtn.TabIndex = 4;
            this.ofisradiobtn.TabStop = true;
            this.ofisradiobtn.Text = "Ofis Kırtasiye";
            this.ofisradiobtn.UseVisualStyleBackColor = true;
            this.ofisradiobtn.CheckedChanged += new System.EventHandler(this.Ofisradiobtn_CheckedChanged);
            // 
            // kalemradiobtn
            // 
            this.kalemradiobtn.AutoSize = true;
            this.kalemradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.kalemradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kalemradiobtn.Location = new System.Drawing.Point(7, 105);
            this.kalemradiobtn.Name = "kalemradiobtn";
            this.kalemradiobtn.Size = new System.Drawing.Size(169, 20);
            this.kalemradiobtn.TabIndex = 3;
            this.kalemradiobtn.TabStop = true;
            this.kalemradiobtn.Text = "Kalem ve Yazı Gereçleri";
            this.kalemradiobtn.UseVisualStyleBackColor = true;
            this.kalemradiobtn.CheckedChanged += new System.EventHandler(this.Kalemradiobtn_CheckedChanged);
            // 
            // kagitradibtn
            // 
            this.kagitradibtn.AutoSize = true;
            this.kagitradibtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.kagitradibtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kagitradibtn.Location = new System.Drawing.Point(7, 79);
            this.kagitradibtn.Name = "kagitradibtn";
            this.kagitradibtn.Size = new System.Drawing.Size(105, 20);
            this.kagitradibtn.TabIndex = 2;
            this.kagitradibtn.TabStop = true;
            this.kagitradibtn.Text = "Kağıt Ürünleri";
            this.kagitradibtn.UseVisualStyleBackColor = true;
            this.kagitradibtn.CheckedChanged += new System.EventHandler(this.Kagitradibtn_CheckedChanged);
            // 
            // dosyalamaradiobtn
            // 
            this.dosyalamaradiobtn.AutoSize = true;
            this.dosyalamaradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dosyalamaradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dosyalamaradiobtn.Location = new System.Drawing.Point(7, 53);
            this.dosyalamaradiobtn.Name = "dosyalamaradiobtn";
            this.dosyalamaradiobtn.Size = new System.Drawing.Size(177, 20);
            this.dosyalamaradiobtn.TabIndex = 1;
            this.dosyalamaradiobtn.TabStop = true;
            this.dosyalamaradiobtn.Text = "Dosyalama ve Arşivleme";
            this.dosyalamaradiobtn.UseVisualStyleBackColor = true;
            this.dosyalamaradiobtn.CheckedChanged += new System.EventHandler(this.Dosyalamaradiobtn_CheckedChanged);
            // 
            // defterradiobtn
            // 
            this.defterradiobtn.AutoSize = true;
            this.defterradiobtn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.defterradiobtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.defterradiobtn.Location = new System.Drawing.Point(7, 27);
            this.defterradiobtn.Name = "defterradiobtn";
            this.defterradiobtn.Size = new System.Drawing.Size(126, 20);
            this.defterradiobtn.TabIndex = 0;
            this.defterradiobtn.TabStop = true;
            this.defterradiobtn.Text = "Defter ve Ajanda";
            this.defterradiobtn.UseVisualStyleBackColor = true;
            this.defterradiobtn.CheckedChanged += new System.EventHandler(this.Defterradiobtn_CheckedChanged);
            // 
            // Editbtn
            // 
            this.Editbtn.FlatAppearance.BorderSize = 2;
            this.Editbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Editbtn.Location = new System.Drawing.Point(413, 456);
            this.Editbtn.Name = "Editbtn";
            this.Editbtn.Size = new System.Drawing.Size(110, 45);
            this.Editbtn.TabIndex = 2;
            this.Editbtn.Text = "Edit";
            this.Editbtn.UseVisualStyleBackColor = true;
            this.Editbtn.Click += new System.EventHandler(this.Editbtn_Click);
            // 
            // Deletebtn
            // 
            this.Deletebtn.FlatAppearance.BorderSize = 2;
            this.Deletebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Deletebtn.Location = new System.Drawing.Point(579, 456);
            this.Deletebtn.Name = "Deletebtn";
            this.Deletebtn.Size = new System.Drawing.Size(110, 45);
            this.Deletebtn.TabIndex = 3;
            this.Deletebtn.Text = "Delete";
            this.Deletebtn.UseVisualStyleBackColor = true;
            this.Deletebtn.Click += new System.EventHandler(this.Deletebtn_Click);
            // 
            // Addbtn
            // 
            this.Addbtn.FlatAppearance.BorderSize = 2;
            this.Addbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Addbtn.Location = new System.Drawing.Point(241, 456);
            this.Addbtn.Name = "Addbtn";
            this.Addbtn.Size = new System.Drawing.Size(110, 45);
            this.Addbtn.TabIndex = 4;
            this.Addbtn.Text = "Add";
            this.Addbtn.UseVisualStyleBackColor = true;
            this.Addbtn.Click += new System.EventHandler(this.Addbtn_Click);
            // 
            // logoutbtn
            // 
            this.logoutbtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.logoutbtn.FlatAppearance.BorderSize = 2;
            this.logoutbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.logoutbtn.Location = new System.Drawing.Point(1047, 456);
            this.logoutbtn.Name = "logoutbtn";
            this.logoutbtn.Size = new System.Drawing.Size(110, 45);
            this.logoutbtn.TabIndex = 5;
            this.logoutbtn.Text = "Logout";
            this.logoutbtn.UseVisualStyleBackColor = true;
            this.logoutbtn.Click += new System.EventHandler(this.Logoutbtn_Click);
            // 
            // Mainpage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.logoutbtn;
            this.ClientSize = new System.Drawing.Size(1169, 526);
            this.Controls.Add(this.logoutbtn);
            this.Controls.Add(this.Addbtn);
            this.Controls.Add(this.Deletebtn);
            this.Controls.Add(this.Editbtn);
            this.Controls.Add(this.categoriesGroupbox);
            this.Controls.Add(this.itemsdatagrid);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "Mainpage";
            this.Text = "Okulmix Database";
            this.Load += new System.EventHandler(this.Mainpage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.itemsdatagrid)).EndInit();
            this.categoriesGroupbox.ResumeLayout(false);
            this.categoriesGroupbox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox categoriesGroupbox;
        private System.Windows.Forms.RadioButton yazitahtasiradiobtn;
        private System.Windows.Forms.RadioButton sanatsalradiobtn;
        private System.Windows.Forms.RadioButton okulradiobtn;
        private System.Windows.Forms.RadioButton ofisradiobtn;
        private System.Windows.Forms.RadioButton kalemradiobtn;
        private System.Windows.Forms.RadioButton kagitradibtn;
        private System.Windows.Forms.RadioButton dosyalamaradiobtn;
        private System.Windows.Forms.RadioButton defterradiobtn;
        private System.Windows.Forms.Button Editbtn;
        private System.Windows.Forms.Button Deletebtn;
        private System.Windows.Forms.Button Addbtn;
        private System.Windows.Forms.Button logoutbtn;
        public System.Windows.Forms.DataGridView itemsdatagrid;
    }
}