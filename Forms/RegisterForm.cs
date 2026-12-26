using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            App.Store.Create("Customer",txtName.Text,txtEmail.Text,txtPassword.Text);
            App.Store.Login("Customer",txtEmail.Text,txtPassword.Text);
            App.Address = "";
            App.Open(new BrowseForm());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            App.Open(new LoginForm());
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
        }
    }
}
