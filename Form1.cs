using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace cadasatroProfessor
{ 
    public partial class Principal : Form
    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        public Principal() 
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtDataNascimento.Text == "" || txtTelefone.Text == "")
            {
                MessageBox.Show("Preencha todos os campos para cadastrar o professor");
            }
            else
            {
                try
                {
                    conexao.abrirconexao();
                    sql = "INSERT INTO professor (nome, datanascimento, telefone) VALUES (@nome, @datanascimento, @telefone)";
                    comando = new MySqlCommand(sql, conexao.conexao);
                    comando.Parameters.AddWithValue("@nome", txtNome.Text);
                    comando.Parameters.AddWithValue("@datanascimento", txtDataNascimento.Text);
                    comando.Parameters.AddWithValue("@telefone", txtTelefone.Text);
                    comando.ExecuteNonQuery();
                    MessageBox.Show("Professor cadastrado com sucesso");
                    limparCampos();
                    txtNome.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Professor não cadastrado. Erro: " + ex.Message);
                }
                finally
                {
                    conexao.fecharconexao();
                }
            }
        }       
        public void limparCampos()
    {
        txtNome.Clear();
        txtDataNascimento.Clear();
        txtTelefone.Clear();
        

    }
        
        
    }
}
    

