using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaMercado
{
    class Conexao
    {
        public static string BancoDeDados = "SERVER=localhost; DATABASE=mercado; UID=root; PWD=; PORT=;";

        public static MySqlConnection ConectorMysql = null;

        public static string Sql = "INSERT INTO clientes (nome, cpf, endereco, telefone) VALUES (@nome, @cpf, @endereco, @telefone)";
        public static string UpdateSql = "UPDATE clientes SET nome=@nome, endereco=@endereco, cpf=@cpf, telefone=@telefone WHERE id=@id";
        public static string SelectSql = "SELECT * FROM clientes ORDER BY ID ASC";
        public static string DeleteSQl = "DELETE FROM clientes WHERE id=@id";
        public static void AbrirConexao()
        {
            try
            {
                ConectorMysql = new MySqlConnection(BancoDeDados);
                ConectorMysql.Open();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao se conectar com a Base de Dados.\nDetalhes => " + ex.Message);
                return;
            }
        }


        public static void FecharConexao()
        {
            try
            {
                ConectorMysql = new MySqlConnection(BancoDeDados);
                ConectorMysql.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao se conectar com a Base de Dados.\nDetalhes => "+ ex.Message);
                throw;
            }
        }

    }
}
