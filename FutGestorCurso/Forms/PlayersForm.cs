using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FutGestorCurso.Models;
using FutGestorCurso.Services;
using static FutGestorCurso.Models.Player;

namespace FutGestorCurso.Forms
{
    public partial class PlayersForm : Form
    {
        public readonly ClubService ClubService;
        public readonly PlayerService PlayerService;

        public PlayersForm(ClubService clubService, PlayerService playerService)
        {
            ClubService = clubService;
            PlayerService = playerService;
            InitializeComponent();
            LoadData();
            AttachEventHandlers();
        }

        #region Inicialização da classe e dos dados

        public void AttachEventHandlers()
        {
            createButton.Click += CreateButton_Click;
            updateButton.Click += UpdateButton_Click;
            cancelButton.Click += CancelButton_Click;
            deleteButton.Click += DeleteButton_Click;
            clubFilterComboBox.SelectedValueChanged += ClubFilterComboBox_SelectedValueChanged;

            playersDataGridView.CellDoubleClick += PlayersDataGridView_CellDoubleClick;
        }

        private void LoadData()
        {
            clubComboBox.DisplayMember = "Name";
            clubComboBox.ValueMember = "Id";

            clubComboBox.DataSource = ClubService.GetAll();
            clubFilterComboBox.DataSource = ClubService.GetAll();

            positionComboBox.DataSource = Enum.GetValues(typeof(POSITION));

            UpdatePlayersTable();
        }

        #endregion

        #region Métodos para a tabela de jogadores

        private void UpdatePlayersTable(Club? club = null)
        {
            playersDataGridView.DataSource = null;

            if (club == null)
                playersDataGridView.DataSource = PlayerService.GetAll();
            else
                playersDataGridView.DataSource = PlayerService.GetAllByClub(club);
        }

        #endregion

        #region Eventos dos componentes da tela

        private void ClubFilterComboBox_SelectedValueChanged(object? sender, EventArgs e)
        {
            Club selectedClub = clubFilterComboBox.SelectedItem as Club;

            if (selectedClub != null)
                UpdatePlayersTable(selectedClub);
        }

        private void PlayersDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var player = (Player)playersDataGridView.Rows[e.RowIndex].DataBoundItem;

            UpdatePlayer(player);
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Você quer realmente remover esse jogador?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                PlayerService.Delete(Convert.ToInt32(idTextBox.Text));
                MessageBox.Show($"O jogador '{nameTextBox.Text}' foi removido com sucesso!");
                UpdatePlayersTable(clubFilterComboBox.SelectedItem as Club);
                CleanFields();
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            if (validate())
            {
                Player player = new Player(
                    Convert.ToInt32(idTextBox.Text),
                    nameTextBox.Text,
                    (POSITION)positionComboBox.SelectedItem,
                    Convert.ToInt32(numberTextBox.Text),
                    birthDateTimePicker.Value,
                    (Club)clubComboBox.SelectedItem
                );

                PlayerService.Update(player);
                MessageBox.Show($"O jogador '{nameTextBox.Text}' foi atualizado com sucesso!", "Jogadores");
                UpdatePlayersTable(clubFilterComboBox.SelectedItem as Club ?? null);
            }
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            CleanFields();
        }

        private void CreateButton_Click(object? sender, EventArgs e)
        {
            if (validate())
            {
                Player player = new Player(
                    nameTextBox.Text,
                    (POSITION)positionComboBox.SelectedItem,
                    Convert.ToInt32(numberTextBox.Text),
                    birthDateTimePicker.Value,
                    (Club)clubComboBox.SelectedItem
                );

                PlayerService.Create(player);
                MessageBox.Show($"O jogador '{nameTextBox.Text}' foi criado com sucesso!", "Jogadores");
                UpdatePlayersTable(clubFilterComboBox.SelectedItem as Club ?? null);
                CleanFields();
            }
        }

        #endregion

        #region Métodos auxiliares

        private void CleanFields()
        {
            createButton.Visible = true;
            updateButton.Visible = false;
            cancelButton.Visible = false;
            deleteButton.Visible = false;

            idTextBox.Text = string.Empty;
            nameTextBox.Text = string.Empty;
            positionComboBox.SelectedItem = null;
            numberTextBox.Text = string.Empty;
            birthDateTimePicker.Value = DateTime.Today;
            clubComboBox.SelectedItem = null;
        }

        private void UpdatePlayer(Player player)
        {
            createButton.Visible = false;
            updateButton.Visible = true;
            cancelButton.Visible = true;
            deleteButton.Visible = true;

            idTextBox.Text = player.Id.ToString();
            nameTextBox.Text = player.Name;
            positionComboBox.Text = player.Position.ToString();
            numberTextBox.Text = player.Number.ToString();
            birthDateTimePicker.Value = player.Date;
            clubComboBox.SelectedItem = clubComboBox.Items.Cast<Club>().FirstOrDefault(c => c.Id == player.Club.Id);
        }

        private bool validate()
        {
            bool validate = true;

            if (nameTextBox.Text.Trim() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Preencha o nome do jogador.", "Validação");
            }

            if (numberTextBox.Text.Trim() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Preencha o número da camisa.", "Validação");
            }

            if (!int.TryParse(numberTextBox.Text.Trim(), out int number))
            {
                validate = false;
                MessageBox.Show("O número da camisa precisa ser um número.", "Validação");
            }

            if (positionComboBox.SelectedItem == null || positionComboBox.SelectedItem.ToString() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Selecione a posição do jogador.", "Validação");
            }

            if (string.IsNullOrEmpty(birthDateTimePicker.Text))
            {
                validate = false;
                MessageBox.Show("Informe a data de nascimento do jogador", "Validação");
            }

            if (clubComboBox.SelectedItem == null || clubComboBox.SelectedItem.ToString() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Selecione o time do jogador", "Validação");
            }

            return validate;
        }

        #endregion

    }
}
