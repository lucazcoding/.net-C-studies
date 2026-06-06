using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Protobuf;
using MySql.Data.MySqlClient;

namespace SistemaMercado
{
    
    public partial class FormPrincipal: Form
    {
        MySqlCommand cmd;
        string Sql;
        //Variavel ID
        string id;

        string CaminhoFotoEscolhida;

        public FormPrincipal()
        {
            InitializeComponent();
        }


        private void FormatarGrid()
        {
            grid.Columns[0].HeaderText = "ID";
            grid.Columns[1].HeaderText = "Nome";
            grid.Columns[2].HeaderText = "End";
            grid.Columns[3].HeaderText = "CPF";
            grid.Columns[4].HeaderText = "Celular";
            grid.Columns[5].HeaderText = "Tel";

            //grid.Sort(grid.Columns[0], ListSortDirection.Ascending);

            grid.ClearSelection();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            ListarGrid();
           
        }

        private void ListarGrid()
        {
            Conexao.AbrirConexao();
            cmd = new MySqlCommand(Conexao.SelectSql, Conexao.ConectorMysql);
            MySqlDataAdapter AdaptarDados = new MySqlDataAdapter();
            AdaptarDados.SelectCommand = cmd;
            
            DataTable TabelaDados = new DataTable();
            AdaptarDados.Fill(TabelaDados);//Fill é preencher

            grid.DataSource = TabelaDados;
            Conexao.FecharConexao();

            FormatarGrid();

        }


        private void btnNovo_Click(object sender, EventArgs e)
        {
            HabilitarCampos();
            txtNome.Focus();

            HabilitarBotoes();
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnNovo.Enabled = false;

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if(txtNome.Text.Trim() == "")
            {
                MessageBox.Show("Digite o nome");
                txtNome.Text = "";
                txtNome.Focus();
                return;
            }

            if(txtCPF.Text == "   .   .   -" || txtCPF.Text.Length < 14)
            {
                MessageBox.Show("Digite o cpf");
                txtCPF.Focus();
                return; 
            }

            if(txtTel.Text == "        -" || txtTel.Text.Length < 13)
            {
                MessageBox.Show("Digite o telefone");
                txtTel.Focus();
                return;
            }
            
            
           
             
            Conexao.AbrirConexao();

           
           //CRUD - Create, Read, Update, Delete;
            AdicionarDadosSql();

            Conexao.FecharConexao();

            LimparCampos();
            DesabilitarCampos();
            DesabilitarBotoes();
            ListarGrid();
            btnNovo.Enabled = true;

            MessageBox.Show("Registro Salvo com sucesso!","Status",MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Deseja realmente excluir este registro?", "Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            switch (resposta)
            {
                case DialogResult.Yes:
                    Conexao.AbrirConexao();

                    cmd = new MySqlCommand(Conexao.DeleteSQl,Conexao.ConectorMysql);
                    //CRUD - Create, Read, Update, Delete;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                   
                    

                    Conexao.FecharConexao();


                    MessageBox.Show("Registro Excluído com sucesso");
                    break;

                case DialogResult.No:
                    break;
            }

            
            
            
            LimparCampos();
            DesabilitarCampos();
            DesabilitarBotoes();

            ListarGrid();
            btnNovo.Enabled = true;

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DesabilitarBotoes();
            DesabilitarCampos();
            LimparCampos();
            btnNovo.Enabled = true;
        }

        private void DesabilitarBotoes() 
        {
            btnNovo.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = false;
            btnCancelar.Enabled = false;

        }

        private void HabilitarBotoes()
        {
            btnNovo.Enabled = true;
            btnSalvar.Enabled = true;
            btnExcluir.Enabled = true;
            btnCancelar.Enabled = true;
            btnAlterar.Enabled = true;
        }

        private void HabilitarCampos()
        {
            txtNome.Enabled = true;
            txtCPF.Enabled = true;
            txtEnd.Enabled = true;
            txtTel.Enabled = true;
        }

        private void DesabilitarCampos()
        {
            txtNome.Enabled = false;
            txtCPF.Enabled = false;
            txtEnd.Enabled = false;
            txtTel.Enabled = false;
        }

        private void LimparCampos()
        {
            txtNome.Text = "";
            txtCPF.Text = "";
            txtEnd.Text = "";
            txtTel.Text = "";
        }

        private void AdicionarDadosSql()
        {
            cmd = new MySqlCommand(Conexao.Sql, Conexao.ConectorMysql);
            cmd.Parameters.AddWithValue("@nome", txtNome.Text);
            cmd.Parameters.AddWithValue("@cpf", txtCPF.Text);
            cmd.Parameters.AddWithValue("@endereco", txtEnd.Text);
            cmd.Parameters.AddWithValue("@telefone", txtTel.Text);
            cmd.ExecuteNonQuery();

        }

        private void ReiniciarAutoIncrementMysql()
        {
            string comandoReiniciarAutoIncrement = "Set @num := 0;\r\n\r\nUpdate clientes SET id = @num := (@num+1);\r\n\r\nALTER TABLE clientes AUTO_INCREMENT =1;";
            MySqlCommand cmd = new MySqlCommand(comandoReiniciarAutoIncrement, Conexao.ConectorMysql);
            cmd.ExecuteNonQuery();

        }

        private void AtualizarDadosSql()
        {
            cmd = new MySqlCommand(Conexao.UpdateSql, Conexao.ConectorMysql);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nome", txtNome.Text);
            cmd.Parameters.AddWithValue("@cpf", txtCPF.Text);
            cmd.Parameters.AddWithValue("@endereco", txtEnd.Text);
            cmd.Parameters.AddWithValue("@telefone", txtTel.Text);
            cmd.ExecuteNonQuery();

        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim() == "")
            {
                MessageBox.Show("Digite o nome");
                txtNome.Text = "";
                txtNome.Focus();
                return;
            }

            if (txtCPF.Text == "   .   .   -" || txtCPF.Text.Length < 14)
            {
                MessageBox.Show("Digite o cpf");
                txtCPF.Focus();
                return;
            }

            if (txtTel.Text == "        -" || txtTel.Text.Length < 13)
            {
                MessageBox.Show("Digite o telefone");
                txtTel.Focus();
                return;
            }


            Conexao.AbrirConexao();

            //CRUD - Create, Read, Update, Delete;
            //Update

            AtualizarDadosSql();

            Conexao.FecharConexao();

            LimparCampos();
            DesabilitarCampos();
            DesabilitarBotoes();
            
            ListarGrid();

            MessageBox.Show("Registro Alterado com sucesso!", "Status", MessageBoxButtons.OK, MessageBoxIcon.Information);


            btnNovo.Enabled = true;
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            HabilitarBotoes();
            btnNovo.Enabled = false;
            btnSalvar.Enabled = false;
            HabilitarCampos();

            id = grid.CurrentRow.Cells[0].Value.ToString();
            txtNome.Text = grid.CurrentRow.Cells[1].Value.ToString();//CurrentRowCells[1] = Celulas da Atual linha 1. peguevalor. passe para string
            txtEnd.Text = grid.CurrentRow.Cells[2].Value.ToString();//Current = Atual , Row = Linha
            txtCPF.Text = grid.CurrentRow.Cells[3].Value.ToString();
            txtTel.Text = grid.CurrentRow.Cells[5].Value.ToString();




        }

        private void BuscarNome()
        {
            Conexao.AbrirConexao();
            Sql = "SELECT * FROM clientes WHERE nome LIKE @nome ORDER BY NOME ASC"; // LIKE, busca nome por aproximação
            cmd = new MySqlCommand(Sql, Conexao.ConectorMysql);
            cmd.Parameters.AddWithValue("@nome",txtBusca.Text + "%");
            MySqlDataAdapter AdaptarDados = new MySqlDataAdapter();
            AdaptarDados.SelectCommand = cmd;

            DataTable TabelaDados = new DataTable();
            AdaptarDados.Fill(TabelaDados);//Fill é preencher

            grid.DataSource = TabelaDados;
            Conexao.FecharConexao();

            FormatarGrid();

        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Imagens(*.jpg; *.png; *.jpeg) | *.jpg; *png*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                

                CaminhoFotoEscolhida = dialog.FileName.ToString();// caminho da img

                pictureBox.ImageLocation = CaminhoFotoEscolhida;

            }
        
        }
    }
}
