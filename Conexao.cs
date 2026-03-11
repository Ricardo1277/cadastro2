using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace cadasatroProfessor
{
    public class Conexao
    {
        // 4 informações para a conexão
        // server, database, user, pasword
        string server = "localhost";
        string database = "cadastroprofessor";
        string user = "root";
        string password = "";
        public MySqlConnection conexao;

        public void abrirconexao() { 
            // string de conexão
            string caminhoconexao = $"server={server};database={database};user={user};password={password};";
            conexao = new MySqlConnection(caminhoconexao);

            try
            {
                conexao.Open();
            }
            catch (Exception ex){
                MessageBox.Show("Erro ao abrir a conexão:" + ex.Message);
            }
        }

        public void fecharconexao()
        {
            // string de conexão
            string caminhoconexao = $"server={server};database={database};user={user};password={password};";
            conexao = new MySqlConnection(caminhoconexao);

            try
            { 
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao fechar a conexão:" + ex.Message);
            }
        }

    }

}

