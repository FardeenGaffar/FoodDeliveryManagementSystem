using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace KhabarBari
{
    // Edit Theme.ini next to the executable. Missing or invalid colors use defaults.
    internal static class Theme
    {
        static readonly Dictionary<string,string> settings=Read();
        static Dictionary<string,string> Read()
        {
            var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Theme.ini");
            if(File.Exists(file))
                foreach(string raw in File.ReadAllLines(file))
                {
                    string line=raw.Trim();
                    int i=line.IndexOf('=');
                    if(i<=0 || line.StartsWith(";"))continue;
                    string value=line.Substring(i+1).Trim();
                    if(value.Length>0)result[line.Substring(0,i).Trim()]=value;
                }
            return result;
        }
        public static string Name {get {return settings.ContainsKey("Name")?settings["Name"]:"KhabarBari";}}
        static Color Get(string key,string fallback)
        {
            string s;
            if(!settings.TryGetValue(key,out s) || !System.Text.RegularExpressions.Regex.IsMatch(s,"^#[0-9a-fA-F]{6}$"))s=fallback;
            return ColorTranslator.FromHtml(s);
        }
        public static readonly Color Sidebar=Get("Sidebar","#B7323D"),Primary=Get("Primary","#AE2935"),
            Text=Get("Text","#282626"),Muted=Get("Muted","#675C58"),Background=Get("Background","#FBF5EE"),
            Secondary=Get("Secondary","#F9EBDD"),Highlight=Get("Highlight","#E7A180"),Success=Get("Success","#36644D");
    
        // Only replace the original palette. Custom colors picked in Properties survive.
        static Color Map(Color color)
        {
            switch (color.ToArgb() & 0xffffff)
            {
                case 0xB7323D: return Sidebar;
                case 0xAE2935: return Primary;
                case 0x282626: return Text;
                case 0x675C58: return Muted;
                case 0xFBF5EE: return Background;
                case 0xF9EBDD: return Secondary;
                case 0x36644D: return Success;
                case 0xE7A180: return Highlight;
                default: return color;
            }
        }

        public static void Apply(Control control)
        {
            if (control.BackColor.A == 255) control.BackColor = Map(control.BackColor);
            control.ForeColor = Map(control.ForeColor);
            if (control.Name == "lblBrand" && control.Text == "KhabarBari")
                control.Text = Name;
            if ((control is Form || control is Label) && control.Text.Contains("Khabar Bari"))
                control.Text = control.Text.Replace("Khabar Bari", Name);
            var button = control as Button;
            if (button != null)
            {
                bool dark = button.ForeColor.ToArgb() == Color.White.ToArgb();
                button.FlatAppearance.MouseOverBackColor = dark ? Color.FromArgb(134, 35, 44) : Highlight;
                button.FlatAppearance.MouseDownBackColor = dark ? Text : Color.FromArgb(238, 186, 158);
            }
            var grid = control as System.Windows.Forms.DataGridView;
            if (grid != null)
            {
                grid.EnableHeadersVisualStyles = false;
                grid.DefaultCellStyle.Font = grid.Font;
                grid.ColumnHeadersDefaultCellStyle.Font = grid.Font;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Text;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Text;
                grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 235, 221);
                grid.DefaultCellStyle.SelectionForeColor = Text;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Background;
                grid.GridColor = Color.FromArgb(231, 224, 219);
                grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            }
            if (control is Form) ((Form)control).Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            foreach (Control child in control.Controls) Apply(child);
        }
    }
}
