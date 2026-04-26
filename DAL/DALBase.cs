using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SQLite;
using e_Keyring.DAL.Modelo;

namespace e_Keyring.DAL
{
    public class DALBase
    {
        private static SQLiteConnection sqliteConnection;
        public DALBase()
        { }

        public static SQLiteConnection DbConnection()
        {
            sqliteConnection = new SQLiteConnection("Data Source=" + Directory.GetCurrentDirectory() + @"\e-Keyring.db" + "; Version=3;");
            sqliteConnection.Open();
            return sqliteConnection;
        }

        public static void CriarBanco()
        {
            try
            {
                SQLiteConnection.CreateFile(Directory.GetCurrentDirectory() + @"\e-Keyring.db");
            }
            catch
            {
                throw;
            }
        }

        public static void CriarTabela()
        {
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Keys(id int, name Varchar(255), password VarChar(255))";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS KeyMaster(key VarChar(255))";
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
