using DulceriaChimmy.Models;
//using Microsoft.UI.Windowing;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DulceriaChimmy.Data
{
    public class UsuariosDatabase
    {
        SQLiteAsyncConnection Database;
        public UsuariosDatabase()
        {

        }
        async Task Init()
        {
            if (Database is not null)
                return;
            Database = new SQLiteAsyncConnection(Constant.DatabasePath, Constant.Flags);
            var result = await Database.CreateTableAsync<Usuarios>();
        }
        public async Task<List<Usuarios>> ListarUsuarios()
        {
            await Init();
            return await Database.Table<Usuarios>().ToListAsync();
        }
        public async Task<Usuarios> GetUsuarioAsync(string contra, string usuario)
        {
            await Init();
            return await Database.Table<Usuarios>().Where(t => t.Contrasenna == contra && t.Correo == usuario).FirstOrDefaultAsync();
        }

        public async Task<int> SaveUsuarioAsync(Usuarios user)
        {
            await Init();
            if (user.Id != 0)
            {
                return await Database.UpdateAsync(user);
            }
            else
            {
                return await Database.InsertAsync(user);
            }
        }

    }
}
