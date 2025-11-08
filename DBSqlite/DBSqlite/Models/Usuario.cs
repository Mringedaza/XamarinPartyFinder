using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace DBSqlite.Models
{
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int UsuarioId { get; set; }
        [MaxLength(50)]
        public string Nombre { get; set; }
        [MaxLength(50)]
        public string Apellido { get; set; }
        [MaxLength(50)]
        public string Email { get; set; }
       
        public string Password { get; set; }

    }
}
