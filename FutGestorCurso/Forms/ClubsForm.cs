using FutGestorCurso.Models;
using FutGestorCurso.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FutGestorCurso.Forms
{
    public partial class ClubsForm : Form
    {

        public readonly ClubService ClubService;

        public ClubsForm(ClubService clubService)
        {
            ClubService = clubService;
            InitializeComponent();
            AttachEventHandlers();
            LoadData();
        }

        private void AttachEventHandlers()
        {
            createButton.Click += CreateButton_Click;
            cancelButton.Click += CancelButton_Click;
            updateButton.Click += UpdateButton_Click;
            deleteButton.Click += DeleteButton_Click;
            clubsDataGridView.CellDoubleClick += ClubsDataGridView_CellDoubleClick;
        }

        private void LoadData()
        {
            int currentYear = DateTime.Now.Year;

            for (int year = currentYear; year >= 1900; year--)
            {
                foundationComboBox.Items.Add(year);
            }

            UpdateClubsTable();
        }

        private void UpdateClubsTable()
        {
            clubsDataGridView.DataSource = null;
            clubsDataGridView.DataSource = ClubService.GetAll();
        }

        private void ClubsDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var club = (Club)clubsDataGridView.Rows[e.RowIndex].DataBoundItem;

            UpdateClub(club);
        }

        private void UpdateClub(Club club)
        {
            createButton.Visible = false;
            updateButton.Visible = true;
            cancelButton.Visible = true;
            deleteButton.Visible = true;

            idTextBox.Text = club.Id.ToString();
            nameTextBox.Text = club.Name;
            cityTextBox.Text = club.City;
            stadiumTextBox.Text = club.Stadium;
            foundationComboBox.SelectedItem = club.Foundation;
        }

        private void ResetToCreate()
        {
            createButton.Visible = true;
            updateButton.Visible = false;
            cancelButton.Visible = false;
            deleteButton.Visible = false;

            idTextBox.Text = string.Empty;
            nameTextBox.Text = string.Empty;
            cityTextBox.Text = string.Empty;
            stadiumTextBox.Text = string.Empty;
            foundationComboBox.SelectedItem = DateTime.Today.Year;
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            ResetToCreate();
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Você quer realmente remover esse time?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                int clubId = Convert.ToInt32(idTextBox.Text);
                ClubService.DeleteById(clubId);
                MessageBox.Show($"O clube '{nameTextBox.Text}' foi removido com sucesso!", "Times");
                
                UpdateClubsTable();
                ResetToCreate();
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            if (validate())
            {
                Club club = new Club(
                    Convert.ToInt32(idTextBox.Text),
                    nameTextBox.Text,
                    cityTextBox.Text,
                    stadiumTextBox.Text,
                    Convert.ToInt32(foundationComboBox.SelectedItem));

                ClubService.Update(club);
                UpdateClubsTable();
                MessageBox.Show($"O clube '{nameTextBox.Text}' foi atualizado com sucesso!", "Times");
            }
        }

        private void CreateButton_Click(object? sender, EventArgs e)
        {
            if (validate())
            {
                Club club = new Club(
                    nameTextBox.Text, 
                    cityTextBox.Text, 
                    stadiumTextBox.Text, 
                    Convert.ToInt32(foundationComboBox.SelectedItem));

                ClubService.Create(club);
                UpdateClubsTable();
                MessageBox.Show($"O clube '{nameTextBox.Text}' foi criado com sucesso!", "Times");
            }
        }

        private bool validate()
        {
            bool validate = true;

            if (nameTextBox.Text.Trim() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Preencha o nome do time.", "Validação");
            }

            if (cityTextBox.Text.Trim() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Preencha o nome da cidade.", "Validação");
            }

            if (stadiumTextBox.Text.Trim() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Preencha o nome do estádio.", "Validação");
            }

            if (foundationComboBox.SelectedItem == null || foundationComboBox.SelectedItem.ToString() == string.Empty)
            {
                validate = false;
                MessageBox.Show("Selecione o ano de fundação do time", "Validação");
            }

            return validate;
        }
    }
}
