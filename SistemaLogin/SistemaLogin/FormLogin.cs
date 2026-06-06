using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaLogin
{

   
    public partial class FormLogin: Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnSenha_Click(object sender, EventArgs e)
        {

            bool verifica = CadastroUsuarios.Login(txtUsuario.Text, txtSenha.Text);


            if (verifica)
            {
                MessageBox.Show("Bem vindo ao sistema");
                FormLogin.ActiveForm.Close();// Fecha a tela de login e continua a aplicação que abre a tela principal
                                             //posso utilizar tambem o metodo Hide() que esconde a tela de login e abre a tela principal
                                             //ou posso utilizar o this.Close() que fecha a tela de login.

            }
            else
            {
                MessageBox.Show("Usuário ou senha inválidos");
                txtSenha.Text = "";
                txtUsuario.Text = "";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();// Metodo para fechar janela;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            

            FormLogin.ActiveForm.Hide();
            FormCadastro Form = new FormCadastro();
            ScreenDarkener.DarkenScreen(this);
            Form.ShowDialog();

            ScreenDarkener.ClearScreen();


        }

        private void KeyPressEnter(object sender, KeyPressEventArgs e)
        {
            btnSenha_Click(sender, e);



            
            
        }



    }
}
