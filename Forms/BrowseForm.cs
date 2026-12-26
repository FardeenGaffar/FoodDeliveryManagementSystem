using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    public partial class BrowseForm : Form
    {
        public BrowseForm()
        {
            InitializeComponent();
        }

        private int page;
        private List<Row> restaurants = new List<Row>();
        private List<Row> displayed = new List<Row>();
        private Dictionary<int,string> searchIndex = new Dictionary<int,string>();
        private Image[] food;

        private void ReadShops()
        {
            if (food == null)
                food = new Image[] {picShop1.Image,picShop2.Image,picShop3.Image,picShop4.Image,picShop5.Image,picShop6.Image};
            restaurants = App.Store.Shops();
            searchIndex.Clear();
            foreach (var r in restaurants)
            {
                int id = r.Num("RestaurantID");
                searchIndex[id] = r["Area"] + " Dhaka " + r["Name"] + " " + r["Cuisine"] + " " +
                    string.Join(" ", App.Store.Menu(id).Select(d => d["DishName"]));
            }
            page = 0;
            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("All Dhaka");
            foreach (var area in restaurants.Select(r => r["Area"]).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(a=>a))
                cmbFilter.Items.Add(area);
            cmbFilter.SelectedIndex = 0;
            cmbCuisine.Items.Clear();
            cmbCuisine.Items.Add("All cuisines");
            foreach (var cuisine in restaurants.Select(r => r["Cuisine"]).Distinct())
                cmbCuisine.Items.Add(cuisine);
            cmbCuisine.SelectedIndex = 0;
        }

        private void RenderData()
        {
            var result = restaurants.Where(r => (cmbFilter.SelectedIndex <= 0 || string.Equals(r["Area"], cmbFilter.Text, StringComparison.OrdinalIgnoreCase)) && (cmbCuisine.SelectedIndex <= 0 || r["Cuisine"] == cmbCuisine.Text) &&
                searchIndex[r.Num("RestaurantID")].IndexOf(txtSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            int pages = Math.Max(1, (result.Count + 5) / 6);
            page = Math.Min(page, pages - 1);
            displayed = result.Skip(page * 6).Take(6).ToList();
            btnPrevious.Enabled = page > 0;
            btnNext.Enabled = page + 1 < pages;
            lblPage.Text = result.Count == 0 ? "No matches. Try another search." :
                "Page " + (page+1) + " of " + pages + "     /     Cart: " + App.Store.Cart.Values.Sum() + " items";
            ShowShop(0,pnlShop1,picShop1,lblShop1,lblInfo1);
            ShowShop(1,pnlShop2,picShop2,lblShop2,lblInfo2);
            ShowShop(2,pnlShop3,picShop3,lblShop3,lblInfo3);
            ShowShop(3,pnlShop4,picShop4,lblShop4,lblInfo4);
            ShowShop(4,pnlShop5,picShop5,lblShop5,lblInfo5);
            ShowShop(5,pnlShop6,picShop6,lblShop6,lblInfo6);
        }

        private void ShowShop(int index,Panel card,PictureBox photo,Label name,Label info)
        {
            card.Visible = index < displayed.Count;
            if (index >= displayed.Count) return;
            var r = displayed[index];
            int id = r.Num("RestaurantID");
            name.Text = r["Name"];
            info.Text = r["Area"] + "  •  " + r["Cuisine"] + "  •  " + r["Minutes"] + "–" + (r.Num("Minutes")+10) + " min";
            string cuisine = r["Cuisine"].ToLowerInvariant();
            int picture = cuisine.Contains("burger") ? 0 : cuisine.Contains("pizza") ? 2 :
                cuisine.Contains("asian") || cuisine.Contains("noodle") ? 3 :
                cuisine.Contains("salad") ? 4 : cuisine.Contains("dessert") ? 5 : 1;
            photo.Image = food[id <= 6 ? id-1 : picture];
            if (id > 6) photo.BackColor = Theme.Secondary;
        }

        private void btnNavBrowse_Click(object sender, EventArgs e)
        {
            ReadShops();
        }

        private void btnNavMyOrders_Click(object sender, EventArgs e)
        {
            App.Open(new MyOrdersForm());
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            App.Open(new CartForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            App.SignOut();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReadShops();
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            page = 0;
            RenderData();
        }

        private void cmbCuisine_SelectedIndexChanged(object sender, EventArgs e)
        {
            page = 0;
            RenderData();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (page > 0) page--;
            RenderData();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            page++;
            RenderData();
        }

        private void btnMenu1_Click(object sender, EventArgs e)
        {
            App.ShopId = displayed[0].Num("RestaurantID");
            App.Open(new MenuForm());
        }

        private void btnMenu2_Click(object sender, EventArgs e)
        {
            App.ShopId = displayed[1].Num("RestaurantID");
            App.Open(new MenuForm());
        }

        private void btnMenu3_Click(object sender, EventArgs e)
        {
            App.ShopId = displayed[2].Num("RestaurantID");
            App.Open(new MenuForm());
        }

        private void btnMenu4_Click(object sender, EventArgs e)
        {
            App.ShopId = displayed[3].Num("RestaurantID");
            App.Open(new MenuForm());
        }

        private void btnMenu5_Click(object sender, EventArgs e)
        {
            App.ShopId = displayed[4].Num("RestaurantID");
            App.Open(new MenuForm());
        }

        private void btnMenu6_Click(object sender, EventArgs e)
        {
            App.ShopId = displayed[5].Num("RestaurantID");
            App.Open(new MenuForm());
        }

        private void BrowseForm_Load(object sender, EventArgs e)
        {
            Theme.Apply(this);
            lblIdentity.Text = App.Store.User["Email"];
            lblIdentity.Text = App.Store.User["CustomerName"] + "    /    " + App.Store.User["Address"];
            refreshTimer.Start();
            ReadShops();
        }
    }
}
