using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadAlunos
{
    public class Aluno
    {
        private string _prontuario;
        private string _nome;
        private string _cpf;
        private string _rg;
        private string _email;

        public string prontuario
        {
            get { return _prontuario; }
            set { _prontuario = value; }
        }
        public string nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
        public string cpf
        {
            get { return _cpf; }
            set { _cpf = value; }
        }
        public string rg
        {
            get { return _rg; }
            set { _rg = value; }
        }
        public string email
        {
            get { return _email; }
            set { _email = value; }
        }
    }

    public void Incluir()
        {
            SqlConnection Con = new SqlConnection();
            try
            {
                Con.ConnectionString = "Data Source=localhost;Initial Catalog=dbAcademico;Integrated Security=True;Encrypt=False";

                SqlCommand Comando = new SqlCommand();
                Comando.Connection = Con;
                Comando.CommandType = CommandType.Text;
                Comando.CommandText = "insert into Aluno(Prontuario,Nome,CPF,RG,Email) values (@Prontuario,@Nome,@CPF,@RG,@Email)";

                Comando.Parameters.AddWithValue("@Prontuario", prontuario);
                Comando.Parameters.AddWithValue("@Nome", nome);
                Comando.Parameters.AddWithValue("@CPF", cpf);
                Comando.Parameters.AddWithValue("@RG", rg);
                Comando.Parameters.AddWithValue("@Email", email);

                Con.Open();

                Comando.ExecuteScalar();
            }
            catch (SqlException e)
            {
                throw new Exception("Erro no banco de dados" + e.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }
    }
}
