namespace Kolcsonzesasztal
{
    partial class MainForm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fájlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hozzáadásToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxugynev = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.statisztikaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kölcsönzésekToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.legdrágábbToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.legnépszerűbbMárkaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statisztika2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.átlagIdőToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.összesítettDíjToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.decemberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.dataGridView1.Location = new System.Drawing.Point(0, 24);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(741, 543);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.Location = new System.Drawing.Point(215, 195);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(145, 41);
            this.button1.TabIndex = 1;
            this.button1.Text = "Szűrés";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fájlToolStripMenuItem,
            this.hozzáadásToolStripMenuItem,
            this.statisztikaToolStripMenuItem,
            this.statisztika2ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1313, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fájlToolStripMenuItem
            // 
            this.fájlToolStripMenuItem.Name = "fájlToolStripMenuItem";
            this.fájlToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fájlToolStripMenuItem.Text = "Fájl";
            this.fájlToolStripMenuItem.Click += new System.EventHandler(this.fájlToolStripMenuItem_Click);
            // 
            // hozzáadásToolStripMenuItem
            // 
            this.hozzáadásToolStripMenuItem.Name = "hozzáadásToolStripMenuItem";
            this.hozzáadásToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.hozzáadásToolStripMenuItem.Text = "Hozzáadás";
            this.hozzáadásToolStripMenuItem.Click += new System.EventHandler(this.hozzáadásToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(140, 148);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Ügyfél neve";
            // 
            // textBoxugynev
            // 
            this.textBoxugynev.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBoxugynev.Location = new System.Drawing.Point(215, 145);
            this.textBoxugynev.Name = "textBoxugynev";
            this.textBoxugynev.Size = new System.Drawing.Size(231, 20);
            this.textBoxugynev.TabIndex = 16;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.textBoxugynev);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(741, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(572, 543);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // statisztikaToolStripMenuItem
            // 
            this.statisztikaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kölcsönzésekToolStripMenuItem,
            this.legdrágábbToolStripMenuItem,
            this.legnépszerűbbMárkaToolStripMenuItem});
            this.statisztikaToolStripMenuItem.Name = "statisztikaToolStripMenuItem";
            this.statisztikaToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.statisztikaToolStripMenuItem.Text = "Statisztika";
            this.statisztikaToolStripMenuItem.Click += new System.EventHandler(this.statisztikaToolStripMenuItem_Click);
            // 
            // kölcsönzésekToolStripMenuItem
            // 
            this.kölcsönzésekToolStripMenuItem.Name = "kölcsönzésekToolStripMenuItem";
            this.kölcsönzésekToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.kölcsönzésekToolStripMenuItem.Text = "kölcsönzések";
            this.kölcsönzésekToolStripMenuItem.Click += new System.EventHandler(this.kölcsönzésekToolStripMenuItem_Click);
            // 
            // legdrágábbToolStripMenuItem
            // 
            this.legdrágábbToolStripMenuItem.Name = "legdrágábbToolStripMenuItem";
            this.legdrágábbToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.legdrágábbToolStripMenuItem.Text = "legdrágább";
            this.legdrágábbToolStripMenuItem.Click += new System.EventHandler(this.legdrágábbToolStripMenuItem_Click);
            // 
            // legnépszerűbbMárkaToolStripMenuItem
            // 
            this.legnépszerűbbMárkaToolStripMenuItem.Name = "legnépszerűbbMárkaToolStripMenuItem";
            this.legnépszerűbbMárkaToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.legnépszerűbbMárkaToolStripMenuItem.Text = "legnépszerűbb márka";
            this.legnépszerűbbMárkaToolStripMenuItem.Click += new System.EventHandler(this.legnépszerűbbMárkaToolStripMenuItem_Click);
            // 
            // statisztika2ToolStripMenuItem
            // 
            this.statisztika2ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.átlagIdőToolStripMenuItem,
            this.összesítettDíjToolStripMenuItem,
            this.decemberToolStripMenuItem});
            this.statisztika2ToolStripMenuItem.Name = "statisztika2ToolStripMenuItem";
            this.statisztika2ToolStripMenuItem.Size = new System.Drawing.Size(77, 20);
            this.statisztika2ToolStripMenuItem.Text = "Statisztika2";
            // 
            // átlagIdőToolStripMenuItem
            // 
            this.átlagIdőToolStripMenuItem.Name = "átlagIdőToolStripMenuItem";
            this.átlagIdőToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.átlagIdőToolStripMenuItem.Text = "átlag idő";
            this.átlagIdőToolStripMenuItem.Click += new System.EventHandler(this.átlagIdőToolStripMenuItem_Click);
            // 
            // összesítettDíjToolStripMenuItem
            // 
            this.összesítettDíjToolStripMenuItem.Name = "összesítettDíjToolStripMenuItem";
            this.összesítettDíjToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.összesítettDíjToolStripMenuItem.Text = "összesített díj";
            this.összesítettDíjToolStripMenuItem.Click += new System.EventHandler(this.összesítettDíjToolStripMenuItem_Click);
            // 
            // decemberToolStripMenuItem
            // 
            this.decemberToolStripMenuItem.Name = "decemberToolStripMenuItem";
            this.decemberToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.decemberToolStripMenuItem.Text = "2025. december";
            this.decemberToolStripMenuItem.Click += new System.EventHandler(this.decemberToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1313, 567);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fájlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hozzáadásToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxugynev;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ToolStripMenuItem statisztikaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kölcsönzésekToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem legdrágábbToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem legnépszerűbbMárkaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem statisztika2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem átlagIdőToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem összesítettDíjToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem decemberToolStripMenuItem;
    }
}

