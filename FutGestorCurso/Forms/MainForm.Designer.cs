namespace FutGestorCurso.Forms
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
            mainTableLayoutPanel = new TableLayoutPanel();
            menuStrip = new MenuStrip();
            registerToolStripMenuItem = new ToolStripMenuItem();
            clubsMenuItemButton = new ToolStripMenuItem();
            playersMenuItemButton = new ToolStripMenuItem();
            partidasToolStripMenuItem = new ToolStripMenuItem();
            classificaçãoToolStripMenuItem = new ToolStripMenuItem();
            mainTableLayoutPanel.SuspendLayout();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // mainTableLayoutPanel
            // 
            mainTableLayoutPanel.BackColor = Color.Honeydew;
            mainTableLayoutPanel.ColumnCount = 1;
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(menuStrip, 0, 0);
            mainTableLayoutPanel.Dock = DockStyle.Fill;
            mainTableLayoutPanel.Location = new Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 2;
            mainTableLayoutPanel.RowStyles.Add(new RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Size = new Size(800, 450);
            mainTableLayoutPanel.TabIndex = 0;
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { registerToolStripMenuItem, partidasToolStripMenuItem, classificaçãoToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(800, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // registerToolStripMenuItem
            // 
            registerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clubsMenuItemButton, playersMenuItemButton });
            registerToolStripMenuItem.Name = "registerToolStripMenuItem";
            registerToolStripMenuItem.Size = new Size(88, 24);
            registerToolStripMenuItem.Text = "Cadastros";
            // 
            // clubsMenuItemButton
            // 
            clubsMenuItemButton.Name = "clubsMenuItemButton";
            clubsMenuItemButton.Size = new Size(224, 26);
            clubsMenuItemButton.Text = "Times";
            // 
            // playersMenuItemButton
            // 
            playersMenuItemButton.Name = "playersMenuItemButton";
            playersMenuItemButton.Size = new Size(224, 26);
            playersMenuItemButton.Text = "Jogadores";
            // 
            // partidasToolStripMenuItem
            // 
            partidasToolStripMenuItem.Name = "partidasToolStripMenuItem";
            partidasToolStripMenuItem.Size = new Size(75, 24);
            partidasToolStripMenuItem.Text = "Partidas";
            // 
            // classificaçãoToolStripMenuItem
            // 
            classificaçãoToolStripMenuItem.Name = "classificaçãoToolStripMenuItem";
            classificaçãoToolStripMenuItem.Size = new Size(108, 24);
            classificaçãoToolStripMenuItem.Text = "Classificação";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(mainTableLayoutPanel);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            ShowIcon = false;
            Text = "FutGestor";
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainTableLayoutPanel;
        private MenuStrip menuStrip;
        private ToolStripMenuItem registerToolStripMenuItem;
        private ToolStripMenuItem clubsMenuItemButton;
        private ToolStripMenuItem playersMenuItemButton;
        private ToolStripMenuItem partidasToolStripMenuItem;
        private ToolStripMenuItem classificaçãoToolStripMenuItem;
    }
}