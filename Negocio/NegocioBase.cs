using e_Keyring.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_Keyring.Negocio
{
    public class NegocioBase
    {
        public NegocioBase() { }

        public void CarregarBancoDados()
        {
            if (!File.Exists(Directory.GetCurrentDirectory() + @"\e-Keyring.db"))
            {
                DALBase.CriarBanco();
                DALBase.CriarTabela();

            }
            
        }
    }
}
