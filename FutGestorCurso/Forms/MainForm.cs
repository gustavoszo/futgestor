using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        }

        private void ClubsMenuItemButton_Click(object? sender, EventArgs e)
        {
            this.Visible = false;
            new ClubsForm(new Services.ClubService(new Repositories.ClubRepository())).ShowDialog();
            this.Visible = true;            
        }
    }
}
