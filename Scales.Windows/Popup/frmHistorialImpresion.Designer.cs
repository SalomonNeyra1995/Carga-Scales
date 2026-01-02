namespace Scales.Windows.Popup
{
    partial class frmHistorialImpresion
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHistorialImpresion));
            this.telerikMetroTouchTheme1 = new Telerik.WinControls.Themes.TelerikMetroTouchTheme();
            this.office2013DarkTheme1 = new Telerik.WinControls.Themes.Office2013DarkTheme();
            this.telerikMetroTheme1 = new Telerik.WinControls.Themes.TelerikMetroTheme();
            this.radGroupBox3 = new Telerik.WinControls.UI.RadGroupBox();
            this.rgvDatos = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox3)).BeginInit();
            this.radGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rgvDatos.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radGroupBox3
            // 
            this.radGroupBox3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox3.BackColor = System.Drawing.Color.White;
            this.radGroupBox3.Controls.Add(this.rgvDatos);
            this.radGroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGroupBox3.HeaderText = "HISTORIAL";
            this.radGroupBox3.Location = new System.Drawing.Point(3, 12);
            this.radGroupBox3.Name = "radGroupBox3";
            this.radGroupBox3.Size = new System.Drawing.Size(813, 328);
            this.radGroupBox3.TabIndex = 15;
            this.radGroupBox3.Text = "HISTORIAL";
            this.radGroupBox3.ThemeName = "TelerikMetroTouch";
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox3.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Text = "HISTORIAL";
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox3.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox3.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rgvDatos
            // 
            this.rgvDatos.Location = new System.Drawing.Point(9, 33);
            // 
            // 
            // 
            this.rgvDatos.MasterTemplate.AllowAddNewRow = false;
            gridViewTextBoxColumn1.FieldName = "FE_REGI";
            gridViewTextBoxColumn1.HeaderText = "Fec. Ingreso";
            gridViewTextBoxColumn1.Name = "FE_REGI";
            gridViewTextBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn1.Width = 150;
            gridViewTextBoxColumn2.FieldName = "FE_IMPR";
            gridViewTextBoxColumn2.HeaderText = "Fec. Impresión";
            gridViewTextBoxColumn2.Name = "FE_IMPR";
            gridViewTextBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn2.Width = 150;
            gridViewTextBoxColumn3.FieldName = "NO_USER_IMPR";
            gridViewTextBoxColumn3.HeaderText = "Usuario Impresion";
            gridViewTextBoxColumn3.Name = "NO_USER_IMPR";
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 150;
            gridViewTextBoxColumn4.FieldName = "NU_IMPR";
            gridViewTextBoxColumn4.HeaderText = "N° Impresión";
            gridViewTextBoxColumn4.Name = "NU_IMPR";
            gridViewTextBoxColumn4.Width = 80;
            gridViewTextBoxColumn5.FieldName = "MOTIVO_IMPR";
            gridViewTextBoxColumn5.HeaderText = "Motivo Reimpresion";
            gridViewTextBoxColumn5.Name = "MOTIVO_IMPR";
            gridViewTextBoxColumn5.Width = 250;
            this.rgvDatos.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5});
            this.rgvDatos.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.rgvDatos.Name = "rgvDatos";
            this.rgvDatos.ReadOnly = true;
            this.rgvDatos.Size = new System.Drawing.Size(796, 287);
            this.rgvDatos.TabIndex = 0;
            this.rgvDatos.Text = "radGridView1";
            this.rgvDatos.ThemeName = "ControlDefault";
            // 
            // frmHistorialImpresion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(818, 344);
            this.Controls.Add(this.radGroupBox3);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHistorialImpresion";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " . . : : IMPORTACIONES : : . .";
            this.ThemeName = "TelerikMetroTouch";
            this.Load += new System.EventHandler(this.frmIMPO_TipEnvio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox3)).EndInit();
            this.radGroupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rgvDatos.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.Themes.TelerikMetroTouchTheme telerikMetroTouchTheme1;
        private Telerik.WinControls.Themes.Office2013DarkTheme office2013DarkTheme1;
        private Telerik.WinControls.Themes.TelerikMetroTheme telerikMetroTheme1;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox3;
        private Telerik.WinControls.UI.RadGridView rgvDatos;
    }
}
