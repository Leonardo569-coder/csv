namespace csv
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDetect;
        private System.Windows.Forms.ComboBox cmbDelimiter;
        private System.Windows.Forms.CheckBox chkHeader;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.ProgressBar progress;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.Button btnParseAsync;
        private System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.Button btnDeleteRow;
        private System.Windows.Forms.Button btnExport;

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
            btnLoad = new Button();
            btnSave = new Button();
            btnDetect = new Button();
            cmbDelimiter = new ComboBox();
            chkHeader = new CheckBox();
            dgv = new DataGridView();
            progress = new ProgressBar();
            lblStatus = new Label();
            btnGenerate = new Button();
            btnValidate = new Button();
            btnParseAsync = new Button();
            btnAddRow = new Button();
            btnDeleteRow = new Button();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(12, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 28);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "Cargar";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(93, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 28);
            btnSave.TabIndex = 1;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDetect
            // 
            btnDetect.Location = new Point(174, 12);
            btnDetect.Name = "btnDetect";
            btnDetect.Size = new Size(110, 28);
            btnDetect.TabIndex = 2;
            btnDetect.Text = "Detectar Delim.";
            btnDetect.UseVisualStyleBackColor = true;
            btnDetect.Click += btnDetect_Click;
            // 
            // cmbDelimiter
            // 
            cmbDelimiter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDelimiter.FormattingEnabled = true;
            cmbDelimiter.Items.AddRange(new object[] { ",", ";", "\t", "|" });
            cmbDelimiter.Location = new Point(290, 14);
            cmbDelimiter.Name = "cmbDelimiter";
            cmbDelimiter.Size = new Size(75, 28);
            cmbDelimiter.TabIndex = 3;
            // 
            // chkHeader
            // 
            chkHeader.AutoSize = true;
            chkHeader.Checked = true;
            chkHeader.CheckState = CheckState.Checked;
            chkHeader.Location = new Point(371, 18);
            chkHeader.Name = "chkHeader";
            chkHeader.Size = new Size(121, 24);
            chkHeader.TabIndex = 4;
            chkHeader.Text = "Con cabecera";
            chkHeader.UseVisualStyleBackColor = true;
            // 
            // dgv
            // 
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(12, 52);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.Size = new Size(896, 337);
            dgv.TabIndex = 5;
            // 
            // progress
            // 
            progress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progress.Location = new Point(12, 413);
            progress.Name = "progress";
            progress.Size = new Size(720, 32);
            progress.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblStatus.Location = new Point(738, 413);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(170, 32);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Listo";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(541, 12);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(110, 28);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Generar ejemplo";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(667, 12);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(75, 28);
            btnValidate.TabIndex = 9;
            btnValidate.Text = "Validar";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // btnParseAsync
            // 
            btnParseAsync.Location = new Point(748, 13);
            btnParseAsync.Name = "btnParseAsync";
            btnParseAsync.Size = new Size(124, 28);
            btnParseAsync.TabIndex = 10;
            btnParseAsync.Text = "Cargar (async)";
            btnParseAsync.UseVisualStyleBackColor = true;
            btnParseAsync.Click += btnParseAsync_Click;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(12, 388);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(75, 26);
            btnAddRow.TabIndex = 11;
            btnAddRow.Text = "Agregar";
            btnAddRow.UseVisualStyleBackColor = true;
            btnAddRow.Click += btnAddRow_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.Location = new Point(93, 388);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(75, 26);
            btnDeleteRow.TabIndex = 12;
            btnDeleteRow.Text = "Eliminar";
            btnDeleteRow.UseVisualStyleBackColor = true;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(174, 390);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(110, 26);
            btnExport.TabIndex = 13;
            btnExport.Text = "Exportar columnas";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 457);
            Controls.Add(btnExport);
            Controls.Add(btnDeleteRow);
            Controls.Add(btnAddRow);
            Controls.Add(btnParseAsync);
            Controls.Add(btnValidate);
            Controls.Add(btnGenerate);
            Controls.Add(lblStatus);
            Controls.Add(progress);
            Controls.Add(dgv);
            Controls.Add(chkHeader);
            Controls.Add(cmbDelimiter);
            Controls.Add(btnDetect);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Name = "Form1";
            Text = "CSV Processor - Ejemplo";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
