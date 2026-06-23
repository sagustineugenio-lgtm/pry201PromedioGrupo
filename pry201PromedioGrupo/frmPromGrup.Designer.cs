namespace pry201PromedioGrupo
{
    partial class frmPromGrup
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbCargProm = new System.Windows.Forms.GroupBox();
            this.gbPromMajor = new System.Windows.Forms.GroupBox();
            this.lblGrupoA = new System.Windows.Forms.Label();
            this.lblGrupoB = new System.Windows.Forms.Label();
            this.txtGrupoA = new System.Windows.Forms.TextBox();
            this.txtGrupoB = new System.Windows.Forms.TextBox();
            this.btnAgregarA = new System.Windows.Forms.Button();
            this.btnAgregarB = new System.Windows.Forms.Button();
            this.lstPromMax = new System.Windows.Forms.ListBox();
            this.btnRevisar = new System.Windows.Forms.Button();
            this.btnCargar = new System.Windows.Forms.Button();
            this.gbCargProm.SuspendLayout();
            this.gbPromMajor.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbCargProm
            // 
            this.gbCargProm.Controls.Add(this.btnCargar);
            this.gbCargProm.Controls.Add(this.btnAgregarB);
            this.gbCargProm.Controls.Add(this.btnAgregarA);
            this.gbCargProm.Controls.Add(this.txtGrupoB);
            this.gbCargProm.Controls.Add(this.txtGrupoA);
            this.gbCargProm.Controls.Add(this.lblGrupoB);
            this.gbCargProm.Controls.Add(this.lblGrupoA);
            this.gbCargProm.Location = new System.Drawing.Point(36, 26);
            this.gbCargProm.Name = "gbCargProm";
            this.gbCargProm.Size = new System.Drawing.Size(385, 141);
            this.gbCargProm.TabIndex = 0;
            this.gbCargProm.TabStop = false;
            this.gbCargProm.Text = "Cargar Promedios";
            // 
            // gbPromMajor
            // 
            this.gbPromMajor.Controls.Add(this.btnRevisar);
            this.gbPromMajor.Controls.Add(this.lstPromMax);
            this.gbPromMajor.Location = new System.Drawing.Point(36, 192);
            this.gbPromMajor.Name = "gbPromMajor";
            this.gbPromMajor.Size = new System.Drawing.Size(385, 228);
            this.gbPromMajor.TabIndex = 1;
            this.gbPromMajor.TabStop = false;
            this.gbPromMajor.Text = "Promedios Mas Altos";
            // 
            // lblGrupoA
            // 
            this.lblGrupoA.AutoSize = true;
            this.lblGrupoA.Location = new System.Drawing.Point(35, 38);
            this.lblGrupoA.Name = "lblGrupoA";
            this.lblGrupoA.Size = new System.Drawing.Size(46, 13);
            this.lblGrupoA.TabIndex = 0;
            this.lblGrupoA.Text = "Grupo A";
            // 
            // lblGrupoB
            // 
            this.lblGrupoB.AutoSize = true;
            this.lblGrupoB.Location = new System.Drawing.Point(35, 74);
            this.lblGrupoB.Name = "lblGrupoB";
            this.lblGrupoB.Size = new System.Drawing.Size(46, 13);
            this.lblGrupoB.TabIndex = 1;
            this.lblGrupoB.Text = "Grupo B";
            // 
            // txtGrupoA
            // 
            this.txtGrupoA.Location = new System.Drawing.Point(120, 35);
            this.txtGrupoA.Name = "txtGrupoA";
            this.txtGrupoA.Size = new System.Drawing.Size(100, 20);
            this.txtGrupoA.TabIndex = 2;
            // 
            // txtGrupoB
            // 
            this.txtGrupoB.Location = new System.Drawing.Point(120, 67);
            this.txtGrupoB.Name = "txtGrupoB";
            this.txtGrupoB.Size = new System.Drawing.Size(100, 20);
            this.txtGrupoB.TabIndex = 3;
            // 
            // btnAgregarA
            // 
            this.btnAgregarA.Location = new System.Drawing.Point(264, 33);
            this.btnAgregarA.Name = "btnAgregarA";
            this.btnAgregarA.Size = new System.Drawing.Size(98, 23);
            this.btnAgregarA.TabIndex = 4;
            this.btnAgregarA.Text = "Agregar";
            this.btnAgregarA.UseVisualStyleBackColor = true;
            this.btnAgregarA.Click += new System.EventHandler(this.btnAgregarA_Click);
            // 
            // btnAgregarB
            // 
            this.btnAgregarB.Location = new System.Drawing.Point(264, 69);
            this.btnAgregarB.Name = "btnAgregarB";
            this.btnAgregarB.Size = new System.Drawing.Size(98, 23);
            this.btnAgregarB.TabIndex = 5;
            this.btnAgregarB.Text = "Agregar";
            this.btnAgregarB.UseVisualStyleBackColor = true;
            this.btnAgregarB.Click += new System.EventHandler(this.btnAgregarB_Click);
            // 
            // lstPromMax
            // 
            this.lstPromMax.FormattingEnabled = true;
            this.lstPromMax.Location = new System.Drawing.Point(38, 31);
            this.lstPromMax.Name = "lstPromMax";
            this.lstPromMax.Size = new System.Drawing.Size(324, 95);
            this.lstPromMax.TabIndex = 0;
            // 
            // btnRevisar
            // 
            this.btnRevisar.Location = new System.Drawing.Point(120, 189);
            this.btnRevisar.Name = "btnRevisar";
            this.btnRevisar.Size = new System.Drawing.Size(146, 23);
            this.btnRevisar.TabIndex = 1;
            this.btnRevisar.Text = "Revisar";
            this.btnRevisar.UseVisualStyleBackColor = true;
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(120, 102);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(146, 23);
            this.btnCargar.TabIndex = 2;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            // 
            // frmPromGrup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(535, 450);
            this.Controls.Add(this.gbPromMajor);
            this.Controls.Add(this.gbCargProm);
            this.Name = "frmPromGrup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Principal";
            this.Load += new System.EventHandler(this.frmPromGrup_Load);
            this.gbCargProm.ResumeLayout(false);
            this.gbCargProm.PerformLayout();
            this.gbPromMajor.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbCargProm;
        private System.Windows.Forms.TextBox txtGrupoB;
        private System.Windows.Forms.TextBox txtGrupoA;
        private System.Windows.Forms.Label lblGrupoB;
        private System.Windows.Forms.Label lblGrupoA;
        private System.Windows.Forms.GroupBox gbPromMajor;
        private System.Windows.Forms.Button btnAgregarB;
        private System.Windows.Forms.Button btnAgregarA;
        private System.Windows.Forms.Button btnRevisar;
        private System.Windows.Forms.ListBox lstPromMax;
        private System.Windows.Forms.Button btnCargar;
    }
}

