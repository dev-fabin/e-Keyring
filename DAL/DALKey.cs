using e_Keyring.DAL.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace e_Keyring.DAL
{
    public class DALKey : DALBase
    {
        public DALKey() { }

        public static DataTable ConsultarChaves()
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM Keys";
                    da = new SQLiteDataAdapter(cmd.CommandText, DbConnection());
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable ConsultarChave(int id)
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM Keys Where Id=" + id;
                    da = new SQLiteDataAdapter(cmd.CommandText, DbConnection());
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static int PegarUltimoCodigo()
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    int UltimoCodigo = 0;
                    cmd.CommandText = "SELECT Max(Id) [Id] FROM Keys";
                    da = new SQLiteDataAdapter(cmd.CommandText, DbConnection());
                    da.Fill(dt);
                    var sId = dt.Rows[0].ItemArray[0];
                    int sUltimoCodigo = 0;

                    if (sId.ToString() != "")
                        sUltimoCodigo = sId.GetHashCode();

                    return ++sUltimoCodigo;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static void Inserir(Key key)
        {
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Keys(Id, Name, Password ) values (@Id, @Name, @Pass)";
                    cmd.Parameters.AddWithValue("@Id", PegarUltimoCodigo());
                    cmd.Parameters.AddWithValue("@Name", key.Name);
                    cmd.Parameters.AddWithValue("@Pass", key.Password);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
        public static void Alterar(Key key)
        {
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    cmd.CommandText = "UPDATE keys SET Name = @Name, Password = @Pass WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", key.Id);
                    cmd.Parameters.AddWithValue("@Name", key.Name);
                    cmd.Parameters.AddWithValue("@Pass", key.Password);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void Excluir(Key key)
        {
            try
            {
                using (var cmd = DbConnection().CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM keys WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", key.Id);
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
