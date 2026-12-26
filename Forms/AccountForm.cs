using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
        }

        private List<Row> accounts;

        private void ClearPasswords()
        {
            txtPassword.Clear();
            txtConfirm.Clear();
            txtAdmin.Clear();
        }

        private void RenderData()
        {
            accounts=App.Store.Accounts();
            cmbAccount.Items.Clear();
            foreach(var account in accounts)
                cmbAccount.Items.Add(account["UserRole"] + " / " + account["DisplayName"] + " / " + account["Email"]);
            cmbAccount.SelectedIndex=accounts.FindIndex(a=>a.Num("AccountID")==App.Store.User.Num("AccountID"));
        }
        public static Row ReadTemplate(string[] lines)
        {
            var values=new Row();
            foreach(string line in lines)
            {
                if(string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))continue;
                int at=line.IndexOf('=');
                if(at<=0)throw new InvalidDataException("Use the supplied TXT template.");
                string key=line.Substring(0,at).Trim();
                if(values.ContainsKey(key) || !new[]{"CurrentEmail","NewEmail","NewPassword"}.Contains(key))
                    throw new InvalidDataException("Unexpected or repeated TXT field.");
                string value=line.Substring(at+1);
                values[key]=key=="NewPassword"?value:value.Trim();
            }
            if(values.Count!=3 || values["CurrentEmail"]=="" || values["NewPassword"].Length>128 || values["NewEmail"].Length>150)
                throw new InvalidDataException("Check CurrentEmail, NewEmail and NewPassword in the template.");
            return values;
        }

        private void btnNavOverview_Click(object sender, EventArgs e)
        {
            App.Open(new OverviewForm());
        }

        private void btnNavRestaurants_Click(object sender, EventArgs e)
        {
            App.Open(new RestaurantsForm());
        }

        private void btnNavRiders_Click(object sender, EventArgs e)
        {
            App.Open(new RidersForm());
        }

        private void btnNavAccount_Click(object sender, EventArgs e)
        {
            RenderData();
        }

        private void btnNavArchive_Click(object sender, EventArgs e)
        {
            App.Open(new ArchiveForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            App.SignOut();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RenderData();
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || !Enabled) return;
            if (!App.Store.SessionValid())
            {
                refreshTimer.Stop();
                App.SignOut();
                return;
            }
        }

        private void cmbAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAccount.SelectedIndex < 0) return;
            txtEmail.Text = accounts[cmbAccount.SelectedIndex]["Email"];
            ClearPasswords();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
                throw new InvalidOperationException("New passwords do not match.");
            var account=accounts[cmbAccount.SelectedIndex];
            if (!App.Confirm("Update " + account["DisplayName"] + " (" + account["UserRole"] + ") to " + txtEmail.Text + "? This will sign out that account.")) return;
            App.Store.UpdateLogin(account,txtEmail.Text,txtPassword.Text,txtAdmin.Text);
            MessageBox.Show("Login updated. Use the new details to sign in.");
            if (App.Store.Role=="") App.SignOut();
            else RenderData();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (openTemplate.ShowDialog(this) != DialogResult.OK) return;
            if (new FileInfo(openTemplate.FileName).Length > 16384)
                throw new InvalidDataException("Select a small TXT template.");
            var update=ReadTemplate(File.ReadAllLines(openTemplate.FileName));
            int index=accounts.FindIndex(u=>string.Equals(u["Email"], update["CurrentEmail"],StringComparison.OrdinalIgnoreCase));
            if (index<0) throw new InvalidDataException("No matching active account.");
            cmbAccount.SelectedIndex=index;
            ClearPasswords();
            txtEmail.Text = update["NewEmail"]=="" ? accounts[index]["Email"] : update["NewEmail"];
            txtPassword.Text = txtConfirm.Text = update["NewPassword"];
            MessageBox.Show("Check the account, enter the admin password and save.");
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            refreshTimer.Start();
            RenderData();
        }
    }
}
