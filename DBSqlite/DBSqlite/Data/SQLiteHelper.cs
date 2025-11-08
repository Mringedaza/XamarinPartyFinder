using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using DBSqlite.Models;

namespace DBSqlite.Data
{
    public class SQLiteHelper
    {
        readonly SQLiteAsyncConnection db;

        public SQLiteHelper(string dbPath)
        {
            db = new SQLiteAsyncConnection(dbPath);
            db.CreateTableAsync<Usuario>().Wait();
        }

        public Task<int> SaveUsuarioAsync(Usuario usuario)
        {
            if (usuario.UsuarioId != 0)
                return db.UpdateAsync(usuario);
            else
                return db.InsertAsync(usuario);
        }

        public Task<List<Usuario>> GetsUsuarioAsync()
        {
            return db.Table<Usuario>().ToListAsync();
        }

        public Task<Usuario> GetUsuarioByIdAsync(int id)
        {
            return db.Table<Usuario>().Where(u => u.UsuarioId == id).FirstOrDefaultAsync();
        }

        public Task<int> DeleteUsuarioAsync(Usuario usuario)
        {
            return db.DeleteAsync(usuario);
        }
    }
}
