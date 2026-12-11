namespace Test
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.test_ClockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.test_ExponentialRNGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.test_SSQSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.richTextBox = new System.Windows.Forms.RichTextBox();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.testToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // testToolStripMenuItem
            // 
            this.testToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.test_ClockToolStripMenuItem,
            this.test_ExponentialRNGToolStripMenuItem,
            this.test_SSQSToolStripMenuItem});
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            this.testToolStripMenuItem.Size = new System.Drawing.Size(49, 24);
            this.testToolStripMenuItem.Text = "Test";
            // 
            // test_ClockToolStripMenuItem
            // 
            this.test_ClockToolStripMenuItem.Name = "test_ClockToolStripMenuItem";
            this.test_ClockToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.test_ClockToolStripMenuItem.Text = "Clock";
            this.test_ClockToolStripMenuItem.Click += new System.EventHandler(this.Test_ClockToolStripMenuItem_Click);
            // 
            // test_ExponentialRNGToolStripMenuItem
            // 
            this.test_ExponentialRNGToolStripMenuItem.Name = "test_ExponentialRNGToolStripMenuItem";
            this.test_ExponentialRNGToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.test_ExponentialRNGToolStripMenuItem.Text = "Exponential RNG";
            this.test_ExponentialRNGToolStripMenuItem.Click += new System.EventHandler(this.Test_ExponentialRNGToolStripMenuItem_Click);
            // 
            // test_SSQSToolStripMenuItem
            // 
            this.test_SSQSToolStripMenuItem.Name = "test_SSQSToolStripMenuItem";
            this.test_SSQSToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.test_SSQSToolStripMenuItem.Text = "SSQS";
            this.test_SSQSToolStripMenuItem.Click += new System.EventHandler(this.Test_SSQSToolStripMenuItem_Click);
            // 
            // richTextBox
            // 
            this.richTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox.Location = new System.Drawing.Point(0, 28);
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.Size = new System.Drawing.Size(800, 422);
            this.richTextBox.TabIndex = 1;
            this.richTextBox.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.richTextBox);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem test_ClockToolStripMenuItem;
        private System.Windows.Forms.RichTextBox richTextBox;
        private System.Windows.Forms.ToolStripMenuItem test_ExponentialRNGToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem test_SSQSToolStripMenuItem;
    }
}

