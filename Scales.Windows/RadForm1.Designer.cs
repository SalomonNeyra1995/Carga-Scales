namespace Scales.Windows
{
    partial class RadForm1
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition6 = new Telerik.WinControls.UI.TableViewDefinition();
            this.telerikMetroTouchTheme1 = new Telerik.WinControls.Themes.TelerikMetroTouchTheme();
            this.office2007SilverTheme1 = new Telerik.WinControls.Themes.Office2007SilverTheme();
            this.telerikMetroBlueTheme1 = new Telerik.WinControls.Themes.TelerikMetroBlueTheme();
            this.office2013DarkTheme1 = new Telerik.WinControls.Themes.Office2013DarkTheme();
            this.radGridView1 = new Telerik.WinControls.UI.RadGridView();
            this.telerikMetroTheme1 = new Telerik.WinControls.Themes.TelerikMetroTheme();
            this.radGroupBox2 = new Telerik.WinControls.UI.RadGroupBox();
            this.rboTControlada = new Telerik.WinControls.UI.RadRadioButton();
            this.rboAnimalVivo = new Telerik.WinControls.UI.RadRadioButton();
            this.rboSHCCongelada = new Telerik.WinControls.UI.RadRadioButton();
            this.rboSHCValorada = new Telerik.WinControls.UI.RadRadioButton();
            this.rboSHCRefrigerada = new Telerik.WinControls.UI.RadRadioButton();
            this.rboSHCPeligrosa = new Telerik.WinControls.UI.RadRadioButton();
            this.rboSHCGeneral = new Telerik.WinControls.UI.RadRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.radGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridView1.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).BeginInit();
            this.radGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rboTControlada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboAnimalVivo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCCongelada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCValorada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCRefrigerada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCPeligrosa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCGeneral)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radGridView1
            // 
            this.radGridView1.Location = new System.Drawing.Point(53, 50);
            // 
            // 
            // 
            this.radGridView1.MasterTemplate.ViewDefinition = tableViewDefinition6;
            this.radGridView1.Name = "radGridView1";
            this.radGridView1.Size = new System.Drawing.Size(227, 144);
            this.radGridView1.TabIndex = 0;
            this.radGridView1.Text = "radGridView1";
            // 
            // radGroupBox2
            // 
            this.radGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox2.BackColor = System.Drawing.Color.White;
            this.radGroupBox2.Controls.Add(this.rboTControlada);
            this.radGroupBox2.Controls.Add(this.rboAnimalVivo);
            this.radGroupBox2.Controls.Add(this.rboSHCCongelada);
            this.radGroupBox2.Controls.Add(this.rboSHCValorada);
            this.radGroupBox2.Controls.Add(this.rboSHCRefrigerada);
            this.radGroupBox2.Controls.Add(this.rboSHCPeligrosa);
            this.radGroupBox2.Controls.Add(this.rboSHCGeneral);
            this.radGroupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGroupBox2.HeaderText = "TIPO ALMACENAJE    ";
            this.radGroupBox2.Location = new System.Drawing.Point(324, 43);
            this.radGroupBox2.Name = "radGroupBox2";
            this.radGroupBox2.Size = new System.Drawing.Size(170, 294);
            this.radGroupBox2.TabIndex = 13;
            this.radGroupBox2.Text = "TIPO ALMACENAJE    ";
            this.radGroupBox2.ThemeName = "TelerikMetroTouch";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radGroupBox2.GetChildAt(0).GetChildAt(1).GetChildAt(0))).Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox2.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Text = "TIPO ALMACENAJE    ";
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox2.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radGroupBox2.GetChildAt(0).GetChildAt(1).GetChildAt(2).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rboTControlada
            // 
            this.rboTControlada.Location = new System.Drawing.Point(17, 254);
            this.rboTControlada.Name = "rboTControlada";
            this.rboTControlada.Size = new System.Drawing.Size(124, 30);
            this.rboTControlada.TabIndex = 5;
            this.rboTControlada.TabStop = false;
            this.rboTControlada.Text = "T. CRTL GEN";
            this.rboTControlada.ThemeName = "TelerikMetroTouch";
            // 
            // rboAnimalVivo
            // 
            this.rboAnimalVivo.Location = new System.Drawing.Point(18, 220);
            this.rboAnimalVivo.Name = "rboAnimalVivo";
            this.rboAnimalVivo.Size = new System.Drawing.Size(135, 30);
            this.rboAnimalVivo.TabIndex = 4;
            this.rboAnimalVivo.TabStop = false;
            this.rboAnimalVivo.Text = "ANIMAL VIVO";
            this.rboAnimalVivo.ThemeName = "TelerikMetroTouch";
            // 
            // rboSHCCongelada
            // 
            this.rboSHCCongelada.Location = new System.Drawing.Point(17, 182);
            this.rboSHCCongelada.Name = "rboSHCCongelada";
            this.rboSHCCongelada.Size = new System.Drawing.Size(129, 30);
            this.rboSHCCongelada.TabIndex = 3;
            this.rboSHCCongelada.TabStop = false;
            this.rboSHCCongelada.Text = "CONGELADA";
            this.rboSHCCongelada.ThemeName = "TelerikMetroTouch";
            this.rboSHCCongelada.ToggleStateChanging += new Telerik.WinControls.UI.StateChangingEventHandler(this.rboSHCCongelada_ToggleStateChanging);
            // 
            // rboSHCValorada
            // 
            this.rboSHCValorada.Location = new System.Drawing.Point(17, 142);
            this.rboSHCValorada.Name = "rboSHCValorada";
            this.rboSHCValorada.Size = new System.Drawing.Size(118, 30);
            this.rboSHCValorada.TabIndex = 2;
            this.rboSHCValorada.TabStop = false;
            this.rboSHCValorada.Text = "VALORADA";
            this.rboSHCValorada.ThemeName = "TelerikMetroTouch";
            // 
            // rboSHCRefrigerada
            // 
            this.rboSHCRefrigerada.Location = new System.Drawing.Point(17, 102);
            this.rboSHCRefrigerada.Name = "rboSHCRefrigerada";
            this.rboSHCRefrigerada.Size = new System.Drawing.Size(136, 30);
            this.rboSHCRefrigerada.TabIndex = 1;
            this.rboSHCRefrigerada.TabStop = false;
            this.rboSHCRefrigerada.Text = "REFRIGERADA";
            this.rboSHCRefrigerada.ThemeName = "TelerikMetroTouch";
            this.rboSHCRefrigerada.ToggleStateChanging += new Telerik.WinControls.UI.StateChangingEventHandler(this.rboSHCRefrigerada_ToggleStateChanging);
            // 
            // rboSHCPeligrosa
            // 
            this.rboSHCPeligrosa.Location = new System.Drawing.Point(17, 62);
            this.rboSHCPeligrosa.Name = "rboSHCPeligrosa";
            this.rboSHCPeligrosa.Size = new System.Drawing.Size(117, 30);
            this.rboSHCPeligrosa.TabIndex = 1;
            this.rboSHCPeligrosa.TabStop = false;
            this.rboSHCPeligrosa.Text = "PELIGROSA";
            this.rboSHCPeligrosa.ThemeName = "TelerikMetroTouch";
            this.rboSHCPeligrosa.ToggleStateChanging += new Telerik.WinControls.UI.StateChangingEventHandler(this.rboSHCPeligrosa_ToggleStateChanging);
            // 
            // rboSHCGeneral
            // 
            this.rboSHCGeneral.Location = new System.Drawing.Point(17, 27);
            this.rboSHCGeneral.Name = "rboSHCGeneral";
            this.rboSHCGeneral.Size = new System.Drawing.Size(104, 30);
            this.rboSHCGeneral.TabIndex = 0;
            this.rboSHCGeneral.TabStop = false;
            this.rboSHCGeneral.Text = "GENERAL";
            this.rboSHCGeneral.ThemeName = "TelerikMetroTouch";
            // 
            // RadForm1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 381);
            this.Controls.Add(this.radGroupBox2);
            this.Controls.Add(this.radGridView1);
            this.Name = "RadForm1";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "RadForm1";
            ((System.ComponentModel.ISupportInitialize)(this.radGridView1.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).EndInit();
            this.radGroupBox2.ResumeLayout(false);
            this.radGroupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rboTControlada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboAnimalVivo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCCongelada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCValorada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCRefrigerada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCPeligrosa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rboSHCGeneral)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.Themes.TelerikMetroTouchTheme telerikMetroTouchTheme1;
        private Telerik.WinControls.Themes.Office2007SilverTheme office2007SilverTheme1;
        private Telerik.WinControls.Themes.TelerikMetroBlueTheme telerikMetroBlueTheme1;
        private Telerik.WinControls.Themes.Office2013DarkTheme office2013DarkTheme1;
        private Telerik.WinControls.UI.RadGridView radGridView1;
        private Telerik.WinControls.Themes.TelerikMetroTheme telerikMetroTheme1;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox2;
        private Telerik.WinControls.UI.RadRadioButton rboTControlada;
        private Telerik.WinControls.UI.RadRadioButton rboAnimalVivo;
        private Telerik.WinControls.UI.RadRadioButton rboSHCCongelada;
        private Telerik.WinControls.UI.RadRadioButton rboSHCValorada;
        private Telerik.WinControls.UI.RadRadioButton rboSHCRefrigerada;
        private Telerik.WinControls.UI.RadRadioButton rboSHCPeligrosa;
        private Telerik.WinControls.UI.RadRadioButton rboSHCGeneral;
    }
}
