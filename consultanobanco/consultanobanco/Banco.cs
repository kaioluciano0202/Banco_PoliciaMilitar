using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace consultanobanco
{
    public class Banco

    {
        string bd = "Server=localhost;USER=root;DATABASE=bd_clientes";
        public MySqlConnection conexao;

        public void Conectar()
        {
            try
            {
                conexao = new MySqlConnection(bd);
                conexao.Open();
            }
            catch
            {
                MessageBox.Show("Erro ao tenta fazer a conexão");
            }

        }
        public void Desconectar()
        {
            try
            {
                conexao = new MySqlConnection(bd);
                conexao.Close();
            }

            catch
            {
                MessageBox.Show("Erro ao tentar Desconectar");
            }
        }

    }
}
