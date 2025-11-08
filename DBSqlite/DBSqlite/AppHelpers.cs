using System;
using System.IO;
using DBSqlite.Data; // 👈 importante para acceder a SQLiteHelper

namespace DBSqlite
{
    internal static class AppHelpers
    {
        // 🔹 Declaramos la variable estática que faltaba
        private static SQLiteHelper db;

        // 🔹 Propiedad pública para acceder a la base de datos
        public static SQLiteHelper SQLiteDB
        {
            get
            {
                if (db == null)
                {
                    db = new SQLiteHelper(
                        Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            "Usuarios.db3"
                        )
                    );
                }

                return db;
            }
        }
    }
}
