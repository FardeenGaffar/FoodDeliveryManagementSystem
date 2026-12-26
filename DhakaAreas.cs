using System;
using System.Windows.Forms;

namespace KhabarBari
{
    internal static class DhakaAreas
    {
        // Suggestions only. The user can type a neighbourhood that is not listed.
        internal static readonly string[] Names = {
            "Adabor", "Aftabnagar", "Agargaon", "Airport", "Arambagh",
            "Azampur", "Azimpur", "Badda", "Banani", "Banani DOHS",
            "Banasree", "Banglamotor", "Bangshal", "Baridhara", "Baridhara DOHS",
            "Basabo", "Bashundhara R/A", "Bijoy Sarani", "Cantonment", "Chankharpul",
            "Chawkbazar", "Dakshinkhan", "Dania", "Demra", "Dhanmondi",
            "Dholairpar", "Diabari", "Elephant Road", "Eskaton", "Farmgate",
            "Gabtoli", "Gandaria", "Gopibag", "Green Road", "Gulistan",
            "Gulshan", "Gulshan 1", "Gulshan 2", "Hazaribagh", "Ibrahimpur",
            "Jatrabari", "Jhigatola", "Jurain", "Kafrul", "Kakrail",
            "Kalabagan", "Kallyanpur", "Kamalapur", "Kamrangirchar", "Karwan Bazar",
            "Kathalbagan", "Khilgaon", "Khilkhet", "Kotwali", "Kuril",
            "Lalbagh", "Lalmatia", "Malibagh", "Manda", "Manik Mia Avenue",
            "Matuail", "Merul Badda", "Mirpur", "Mirpur 1", "Mirpur 10",
            "Mirpur 11", "Mirpur 12", "Mirpur 13", "Mirpur 14", "Mirpur 2",
            "Mirpur 6", "Mirpur 7", "Mirpur DOHS", "Moghbazar", "Mohakhali",
            "Mohakhali DOHS", "Mohammadpur", "Motijheel", "Mugda", "Nakhalpara",
            "Nawabpur", "New Market", "Niketan", "Nikunja", "Nilkhet",
            "Old Dhaka", "Pallabi", "Paltan", "Panthapath", "Paribagh",
            "Postogola", "Purana Paltan", "Ramna", "Rampura", "Rayer Bazar",
            "Rupnagar", "Sabujbagh", "Sadarghat", "Satarkul", "Science Lab",
            "Segunbagicha", "Shahbagh", "Shahjadpur", "Shahjahanpur", "Shantibagh",
            "Shantinagar", "Shekhertek", "Sher-e-Bangla Nagar", "Shewrapara", "Shyamoli",
            "Shyampur", "Siddheswari", "Sutrapur", "Taltola", "Tejgaon",
            "Tejkunipara", "Tikatuli", "Turag", "Uttar Khan", "Uttara",
            "Wari",
        };

        internal static void Prepare(ComboBox box)
        {
            box.Items.AddRange(Names);
            box.AutoCompleteSource = AutoCompleteSource.ListItems;
            box.AutoCompleteMode = AutoCompleteMode.Suggest;
            box.MaxDropDownItems = 10;
        }
    }
}
