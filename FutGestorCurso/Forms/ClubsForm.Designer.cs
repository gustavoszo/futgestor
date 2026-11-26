namespace FutGestorCurso.Forms
{
    partial class ClubsForm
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
            clubsDataGridView = new DataGridView();
            tableLayoutPanel = new TableLayoutPanel();
            dataFlowLayoutPanel = new FlowLayoutPanel();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            cityLabel = new Label();
            cityTextBox = new TextBox();
            stadiumLabel = new Label();
            stadiumTextBox = new TextBox();
            foundationLabel = new Label();
            foundationComboBox = new ComboBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            createButton = new Button();
            updateButton = new Button();
            cancelButton = new Button();
            deleteButton = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            idLabel = new Label();
            idTextBox = new TextBox();
            mainTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)clubsDataGridView).BeginInit();
            tableLayoutPanel.SuspendLayout();
            dataFlowLayoutPanel.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // mainTableLayoutPanel
            // 
            mainTableLayoutPanel.BackColor = Color.Honeydew;
            mainTableLayoutPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            mainTableLayoutPanel.ColumnCount = 1;
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(clubsDataGridView, 0, 1);
            mainTableLayoutPanel.Controls.Add(tableLayoutPanel, 0, 0);
            mainTableLayoutPanel.Dock = DockStyle.Fill;
            mainTableLayoutPanel.Location = new Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 2;
            mainTableLayoutPanel.RowStyles.Add(new RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Size = new Size(767, 510);
            mainTableLayoutPanel.TabIndex = 0;
            // 
            // clubsDataGridView
            // 
            clubsDataGridView.AllowUserToAddRows = false;
            clubsDataGridView.AllowUserToDeleteRows = false;
            clubsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            clubsDataGridView.BackgroundColor = SystemColors.ControlLightLight;
            clubsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            clubsDataGridView.Dock = DockStyle.Fill;
            clubsDataGridView.GridColor = SystemColors.Window;
            clubsDataGridView.Location = new Point(4, 228);
            clubsDataGridView.Name = "clubsDataGridView";
            clubsDataGridView.RowHeadersWidth = 51;
            clubsDataGridView.Size = new Size(759, 278);
            clubsDataGridView.TabIndex = 0;
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel.ColumnCount = 1;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel.Controls.Add(dataFlowLayoutPanel, 0, 0);
            tableLayoutPanel.Controls.Add(flowLayoutPanel1, 0, 1);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(4, 4);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 2;
            tableLayoutPanel.RowStyles.Add(new RowStyle());
            tableLayoutPanel.RowStyles.Add(new RowStyle());
            tableLayoutPanel.Size = new Size(759, 217);
            tableLayoutPanel.TabIndex = 1;
            // 
            // dataFlowLayoutPanel
            // 
            dataFlowLayoutPanel.Controls.Add(idLabel);
            dataFlowLayoutPanel.Controls.Add(idTextBox);
            dataFlowLayoutPanel.Controls.Add(nameLabel);
            dataFlowLayoutPanel.Controls.Add(nameTextBox);
            dataFlowLayoutPanel.Controls.Add(cityLabel);
            dataFlowLayoutPanel.Controls.Add(cityTextBox);
            dataFlowLayoutPanel.Controls.Add(stadiumLabel);
            dataFlowLayoutPanel.Controls.Add(stadiumTextBox);
            dataFlowLayoutPanel.Controls.Add(foundationLabel);
            dataFlowLayoutPanel.Controls.Add(foundationComboBox);
            dataFlowLayoutPanel.Dock = DockStyle.Fill;
            dataFlowLayoutPanel.Location = new Point(4, 4);
            dataFlowLayoutPanel.Name = "dataFlowLayoutPanel";
            dataFlowLayoutPanel.Size = new Size(751, 163);
            dataFlowLayoutPanel.TabIndex = 2;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(316, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(50, 20);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Nome";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(372, 3);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(277, 27);
            nameTextBox.TabIndex = 1;
            // 
            // cityLabel
            // 
            cityLabel.AutoSize = true;
            cityLabel.Location = new Point(655, 0);
            cityLabel.Name = "cityLabel";
            cityLabel.Size = new Size(56, 20);
            cityLabel.TabIndex = 2;
            cityLabel.Text = "Cidade";
            // 
            // cityTextBox
            // 
            cityTextBox.Location = new Point(3, 36);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.Size = new Size(283, 27);
            cityTextBox.TabIndex = 3;
            // 
            // stadiumLabel
            // 
            stadiumLabel.AutoSize = true;
            stadiumLabel.Location = new Point(292, 33);
            stadiumLabel.Name = "stadiumLabel";
            stadiumLabel.Size = new Size(58, 20);
            stadiumLabel.TabIndex = 4;
            stadiumLabel.Text = "Estádio";
            // 
            // stadiumTextBox
            // 
            stadiumTextBox.Location = new Point(356, 36);
            stadiumTextBox.Name = "stadiumTextBox";
            stadiumTextBox.Size = new Size(302, 27);
            stadiumTextBox.TabIndex = 5;
            // 
            // foundationLabel
            // 
            foundationLabel.AutoSize = true;
            foundationLabel.Location = new Point(664, 33);
            foundationLabel.Name = "foundationLabel";
            foundationLabel.Size = new Size(73, 20);
            foundationLabel.TabIndex = 6;
            foundationLabel.Text = "Fundação";
            // 
            // foundationComboBox
            // 
            foundationComboBox.FormattingEnabled = true;
            foundationComboBox.Location = new Point(3, 69);
            foundationComboBox.Name = "foundationComboBox";
            foundationComboBox.Size = new Size(183, 28);
            foundationComboBox.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.Controls.Add(createButton);
            flowLayoutPanel1.Controls.Add(updateButton);
            flowLayoutPanel1.Controls.Add(cancelButton);
            flowLayoutPanel1.Controls.Add(deleteButton);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(4, 174);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(751, 39);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // createButton
            // 
            createButton.AutoSize = true;
            createButton.Location = new Point(3, 3);
            createButton.Name = "createButton";
            createButton.Size = new Size(90, 30);
            createButton.TabIndex = 0;
            createButton.Text = "Criar";
            createButton.UseVisualStyleBackColor = true;
            // 
            // updateButton
            // 
            updateButton.Location = new Point(99, 3);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(94, 29);
            updateButton.TabIndex = 1;
            updateButton.Text = "Atualizar";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Visible = false;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(199, 3);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(94, 29);
            cancelButton.TabIndex = 2;
            cancelButton.Text = "Cancelar";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Visible = false;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(299, 3);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(94, 29);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "Remover";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Visible = false;
            // 
            // idLabel
            // 
            idLabel.AutoSize = true;
            idLabel.Location = new Point(3, 0);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(24, 20);
            idLabel.TabIndex = 8;
            idLabel.Text = "ID";
            // 
            // idTextBox
            // 
            idTextBox.Enabled = false;
            idTextBox.Location = new Point(33, 3);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(277, 27);
            idTextBox.TabIndex = 9;
            // 
            // ClubsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(767, 510);
            Controls.Add(mainTableLayoutPanel);
            Name = "ClubsForm";
            ShowIcon = false;
            Text = "Times";
            mainTableLayoutPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)clubsDataGridView).EndInit();
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            dataFlowLayoutPanel.ResumeLayout(false);
            dataFlowLayoutPanel.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainTableLayoutPanel;
        private DataGridView clubsDataGridView;
        private TableLayoutPanel tableLayoutPanel;
        private FlowLayoutPanel dataFlowLayoutPanel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label cityLabel;
        private TextBox cityTextBox;
        private Label stadiumLabel;
        private TextBox stadiumTextBox;
        private Label foundationLabel;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button createButton;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ComboBox foundationComboBox;
        private Button updateButton;
        private Button cancelButton;
        private Button deleteButton;
        private Label idLabel;
        private TextBox idTextBox;
    }
}