using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private List<Row> shops;
        private string DemoEmail()
        {
            if (cmbRole.Text == "Rider") return "rider1@khabarbari.test";
            return cmbRole.Text.ToLowerInvariant() + "@khabarbari.test";
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void ChooseRole()
        {
            chkShow.Checked = false;
            bool kitchen = cmbRole.Text == "Restaurant";
            cmbRestaurant.Visible = lblRestaurant.Visible = kitchen;
            txtEmail.Clear();
            txtPassword.Clear();
            if (kitchen)
            {
                if (shops.Count > 0) cmbRestaurant.SelectedIndex = 0;
                LoadRestaurant();
                return;
            }
            btnDemo.Visible = App.Store.DemoActive(DemoEmail(), cmbRole.Text);
            lblHint.Text = btnDemo.Visible ? "Enter your login or load a demo account." : "Enter your current email and password.";
        }

        private void LoadRestaurant()
        {
            int i = cmbRestaurant.SelectedIndex;
            chkShow.Checked = false;
            txtEmail.Text = i < 0 ? "" : shops[i]["DemoEmail"];
            btnDemo.Visible = txtEmail.Text != "";
            txtPassword.Text = btnDemo.Visible ? "Bari1234" : "";
            lblHint.Text = i < 0 ? "No active restaurants." :
                (btnDemo.Visible ? "Demo login loaded for " + cmbRestaurant.Text : "Use the credentials supplied by your admin.");
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChooseRole();
        }

        private void cmbRestaurant_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRestaurant();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string role = cmbRole.Text;
            int shop = role == "Restaurant" && cmbRestaurant.SelectedIndex >= 0
                ? shops[cmbRestaurant.SelectedIndex].Num("RestaurantID") : 0;
            App.Store.Login(role, txtEmail.Text, txtPassword.Text, shop);
            App.ShopId = App.Store.User.Num("RestaurantID");
            App.Address = App.Store.User["Address"];
            switch (role)
            {
                case "Customer": App.Open(new BrowseForm()); break;
                case "Restaurant": App.Open(new KitchenForm()); break;
                case "Rider": App.Open(new AvailableForm()); break;
                case "Admin": App.Open(new OverviewForm()); break;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            App.Open(new RegisterForm());
        }

        private void btnDemo_Click(object sender, EventArgs e)
        {
            chkShow.Checked = false;
            if (cmbRole.Text == "Restaurant") LoadRestaurant();
            else
            {
                txtEmail.Text = DemoEmail();
                txtPassword.Text = "Bari1234";
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            shops = App.Store.RestaurantChoices();
            foreach (Row shop in shops) cmbRestaurant.Items.Add(shop["Name"]);
            cmbRole.SelectedIndex = App.Switching ? 1 : 0;
            App.Switching = false;
        }
    }
}
