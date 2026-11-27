using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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

        public void AttachEventHandlers()
        {
            createButton.Click += CreateButton_Click;
        }

        private void LoadData()
        {
            var clubs = ClubService.GetAll();

            clubComboBox.DisplayMember = "Name";
            clubComboBox.ValueMember = "Id";

            clubComboBox.DataSource = clubs;

            positionComboBox.DataSource = Enum.GetValues(typeof(POSITION));

            UpdatePlayersTable();
        }

        private void UpdatePlayersTable()
        {
            playersDataGridView.DataSource = null;
            playersDataGridView.DataSource = PlayerService.GetAll();
        }

        private void CreateButton_Click(object? sender, EventArgs e)
        {
            
            if (validate())
            {
                Player player = new Player(
                    nameTextBox.Text,
                    (POSITION) positionComboBox.SelectedItem,
                    Convert.ToInt32(numberTextBox.Text),
                    birthDateTimePicker.Value,
                    (Club) clubComboBox.SelectedItem
                );

                PlayerService.Create(player);
                MessageBox.Show($"O jogador '{nameTextBox.Text}' foi criado com sucesso!", "Jogadores");
                UpdatePlayersTable();
            }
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

            if(!int.TryParse(numberTextBox.Text.Trim(), out int number))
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
    }
}
