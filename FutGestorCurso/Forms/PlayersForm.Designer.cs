namespace FutGestorCurso.Forms
{
    partial class PlayersForm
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
            tableLayoutPanel2 = new TableLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            createButton = new Button();
            updateButton = new Button();
            cancelButton = new Button();
            deleteButton = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            idLabel = new Label();
            idTextBox = new TextBox();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            positionLabel = new Label();
            positionComboBox = new ComboBox();
            numberLabel = new Label();
            numberTextBox = new TextBox();
            birthLabel = new Label();
            birthDateTimePicker = new DateTimePicker();
            clubLabel = new Label();
            clubComboBox = new ComboBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            clubFilterComboBox = new ComboBox();
            playersDataGridView = new DataGridView();
            mainTableLayoutPanel.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)playersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // mainTableLayoutPanel
            // 
            mainTableLayoutPanel.BackColor = Color.Honeydew;
            mainTableLayoutPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            mainTableLayoutPanel.ColumnCount = 1;
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 0);
            mainTableLayoutPanel.Controls.Add(tableLayoutPanel1, 0, 1);
            mainTableLayoutPanel.Dock = DockStyle.Fill;
            mainTableLayoutPanel.Location = new Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 2;
            mainTableLayoutPanel.RowStyles.Add(new RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Size = new Size(935, 702);
            mainTableLayoutPanel.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(flowLayoutPanel2, 0, 1);
            tableLayoutPanel2.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(4, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.Size = new Size(927, 125);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.Controls.Add(createButton);
            flowLayoutPanel2.Controls.Add(updateButton);
            flowLayoutPanel2.Controls.Add(cancelButton);
            flowLayoutPanel2.Controls.Add(deleteButton);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.Location = new Point(4, 85);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(919, 36);
            flowLayoutPanel2.TabIndex = 4;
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
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(idLabel);
            flowLayoutPanel1.Controls.Add(idTextBox);
            flowLayoutPanel1.Controls.Add(nameLabel);
            flowLayoutPanel1.Controls.Add(nameTextBox);
            flowLayoutPanel1.Controls.Add(positionLabel);
            flowLayoutPanel1.Controls.Add(positionComboBox);
            flowLayoutPanel1.Controls.Add(numberLabel);
            flowLayoutPanel1.Controls.Add(numberTextBox);
            flowLayoutPanel1.Controls.Add(birthLabel);
            flowLayoutPanel1.Controls.Add(birthDateTimePicker);
            flowLayoutPanel1.Controls.Add(clubLabel);
            flowLayoutPanel1.Controls.Add(clubComboBox);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(4, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(919, 74);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // idLabel
            // 
            idLabel.AutoSize = true;
            idLabel.Location = new Point(3, 0);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(24, 20);
            idLabel.TabIndex = 10;
            idLabel.Text = "ID";
            // 
            // idTextBox
            // 
            idTextBox.Enabled = false;
            idTextBox.Location = new Point(33, 3);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(77, 27);
            idTextBox.TabIndex = 11;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(116, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(50, 20);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Nome";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(172, 3);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(261, 27);
            nameTextBox.TabIndex = 1;
            // 
            // positionLabel
            // 
            positionLabel.AutoSize = true;
            positionLabel.Location = new Point(439, 0);
            positionLabel.Name = "positionLabel";
            positionLabel.Size = new Size(59, 20);
            positionLabel.TabIndex = 2;
            positionLabel.Text = "Posição";
            // 
            // positionComboBox
            // 
            positionComboBox.FormattingEnabled = true;
            positionComboBox.Location = new Point(504, 3);
            positionComboBox.Name = "positionComboBox";
            positionComboBox.Size = new Size(273, 28);
            positionComboBox.TabIndex = 3;
            // 
            // numberLabel
            // 
            numberLabel.AutoSize = true;
            numberLabel.Location = new Point(3, 34);
            numberLabel.Name = "numberLabel";
            numberLabel.Size = new Size(134, 20);
            numberLabel.TabIndex = 4;
            numberLabel.Text = "Número da camisa";
            // 
            // numberTextBox
            // 
            numberTextBox.Location = new Point(143, 37);
            numberTextBox.Name = "numberTextBox";
            numberTextBox.Size = new Size(82, 27);
            numberTextBox.TabIndex = 5;
            // 
            // birthLabel
            // 
            birthLabel.AutoSize = true;
            birthLabel.Location = new Point(231, 34);
            birthLabel.Name = "birthLabel";
            birthLabel.Size = new Size(142, 20);
            birthLabel.TabIndex = 6;
            birthLabel.Text = "Data de nascimento";
            // 
            // birthDateTimePicker
            // 
            birthDateTimePicker.Location = new Point(379, 37);
            birthDateTimePicker.Name = "birthDateTimePicker";
            birthDateTimePicker.Size = new Size(179, 27);
            birthDateTimePicker.TabIndex = 7;
            // 
            // clubLabel
            // 
            clubLabel.AutoSize = true;
            clubLabel.Location = new Point(564, 34);
            clubLabel.Name = "clubLabel";
            clubLabel.Size = new Size(47, 20);
            clubLabel.TabIndex = 8;
            clubLabel.Text = "Clube";
            // 
            // clubComboBox
            // 
            clubComboBox.FormattingEnabled = true;
            clubComboBox.Location = new Point(617, 37);
            clubComboBox.Name = "clubComboBox";
            clubComboBox.Size = new Size(222, 28);
            clubComboBox.TabIndex = 9;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(clubFilterComboBox, 0, 0);
            tableLayoutPanel1.Controls.Add(playersDataGridView, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(4, 136);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100.000008F));
            tableLayoutPanel1.Size = new Size(927, 562);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // clubFilterComboBox
            // 
            clubFilterComboBox.FormattingEnabled = true;
            clubFilterComboBox.Location = new Point(4, 4);
            clubFilterComboBox.Name = "clubFilterComboBox";
            clubFilterComboBox.Size = new Size(200, 28);
            clubFilterComboBox.TabIndex = 0;
            // 
            // playersDataGridView
            // 
            playersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            playersDataGridView.BackgroundColor = SystemColors.ControlLightLight;
            playersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            playersDataGridView.Dock = DockStyle.Fill;
            playersDataGridView.Location = new Point(4, 39);
            playersDataGridView.Name = "playersDataGridView";
            playersDataGridView.RowHeadersWidth = 51;
            playersDataGridView.Size = new Size(919, 519);
            playersDataGridView.TabIndex = 1;
            // 
            // PlayersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(935, 702);
            Controls.Add(mainTableLayoutPanel);
            Name = "PlayersForm";
            ShowIcon = false;
            Text = "Jogadores";
            mainTableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)playersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainTableLayoutPanel;
        private TableLayoutPanel tableLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label positionLabel;
        private ComboBox positionComboBox;
        private Label numberLabel;
        private TextBox numberTextBox;
        private Label birthLabel;
        private DateTimePicker birthDateTimePicker;
        private Label clubLabel;
        private ComboBox clubComboBox;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button createButton;
        private Button updateButton;
        private Button cancelButton;
        private Button deleteButton;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox clubFilterComboBox;
        private DataGridView playersDataGridView;
        private Label idLabel;
        private TextBox idTextBox;
    }
}