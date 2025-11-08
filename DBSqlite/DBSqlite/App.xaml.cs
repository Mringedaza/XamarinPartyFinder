using System;
using System.IO;
using Xamarin.Forms;
using DBSqlite.Data;

namespace DBSqlite
{
    public partial class App : Application
    {
        static SQLiteHelper db;

        public App()
        {
            InitializeComponent();
            MainPage = new MainPage();
        }

        public static SQLiteHelper SQLiteDB
        {
            get
            {
                if (db == null)
                {
                    db = new SQLiteHelper(Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "Usuarios.db3"
                    ));
                }
                return db;
            }
        }
    }
}
