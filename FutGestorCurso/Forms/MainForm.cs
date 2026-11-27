using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FutGestorCurso.Repositories;
using FutGestorCurso.Services;

namespace FutGestorCurso.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            AttachEventHandlers();
        }

        private void AttachEventHandlers()
        {
            clubsMenuItemButton.Click += ClubsMenuItemButton_Click;
            playersMenuItemButton.Click += PlayersMenuItemButton_Click;
        }

        private void PlayersMenuItemButton_Click(object? sender, EventArgs e)
        {
            this.Visible = false;

            var clubService = new ClubService(new ClubRepository());

            new PlayersForm(
                clubService,
                new PlayerService(new PlayerRepository(), clubService)
                ).ShowDialog();
            this.Visible = true;
        }

        private void ClubsMenuItemButton_Click(object? sender, EventArgs e)
        {
            this.Visible = false;
            new ClubsForm(new Services.ClubService(new Repositories.ClubRepository())).ShowDialog();
            this.Visible = true;            
        }
    }
}
