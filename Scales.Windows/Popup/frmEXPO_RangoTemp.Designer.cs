namespace Scales.Windows.Popup
{
    partial class frmEXPO_RangoTemp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEXPO_RangoTemp));
            this.telerikMetroTouchTheme1 = new Telerik.WinControls.Themes.TelerikMetroTouchTheme();
            this.office2013DarkTheme1 = new Telerik.WinControls.Themes.Office2013DarkTheme();
            this.telerikMetroTheme1 = new Telerik.WinControls.Themes.TelerikMetroTheme();
            this.rboClase_1 = new Telerik.WinControls.UI.RadRadioButton();
            this.radGroupBox3 = new Telerik.WinControls.UI.RadGroupBox();
            this.rboClase_04 = new Telerik.WinControls.UI.RadRadioButton();
            this.rboClase_03 = new Telerik.WinControls.UI.RadRadioButton();
            this.rboClase_02 = new Telerik.WinControls.UI.RadRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox3)).BeginInit();
            this.radGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_04)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_03)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_02)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // rboClase_1
            // 
            this.rboClase_1.Location = new System.Drawing.Point(26, 44);
            this.rboClase_1.Name = "rboClase_1";
            this.rboClase_1.Size = new System.Drawing.Size(127, 30);
            this.rboClase_1.TabIndex = 1;
            this.rboClase_1.TabStop = false;
            this.rboClase_1.Text = "S/ CONTROL";
            this.rboClase_1.ThemeName = "TelerikMetroTouch";
            this.rboClase_1.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.rboClase_1_ToggleStateChanged);
            // 
            // radGroupBox3
            // 
            this.radGroupBox3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox3.BackColor = System.Drawing.Color.White;
            this.radGroupBox3.Controls.Add(this.rboClase_04);
            this.radGroupBox3.Controls.Add(this.rboClase_03);
            this.radGroupBox3.Controls.Add(this.rboClase_02);
            this.radGroupBox3.Controls.Add(this.rboClase_1);
            this.radGroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGroupBox3.HeaderText = "TIPO DE RANGO";
            this.radGroupBox3.Location = new System.Drawing.Point(7, 8);
            this.radGroupBox3.Name = "radGroupBox3";
            this.radGroupBox3.Size = new System.Drawing.Size(312, 241);
            this.radGroupBox3.TabIndex = 14;
            this.radGroupBox3.Text = "TIPO DE RANGO";
            this.radGroupBox3.ThemeName = "TelerikMetroTouch";
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox3.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Text = "TIPO DE RANGO";
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox3.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox3.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rboClase_04
            // 
            this.rboClase_04.Location = new System.Drawing.Point(26, 173);
            this.rboClase_04.Name = "rboClase_04";
            this.rboClase_04.Size = new System.Drawing.Size(211, 30);
            this.rboClase_04.TabIndex = 3;
            this.rboClase_04.TabStop = false;
            this.rboClase_04.Text = "CONGELADA  -10° A -20°";
            this.rboClase_04.ThemeName = "TelerikMetroTouch";
            this.rboClase_04.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.rboClase_04_ToggleStateChanged);
            // 
            // rboClase_03
            // 
            this.rboClase_03.Location = new System.Drawing.Point(26, 130);
            this.rboClase_03.Name = "rboClase_03";
            this.rboClase_03.Size = new System.Drawing.Size(206, 30);
            this.rboClase_03.TabIndex = 3;
            this.rboClase_03.TabStop = false;
            this.rboClase_03.Text = "REFRIGERADA  02° A 08°";
            this.rboClase_03.ThemeName = "TelerikMetroTouch";
            this.rboClase_03.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.rboClase_03_ToggleStateChanged);
            // 
            // rboClase_02
            // 
            this.rboClase_02.Location = new System.Drawing.Point(26, 87);
            this.rboClase_02.Name = "rboClase_02";
            this.rboClase_02.Size = new System.Drawing.Size(209, 30);
            this.rboClase_02.TabIndex = 2;
            this.rboClase_02.TabStop = false;
            this.rboClase_02.Text = "CONTROLADA  15° A 25°";
            this.rboClase_02.ThemeName = "TelerikMetroTouch";
            this.rboClase_02.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.rboClase_02_ToggleStateChanged);
            // 
            // frmEXPO_RangoTemp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(323, 253);
            this.Controls.Add(this.radGroupBox3);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEXPO_RangoTemp";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SELECCION RANGO DE TEMP:";
            this.ThemeName = "TelerikMetroTouch";
            this.Load += new System.EventHandler(this.frmEXPO_ClaseDGR_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox3)).EndInit();
            this.radGroupBox3.ResumeLayout(false);
            this.radGroupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_04)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_03)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboClase_02)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.Themes.TelerikMetroTouchTheme telerikMetroTouchTheme1;
        private Telerik.WinControls.Themes.Office2013DarkTheme office2013DarkTheme1;
        private Telerik.WinControls.Themes.TelerikMetroTheme telerikMetroTheme1;
        private Telerik.WinControls.UI.RadRadioButton rboClase_1;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox3;
        private Telerik.WinControls.UI.RadRadioButton rboClase_04;
        private Telerik.WinControls.UI.RadRadioButton rboClase_03;
        private Telerik.WinControls.UI.RadRadioButton rboClase_02;
    }
}
