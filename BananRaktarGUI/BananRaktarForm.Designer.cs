namespace BananRaktarGUI
{
    partial class BananRaktarForm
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
            dgvMain = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            cbxRaktarak = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtEresiFok = new TextBox();
            txtMinoseg = new TextBox();
            btnModosit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMain).BeginInit();
            SuspendLayout();
            // 
            // dgvMain
            // 
            dgvMain.AllowUserToAddRows = false;
            dgvMain.AllowUserToDeleteRows = false;
            dgvMain.AllowUserToResizeColumns = false;
            dgvMain.AllowUserToResizeRows = false;
            dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMain.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dgvMain.Location = new Point(12, 109);
            dgvMain.MultiSelect = false;
            dgvMain.Name = "dgvMain";
            dgvMain.RowHeadersVisible = false;
            dgvMain.RowHeadersWidth = 62;
            dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMain.Size = new Size(1192, 500);
            dgvMain.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.FillWeight = 1F;
            Column1.HeaderText = "id";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.FillWeight = 4F;
            Column2.HeaderText = "raktar név";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.FillWeight = 4F;
            Column3.HeaderText = "banánfajta";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.FillWeight = 2F;
            Column4.HeaderText = "ládák száma";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.FillWeight = 2F;
            Column5.HeaderText = "beérkezés napja";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            // 
            // cbxRaktarak
            // 
            cbxRaktarak.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxRaktarak.FormattingEnabled = true;
            cbxRaktarak.Location = new Point(12, 53);
            cbxRaktarak.Name = "cbxRaktarak";
            cbxRaktarak.Size = new Size(220, 33);
            cbxRaktarak.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 2;
            label1.Text = "válassz ratárat:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 638);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 3;
            label2.Text = "tétel részletei:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(107, 683);
            label3.Name = "label3";
            label3.Size = new Size(85, 25);
            label3.TabIndex = 4;
            label3.Text = "minőség:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(107, 724);
            label4.Name = "label4";
            label4.Size = new Size(86, 25);
            label4.TabIndex = 5;
            label4.Text = "érér foka:";
            // 
            // txtEresiFok
            // 
            txtEresiFok.Location = new Point(198, 721);
            txtEresiFok.Name = "txtEresiFok";
            txtEresiFok.Size = new Size(108, 31);
            txtEresiFok.TabIndex = 6;
            // 
            // txtMinoseg
            // 
            txtMinoseg.Location = new Point(198, 680);
            txtMinoseg.Name = "txtMinoseg";
            txtMinoseg.Size = new Size(108, 31);
            txtMinoseg.TabIndex = 6;
            // 
            // btnModosit
            // 
            btnModosit.Location = new Point(392, 719);
            btnModosit.Name = "btnModosit";
            btnModosit.Size = new Size(231, 34);
            btnModosit.TabIndex = 7;
            btnModosit.Text = "\"módosítás\"";
            btnModosit.UseVisualStyleBackColor = true;
            // 
            // BananRaktarForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1216, 846);
            Controls.Add(btnModosit);
            Controls.Add(txtMinoseg);
            Controls.Add(txtEresiFok);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbxRaktarak);
            Controls.Add(dgvMain);
            Name = "BananRaktarForm";
            Text = "Banana Depo 2000";
            ((System.ComponentModel.ISupportInitialize)dgvMain).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMain;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private ComboBox cbxRaktarak;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtEresiFok;
        private TextBox txtMinoseg;
        private Button btnModosit;
    }
}
