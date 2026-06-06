using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLogin
{
    static class CadastroUsuarios
    {
        private static List<Usuario> GetUsuarios = new List<Usuario>();


        private static Usuario[] usuarios = {
            new Usuario(){Nome = "admin", Senha = "admin"},
            new Usuario(){Nome = "user", Senha = "user"},
            new Usuario(){Nome = "teste", Senha = "teste"}


        };

        private static Usuario _userLogado = null;

        public static Usuario UserLogado
        {
            get 
            { 
                return _userLogado; 
            }
            
            private set 
            {
                _userLogado = value; 
            }

        }


        public static bool Login(string nome, string senha)
        {
            foreach (Usuario usuario in usuarios)
            {
                if (usuario.Nome == nome && usuario.Senha == senha)
                {
                    UserLogado = usuario;
                    return true;
                }
            }
            foreach (Usuario usuario in GetUsuarios)//Verificaçaõ do cadastrado atual
            {
                if (usuario.Nome == nome && usuario.Senha == senha)
                {
                    UserLogado = usuario;
                    return true;
                }
            }


            return false;
        }
        
        
        public static bool Cadastro(string nome, string senha)
        {
            foreach (Usuario usuario in usuarios)
            {
                if (usuario.Nome == nome && usuario.Senha == senha)
                {
                    return true;
                }
                else 
                { 
                    Usuario usuario1 = new Usuario() { Nome = nome, Senha = senha };
                    GetUsuarios.Add(usuario1);
                    return false;
                }
            }
            return false;
        }


        














}
}
