using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Mini_PI
{
     class Conexao
    {
        public static MySqlConnection conectar()
        {
            string str = "server=localhost;database=granmaq;user=root;password=;";
            return new MySqlConnection(str);
        }
    }
}
