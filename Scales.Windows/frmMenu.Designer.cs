namespace Scales.Windows
{
    partial class frmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            this.radStatusStrip1 = new Telerik.WinControls.UI.RadStatusStrip();
            this.ribbonTab1 = new Telerik.WinControls.UI.RibbonTab();
            this.radRibbonBarGroup5 = new Telerik.WinControls.UI.RadRibbonBarGroup();
            this.mImpresion = new Telerik.WinControls.UI.RadButtonElement();
            this.mBusquedas = new Telerik.WinControls.UI.RadButtonElement();
            this.radRibbonBarGroup6 = new Telerik.WinControls.UI.RadRibbonBarGroup();
            this.mGenerarGroup = new Telerik.WinControls.UI.RadButtonElement();
            this.radRibbonBarGroup7 = new Telerik.WinControls.UI.RadRibbonBarGroup();
            this.mControlApp = new Telerik.WinControls.UI.RadButtonElement();
            this.radRibbonBarGroup8 = new Telerik.WinControls.UI.RadRibbonBarGroup();
            this.mAbout = new Telerik.WinControls.UI.RadButtonElement();
            this.mHistorial = new Telerik.WinControls.UI.RadButtonElement();
            this.mExit = new Telerik.WinControls.UI.RadButtonElement();
            this.radRibbonBar1 = new Telerik.WinControls.UI.RadRibbonBar();
            this.radMenuItem1 = new Telerik.WinControls.UI.RadMenuItem();
            this.radMenuSeparatorItem1 = new Telerik.WinControls.UI.RadMenuSeparatorItem();
            this.radMenuItem2 = new Telerik.WinControls.UI.RadMenuItem();
            this.radMenuItem3 = new Telerik.WinControls.UI.RadMenuItem();
            this.office2007SilverTheme1 = new Telerik.WinControls.Themes.Office2007SilverTheme();
            this.office2013DarkTheme1 = new Telerik.WinControls.Themes.Office2013DarkTheme();
            ((System.ComponentModel.ISupportInitialize)(this.radStatusStrip1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radRibbonBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radStatusStrip1
            // 
            this.radStatusStrip1.Location = new System.Drawing.Point(0, 480);
            this.radStatusStrip1.Name = "radStatusStrip1";
            this.radStatusStrip1.Size = new System.Drawing.Size(1048, 26);
            this.radStatusStrip1.SizingGrip = false;
            this.radStatusStrip1.TabIndex = 1;
            this.radStatusStrip1.Text = "radStatusStrip1";
            // 
            // ribbonTab1
            // 
            this.ribbonTab1.AutoEllipsis = false;
            this.ribbonTab1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.ribbonTab1.IsSelected = true;
            this.ribbonTab1.Items.AddRange(new Telerik.WinControls.RadItem[] {
            this.radRibbonBarGroup5,
            this.radRibbonBarGroup6,
            this.radRibbonBarGroup7,
            this.radRibbonBarGroup8});
            this.ribbonTab1.Name = "ribbonTab1";
            this.ribbonTab1.Text = "Menu";
            this.ribbonTab1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // radRibbonBarGroup5
            // 
            this.radRibbonBarGroup5.Items.AddRange(new Telerik.WinControls.RadItem[] {
            this.mImpresion,
            this.mBusquedas});
            this.radRibbonBarGroup5.Name = "radRibbonBarGroup5";
            this.radRibbonBarGroup5.Text = "Busquedas";
            // 
            // mImpresion
            // 
            this.mImpresion.Image = global::Scales.Windows.Properties.Resources.print_42;
            this.mImpresion.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.mImpresion.Name = "mImpresion";
            this.mImpresion.Text = "Re-Impresion";
            this.mImpresion.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mImpresion.Click += new System.EventHandler(this.mImpresion_Click);
            // 
            // mBusquedas
            // 
            this.mBusquedas.Image = global::Scales.Windows.Properties.Resources.search_42;
            this.mBusquedas.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.mBusquedas.Name = "mBusquedas";
            this.mBusquedas.Text = "Busquedas";
            this.mBusquedas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mBusquedas.Click += new System.EventHandler(this.mBusquedas_Click);
            // 
            // radRibbonBarGroup6
            // 
            this.radRibbonBarGroup6.Items.AddRange(new Telerik.WinControls.RadItem[] {
            this.mGenerarGroup});
            this.radRibbonBarGroup6.Name = "radRibbonBarGroup6";
            this.radRibbonBarGroup6.Text = "Grupos";
            // 
            // mGenerarGroup
            // 
            this.mGenerarGroup.Image = global::Scales.Windows.Properties.Resources.barcode_421;
            this.mGenerarGroup.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.mGenerarGroup.Name = "mGenerarGroup";
            this.mGenerarGroup.Text = "Generar Grupo";
            this.mGenerarGroup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mGenerarGroup.Click += new System.EventHandler(this.mGenerarGroup_Click);
            // 
            // radRibbonBarGroup7
            // 
            this.radRibbonBarGroup7.Items.AddRange(new Telerik.WinControls.RadItem[] {
            this.mControlApp});
            this.radRibbonBarGroup7.Name = "radRibbonBarGroup7";
            this.radRibbonBarGroup7.Text = "Settings";
            // 
            // mControlApp
            // 
            this.mControlApp.Image = global::Scales.Windows.Properties.Resources.settings_48;
            this.mControlApp.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.mControlApp.Name = "mControlApp";
            this.mControlApp.Text = "Control App";
            this.mControlApp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mControlApp.Click += new System.EventHandler(this.mControlApp_Click);
            // 
            // radRibbonBarGroup8
            // 
            this.radRibbonBarGroup8.Items.AddRange(new Telerik.WinControls.RadItem[] {
            this.mAbout,
            this.mHistorial,
            this.mExit});
            this.radRibbonBarGroup8.Name = "radRibbonBarGroup8";
            this.radRibbonBarGroup8.Text = "Accesos";
            // 
            // mAbout
            // 
            this.mAbout.Image = global::Scales.Windows.Properties.Resources.sender_42;
            this.mAbout.Name = "mAbout";
            this.mAbout.Text = "About";
            this.mAbout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mAbout.Click += new System.EventHandler(this.mAbout_Click);
            // 
            // mHistorial
            // 
            this.mHistorial.Image = global::Scales.Windows.Properties.Resources.report_42;
            this.mHistorial.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.mHistorial.Name = "mHistorial";
            this.mHistorial.Text = "Historial";
            this.mHistorial.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mHistorial.Click += new System.EventHandler(this.mHistorial_Click);
            // 
            // mExit
            // 
            this.mExit.Image = global::Scales.Windows.Properties.Resources.Exit_42;
            this.mExit.Name = "mExit";
            this.mExit.Text = "Exit";
            this.mExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.mExit.Click += new System.EventHandler(this.mExit_Click);
            // 
            // radRibbonBar1
            // 
            this.radRibbonBar1.CommandTabs.AddRange(new Telerik.WinControls.RadItem[] {
            this.ribbonTab1});
            // 
            // 
            // 
            this.radRibbonBar1.ExitButton.Text = "Exit";
            this.radRibbonBar1.Location = new System.Drawing.Point(0, 0);
            this.radRibbonBar1.Name = "radRibbonBar1";
            // 
            // 
            // 
            this.radRibbonBar1.OptionsButton.Text = "Options";
            // 
            // 
            // 
            this.radRibbonBar1.RootElement.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
            this.radRibbonBar1.Size = new System.Drawing.Size(1048, 162);
            this.radRibbonBar1.StartMenuItems.AddRange(new Telerik.WinControls.RadItem[] {
            this.radMenuItem1,
            this.radMenuSeparatorItem1,
            this.radMenuItem2,
            this.radMenuItem3});
            this.radRibbonBar1.TabIndex = 0;
            this.radRibbonBar1.Text = "MODULO DE BALANZA - IMPRESIONES";
            this.radRibbonBar1.ThemeName = "Office2007Silver";
            this.radRibbonBar1.Click += new System.EventHandler(this.radRibbonBar1_Click);
            // 
            // radMenuItem1
            // 
            this.radMenuItem1.AccessibleDescription = "radMenuItem1";
            this.radMenuItem1.AccessibleName = "radMenuItem1";
            this.radMenuItem1.Name = "radMenuItem1";
            this.radMenuItem1.Text = "Inicio";
            // 
            // radMenuSeparatorItem1
            // 
            this.radMenuSeparatorItem1.Name = "radMenuSeparatorItem1";
            this.radMenuSeparatorItem1.Text = "radMenuSeparatorItem1";
            this.radMenuSeparatorItem1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radMenuItem2
            // 
            this.radMenuItem2.Name = "radMenuItem2";
            this.radMenuItem2.Text = "Cerrar Session";
            // 
            // radMenuItem3
            // 
            this.radMenuItem3.Name = "radMenuItem3";
            this.radMenuItem3.Text = "Salir";
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Scales.Windows.Properties.Resources.fondo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1048, 506);
            this.Controls.Add(this.radStatusStrip1);
            this.Controls.Add(this.radRibbonBar1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = null;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMenu";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "MODULO DE BALANZA - IMPRESIONES";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radStatusStrip1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radRibbonBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadStatusStrip radStatusStrip1;
        private Telerik.WinControls.UI.RibbonTab ribbonTab1;
        private Telerik.WinControls.UI.RadButtonElement mImpresion;
        private Telerik.WinControls.UI.RadButtonElement mBusquedas;
        private Telerik.WinControls.UI.RadButtonElement mGenerarGroup;
        private Telerik.WinControls.UI.RadButtonElement mHistorial;
        private Telerik.WinControls.UI.RadButtonElement mAbout;
        private Telerik.WinControls.UI.RadButtonElement mExit;
        private Telerik.WinControls.UI.RadRibbonBar radRibbonBar1;
        private Telerik.WinControls.UI.RadMenuItem radMenuItem1;
        private Telerik.WinControls.UI.RadMenuSeparatorItem radMenuSeparatorItem1;
        private Telerik.WinControls.UI.RadMenuItem radMenuItem2;
        private Telerik.WinControls.UI.RadMenuItem radMenuItem3;
        private Telerik.WinControls.Themes.Office2007SilverTheme office2007SilverTheme1;
        private Telerik.WinControls.Themes.Office2013DarkTheme office2013DarkTheme1;
        private Telerik.WinControls.UI.RadButtonElement mControlApp;
        private Telerik.WinControls.UI.RadRibbonBarGroup radRibbonBarGroup5;
        private Telerik.WinControls.UI.RadRibbonBarGroup radRibbonBarGroup6;
        private Telerik.WinControls.UI.RadRibbonBarGroup radRibbonBarGroup7;
        private Telerik.WinControls.UI.RadRibbonBarGroup radRibbonBarGroup8;
    }
}
