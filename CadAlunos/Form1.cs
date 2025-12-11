using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadAlunos
{
    public partial class CadAlunos : Form
    {
        public CadAlunos()
        {
            InitializeComponent();
        }

        private void TxtBox_Prontuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsUpper(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsLower(e.KeyChar) && !char.IsPunctuation(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtBox_Nome_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsUpper(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsLower(e.KeyChar) && !char.IsSeparator(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtBox_CPF_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtBox_Email_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLower(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '@' && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void TxtBox_RG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !char.IsPunctuation(e.KeyChar) && e.KeyChar != 'X' && e.KeyChar != 'x')
            {
                e.Handled = true;
            }
        }

        private void btn_Incluir_Click(object sender, EventArgs e)
        {
            Aluno aluno = new Aluno();

            aluno.prontuario = TxtBox_Prontuario.Text;
            aluno.nome = TxtBox_Nome.Text;
            aluno.cpf = TxtBox_CPF.Text;
            aluno.rg = TxtBox_RG.Text;
            aluno.email = TxtBox_Email.Text;

            if (Validacoes.ValidaCPF(aluno.cpf) == true && Validacoes.ValidaRG(aluno.rg) == true && Validacoes.ValidaProntuario(aluno.prontuario) == true)
            {
                MessageBox.Show("Aluno incluído com sucesso!");
            }
            else
            {
                MessageBox.Show("Dados inválidos. Verifique as informações e tente novamente.");
            }
        }
    }
}
