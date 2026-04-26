using e_Keyring.DAL;
using e_Keyring.DAL.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace e_Keyring.Negocio
{
    public class NegocioKey
    {
        public NegocioKey() { }


        public void Inserir(Key key)
        {
            try
            {
                DALKey.Inserir(key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        internal List<Key> AlimentarGrid()
        {
            try
            {
                var sDataTable = DALKey.ConsultarChaves();
                var sListaKey = new List<Key>();

                foreach (DataRow row in sDataTable.Rows)
                {
                    var sKey = new Key();
                    sKey.Id = Convert.ToInt32(row["Id"]);
                    sKey.Name = Convert.ToString(row["Name"]);
                    sKey.Password = Convert.ToString(row["Password"]);
                    sListaKey.Add(sKey);
                }

                return sListaKey;

            }
            catch (Exception)
            {

                throw;
            }
        }

        internal void Alterar(Key key)
        {
            try
            {
                DALKey.Alterar(key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        internal void Excluir(Key key)
        {
            try
            {
                DALKey.Excluir(key);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
