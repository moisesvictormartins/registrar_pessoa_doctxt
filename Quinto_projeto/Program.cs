using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Quinto_projeto
{
    internal class Program
    {
        static string delimitadorInicio;
        static string delimitadorFim;
        static string tagNome;
        static string tagDataDeNascimento;
        static string tagNomeDaRua;
        static string tagNumeroDaCasa;
        static string tagNumeroDoDocumento;
        static string caminhoArquivo;

        public struct DadosCadastraisStruct
        {
            public string Nome;
            public DateTime DataDeNascimento;
            public string NomeDaRua;
            public UInt32 NumeroDaCasa;
            public string NumeroDoDocumento;
        }

        public enum Resultado_e
        {
            Sucesso = 0,
            Sair = 1,
            Excessao = 2
        }

        public static void MostrarMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
            Console.WriteLine("Pressiona qualquer tecla para continuar!");
            Console.ReadKey();
            Console.Clear();
        }

        public static Resultado_e PegaString(ref string minhaString, string mensagem)
        {
            Resultado_e retorno;
            Console.WriteLine(mensagem);
            string temp = Console.ReadLine();
            if (temp == "S" || temp == "s")
            {
                retorno = Resultado_e.Sair;
            }
            else
            {
                minhaString = temp;
                retorno = Resultado_e.Sucesso;
            }
            Console.Clear();
            return retorno;
        }

        public static Resultado_e Pegadata(ref DateTime data, string mensagem)
        {
            Resultado_e retorno;
            do
            {
                try
                {
                    Console.WriteLine(mensagem);
                    string temp = Console.ReadLine();
                    if (temp == "S" || temp == "s")
                    {
                        retorno = Resultado_e.Sair;
                    }
                    else
                    {
                        data = Convert.ToDateTime(temp);
                        retorno = Resultado_e.Sucesso;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("EXCECAO: " + e.Message);
                    Console.WriteLine("Pressione qualquer tecla para continuar! ");
                    Console.ReadKey();
                    Console.Clear();
                    retorno = Resultado_e.Excessao;
                }
            } while (retorno == Resultado_e.Excessao);
            Console.Clear();
            return retorno;
        }

        public static Resultado_e PegaUInt32(ref UInt32 numeroUInt32, string mensagem)
        {
            Resultado_e retorno;
            do
            {
                try
                {
                    Console.WriteLine(mensagem);
                    string temp = Console.ReadLine();
                    if (temp == "S" || temp == "s")
                    {
                        retorno = Resultado_e.Sair;
                    }
                    else
                    {
                        numeroUInt32 = Convert.ToUInt32(temp);
                        retorno = Resultado_e.Sucesso;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("EXCECAO: " + e.Message);
                    Console.WriteLine("Pressione qualquer tecla para continuar! ");
                    Console.ReadKey();
                    Console.Clear();
                    retorno = Resultado_e.Excessao;
                }
            } while (retorno == Resultado_e.Excessao);
            Console.Clear();
            return retorno;
        }

        public static Resultado_e CadastrarUsuario(ref List<DadosCadastraisStruct> ListaDeUsuarios)
        {
            DadosCadastraisStruct cadastroUsuario;
            cadastroUsuario.Nome = "";
            cadastroUsuario.DataDeNascimento = new DateTime();
            cadastroUsuario.NomeDaRua = "";
            cadastroUsuario.NumeroDaCasa = 0;
            cadastroUsuario.NumeroDoDocumento = "";

            if (PegaString(ref cadastroUsuario.Nome, "Digite o nome completo ou digite S para sair! ") == Resultado_e.Sair)
                return Resultado_e.Sair;
            if(Pegadata(ref cadastroUsuario.DataDeNascimento, "Digite a data de nascimento no formato DD/MM/YYYY ou digite S para sair! ") == Resultado_e.Sair)
                return Resultado_e.Sair;
            if (PegaString(ref cadastroUsuario.NumeroDoDocumento, "Digite o número do documento ou digite S para sair! ") == Resultado_e.Sair)
                return Resultado_e.Sair;
            if (PegaString(ref cadastroUsuario.NomeDaRua, "Digite o nome da rua ou digite S para sair! ") == Resultado_e.Sair)
                return Resultado_e.Sair;
            if (PegaUInt32(ref cadastroUsuario.NumeroDaCasa, "Digite o número da casa ou digite S para sair! ") == Resultado_e.Sair)
                return Resultado_e.Sair;
            ListaDeUsuarios.Add(cadastroUsuario);
            GravarDados(caminhoArquivo, ListaDeUsuarios);
            return Resultado_e.Sucesso;

        }       

        public static void GravarDados(string caminho, List<DadosCadastraisStruct> ListaDeUsuarios)
        {
            try
            {
                string conteudoArquivo = "";
                foreach (DadosCadastraisStruct cadastro in ListaDeUsuarios)
                {
                    conteudoArquivo += delimitadorInicio + Environment.NewLine;
                    conteudoArquivo += tagNome + cadastro.Nome + Environment.NewLine;
                    conteudoArquivo += tagDataDeNascimento + cadastro.DataDeNascimento.ToString("dd/MM/yyyy") + Environment.NewLine;
                    conteudoArquivo += tagNumeroDoDocumento + cadastro.NumeroDoDocumento + Environment.NewLine;
                    conteudoArquivo += tagNomeDaRua + cadastro.NomeDaRua + Environment.NewLine;
                    conteudoArquivo += tagNumeroDaCasa + cadastro.NumeroDaCasa.ToString() + Environment.NewLine;
                    conteudoArquivo += delimitadorFim + Environment.NewLine;
                }
                File.WriteAllText(caminho, conteudoArquivo);
            }
            catch(Exception e)
            {
                Console.WriteLine("EXCECAO: " + e.Message);
            }
        }

        public static void CarregaDados(string caminho, ref List<DadosCadastraisStruct> ListaDeUsuarios)
        {
            try
            {
                if(File.Exists(caminho))
                {
                    string[] conteudoArquivo = File.ReadAllLines(caminho);
                    DadosCadastraisStruct DadosCadastrais;
                    DadosCadastrais.Nome = "";
                    DadosCadastrais.DataDeNascimento = new DateTime();
                    DadosCadastrais.NomeDaRua = "";
                    DadosCadastrais.NumeroDaCasa = 0;
                    DadosCadastrais.NumeroDoDocumento = "";

                    foreach (string linha in conteudoArquivo)
                    {
                        if (linha.Contains(delimitadorInicio))
                            continue;
                        if (linha.Contains(delimitadorFim))
                            ListaDeUsuarios.Add(DadosCadastrais);
                        if (linha.Contains(tagNome))
                            DadosCadastrais.Nome = linha.Replace(tagNome, "");
                        if (linha.Contains(tagDataDeNascimento))
                            DadosCadastrais.DataDeNascimento = Convert.ToDateTime(linha.Replace(tagDataDeNascimento, ""));
                        if (linha.Contains(tagNumeroDoDocumento))
                            DadosCadastrais.NumeroDoDocumento = linha.Replace(tagNumeroDoDocumento, "");
                        if (linha.Contains(tagNomeDaRua))
                            DadosCadastrais.NomeDaRua = linha.Replace(tagNomeDaRua, "");
                        if (linha.Contains(tagNumeroDaCasa))
                            DadosCadastrais.NumeroDaCasa = Convert.ToUInt32(linha.Replace(tagNumeroDaCasa, ""));
                    }

                }
                else
                {
                    Console.WriteLine("Arquivo não encontrado! ");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("EXCECAO: " + e.Message);
            }

        }

        public static void BuscaUsuarioPeloDoc(List<DadosCadastraisStruct> ListaDeUsuarios)
        {
            Console.WriteLine("Digite o numero do documento para buscar o usuario ou digite S para sair! ");
            string temp = Console.ReadLine();
            if (temp.ToLower() == "s" || temp.ToLower() == "")
                return;
            else
            {
                List<DadosCadastraisStruct> ListaDeUsuariosTemp = ListaDeUsuarios.Where(usuario => usuario.NumeroDoDocumento == temp).ToList();
                if(ListaDeUsuariosTemp.Count > 0)
                {
                    foreach(DadosCadastraisStruct usuario in ListaDeUsuariosTemp)
                    {
                        Console.WriteLine(tagNome + usuario.Nome);
                        Console.WriteLine(tagDataDeNascimento + usuario.DataDeNascimento.ToString("dd/MM/yyyy"));
                        Console.WriteLine(tagNumeroDoDocumento + usuario.NumeroDoDocumento);
                        Console.WriteLine(tagNomeDaRua + usuario.NomeDaRua);
                        Console.WriteLine(tagNumeroDaCasa + usuario.NumeroDaCasa);

                    }
                }
                else
                {
                    Console.WriteLine("Nenhum usuario possui o documento: " + temp);
                }
                MostrarMensagem("");
            }
        }

        public static void ExcluirUsuarioPeloDoc(ref List<DadosCadastraisStruct> ListaDeUsuarios)
        {
            Console.WriteLine("Digite o numero do documento do usuario que deseja excluir ou digite S para sair! ");
            string temp = Console.ReadLine();
            bool usuarioExcluido= false;
            if (temp.ToLower() == "s" || temp.ToLower() == "")
                return;
            else
            {
                List<DadosCadastraisStruct> ListaDeUsuariosTemp = ListaDeUsuarios.Where(x => x.NumeroDoDocumento == temp).ToList();
                if(ListaDeUsuariosTemp.Count > 0)
                {
                    foreach(DadosCadastraisStruct usuario in ListaDeUsuariosTemp)
                    {
                        ListaDeUsuarios.Remove(usuario);
                        usuarioExcluido = true;
                    }
                    if (usuarioExcluido)
                        GravarDados(caminhoArquivo, ListaDeUsuarios);
                    Console.WriteLine(ListaDeUsuariosTemp.Count + " usuário(s) com o documento " + temp + " foi excluído(s)! ");
                }
                else
                {
                    Console.WriteLine("Nenhum usuário possui o documento: " + temp);
                }
            }
            MostrarMensagem("");

        }


        static void Main(string[] args)
        {
            List<DadosCadastraisStruct> ListaDeUsuarios = new List<DadosCadastraisStruct>();
            string opcao = "";
            delimitadorInicio = "##### INICIO #####";
            delimitadorFim = "##### FIM #####";
            tagNome = "NOME: ";
            tagDataDeNascimento = "DATA DE NASCIMENTO: ";
            tagNomeDaRua ="NOME DA RUA: ";
            tagNumeroDaCasa = "NUMERO DA CASA: ";
            tagNumeroDoDocumento = "NUMERO DO DOCUMENTO: ";
            caminhoArquivo = @"baseDeDados.txt";

            CarregaDados(caminhoArquivo, ref ListaDeUsuarios);
            do
            {
                Console.WriteLine("Pressione C para cadastrar um novo usuário! ");
                Console.WriteLine("Pressione B para buscar um usuário! ");
                Console.WriteLine("Pressione E para excluir um usuário! ");
                Console.WriteLine("Pressione S para sair! ");
                opcao = Console.ReadKey(true).KeyChar.ToString().ToLower();
                
                if (opcao == "c")
                {
                    //cadastrar usuario
                    CadastrarUsuario(ref ListaDeUsuarios);
                }
                else if (opcao == "b")
                {
                    //buscar usuario
                    BuscaUsuarioPeloDoc(ListaDeUsuarios);
                }
                else if(opcao == "e")
                {
                    //Excluir usuario
                    ExcluirUsuarioPeloDoc(ref ListaDeUsuarios);
                }
                else if (opcao == "s")
                {
                    //Sair da aplicação
                    MostrarMensagem("Encerrando o Programa! ");
                }
                else
                {
                    MostrarMensagem("Opção desconhecida! ");
                }
            } while (opcao != "s");

        }
    }
}
