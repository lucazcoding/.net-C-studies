using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaLogin
{
    
    public partial class FormCadastro: Form
    {

        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btnCadastrando_Click(object sender, EventArgs e) {
            int auxiliar = 0;
            switch (CadastroUsuarios.Cadastro(txtCadastroUser.Text, txtCadastroSenha.Text))
            {
                case false:
                    MessageBox.Show("Usuário cadastrado com sucesso");
                    auxiliar++;
                    break;
                case true:
                    MessageBox.Show("Usuário já cadastrado");
                    txtCadastroSenha.Text = "";
                    txtCadastroUser.Text = "";
                    break;

            }
            if (auxiliar == 1)
            {
                FormCadastro.ActiveForm.Hide();  
                FormLogin formlogin = new FormLogin();

                formlogin.ShowDialog();

                
             
            }


        }

        private void btnX_Click(object sender, EventArgs e)
        {
            FormCadastro.ActiveForm.Hide();
            FormLogin formlogin = new FormLogin();
            formlogin.ShowDialog();
        }
    }
}
