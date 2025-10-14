namespace EjemploLENAU
{
    partial class Form1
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
            this.txtCodigo = new System.Windows.Forms.RichTextBox();
            this.btnAnalisisLexico = new System.Windows.Forms.Button();
            this.txtLogLexico = new System.Windows.Forms.RichTextBox();
            this.dgvTokens = new System.Windows.Forms.DataGridView();
            this.btnSintactico = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rtxtLogSintactico = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(31, 23);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(459, 226);
            this.txtCodigo.TabIndex = 0;
            this.txtCodigo.Text = "strVariable = \"Hola Covid-19\";\nstrObjeto = {atributo1:123,atributo2:\"hola obj\"};\n" +
    "intEntero = 5;";
            // 
            // btnAnalisisLexico
            // 
            this.btnAnalisisLexico.Location = new System.Drawing.Point(31, 255);
            this.btnAnalisisLexico.Name = "btnAnalisisLexico";
            this.btnAnalisisLexico.Size = new System.Drawing.Size(75, 23);
            this.btnAnalisisLexico.TabIndex = 1;
            this.btnAnalisisLexico.Text = "Lexico";
            this.btnAnalisisLexico.UseVisualStyleBackColor = true;
            this.btnAnalisisLexico.Click += new System.EventHandler(this.btnAnalisisLexico_Click);
            // 
            // txtLogLexico
            // 
            this.txtLogLexico.Location = new System.Drawing.Point(513, 70);
            this.txtLogLexico.Name = "txtLogLexico";
            this.txtLogLexico.Size = new System.Drawing.Size(260, 179);
            this.txtLogLexico.TabIndex = 2;
            this.txtLogLexico.Text = "";
            // 
            // dgvTokens
            // 
            this.dgvTokens.AllowUserToAddRows = false;
            this.dgvTokens.AllowUserToDeleteRows = false;
            this.dgvTokens.AllowUserToOrderColumns = true;
            this.dgvTokens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTokens.Location = new System.Drawing.Point(31, 363);
            this.dgvTokens.Name = "dgvTokens";
            this.dgvTokens.Size = new System.Drawing.Size(887, 187);
            this.dgvTokens.TabIndex = 3;
            // 
            // btnSintactico
            // 
            this.btnSintactico.Location = new System.Drawing.Point(124, 255);
            this.btnSintactico.Name = "btnSintactico";
            this.btnSintactico.Size = new System.Drawing.Size(75, 23);
            this.btnSintactico.TabIndex = 4;
            this.btnSintactico.Text = "Sintactico";
            this.btnSintactico.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(518, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Log lexico";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(794, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Log Sintactico";
            // 
            // rtxtLogSintactico
            // 
            this.rtxtLogSintactico.Location = new System.Drawing.Point(789, 70);
            this.rtxtLogSintactico.Name = "rtxtLogSintactico";
            this.rtxtLogSintactico.Size = new System.Drawing.Size(260, 179);
            this.rtxtLogSintactico.TabIndex = 6;
            this.rtxtLogSintactico.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1073, 610);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rtxtLogSintactico);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSintactico);
            this.Controls.Add(this.dgvTokens);
            this.Controls.Add(this.txtLogLexico);
            this.Controls.Add(this.btnAnalisisLexico);
            this.Controls.Add(this.txtCodigo);
            this.Name = "Form1";
            this.Text = "LENAU";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox txtCodigo;
        private System.Windows.Forms.Button btnAnalisisLexico;
        private System.Windows.Forms.RichTextBox txtLogLexico;
        private System.Windows.Forms.DataGridView dgvTokens;
        private System.Windows.Forms.Button btnSintactico;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtxtLogSintactico;
    }
}

