using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_Keyring.DAL.Modelo
{
    public class Key
    {
        public int Id { get; set; }

        public string ?Name { get; set; }

        public string ?Password { get; set; }
    }
}
