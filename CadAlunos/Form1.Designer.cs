namespace CadAlunos
{
    partial class CadAlunos
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_Nome = new System.Windows.Forms.Label();
            this.lbl_Prontuario = new System.Windows.Forms.Label();
            this.lbl_CPF = new System.Windows.Forms.Label();
            this.lbl_RG = new System.Windows.Forms.Label();
            this.TxtBox_Prontuario = new System.Windows.Forms.TextBox();
            this.TxtBox_Nome = new System.Windows.Forms.TextBox();
            this.TxtBox_CPF = new System.Windows.Forms.TextBox();
            this.TxtBox_RG = new System.Windows.Forms.TextBox();
            this.lbl_Email = new System.Windows.Forms.Label();
            this.TxtBox_Email = new System.Windows.Forms.TextBox();
            this.btn_Incluir = new System.Windows.Forms.Button();
            this.btn_Limpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Nome
            // 
            this.lbl_Nome.AutoSize = true;
            this.lbl_Nome.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Nome.Location = new System.Drawing.Point(92, 101);
            this.lbl_Nome.Name = "lbl_Nome";
            this.lbl_Nome.Size = new System.Drawing.Size(67, 23);
            this.lbl_Nome.TabIndex = 0;
            this.lbl_Nome.Text = "Nome:";
            // 
            // lbl_Prontuario
            // 
            this.lbl_Prontuario.AutoSize = true;
            this.lbl_Prontuario.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Prontuario.Location = new System.Drawing.Point(92, 34);
            this.lbl_Prontuario.Name = "lbl_Prontuario";
            this.lbl_Prontuario.Size = new System.Drawing.Size(106, 23);
            this.lbl_Prontuario.TabIndex = 1;
            this.lbl_Prontuario.Text = "Prontuário:";
            // 
            // lbl_CPF
            // 
            this.lbl_CPF.AutoSize = true;
            this.lbl_CPF.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CPF.Location = new System.Drawing.Point(92, 165);
            this.lbl_CPF.Name = "lbl_CPF";
            this.lbl_CPF.Size = new System.Drawing.Size(54, 23);
            this.lbl_CPF.TabIndex = 2;
            this.lbl_CPF.Text = "CPF:";
            // 
            // lbl_RG
            // 
            this.lbl_RG.AutoSize = true;
            this.lbl_RG.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_RG.Location = new System.Drawing.Point(389, 166);
            this.lbl_RG.Name = "lbl_RG";
            this.lbl_RG.Size = new System.Drawing.Size(45, 23);
            this.lbl_RG.TabIndex = 3;
            this.lbl_RG.Text = "RG:";
            // 
            // TxtBox_Prontuario
            // 
            this.TxtBox_Prontuario.Location = new System.Drawing.Point(204, 40);
            this.TxtBox_Prontuario.Name = "TxtBox_Prontuario";
            this.TxtBox_Prontuario.Size = new System.Drawing.Size(392, 20);
            this.TxtBox_Prontuario.TabIndex = 4;
            this.TxtBox_Prontuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtBox_Prontuario_KeyPress);
            // 
            // TxtBox_Nome
            // 
            this.TxtBox_Nome.Location = new System.Drawing.Point(204, 105);
            this.TxtBox_Nome.Name = "TxtBox_Nome";
            this.TxtBox_Nome.Size = new System.Drawing.Size(392, 20);
            this.TxtBox_Nome.TabIndex = 5;
            this.TxtBox_Nome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtBox_Nome_KeyPress);
            // 
            // TxtBox_CPF
            // 
            this.TxtBox_CPF.Location = new System.Drawing.Point(204, 169);
            this.TxtBox_CPF.Name = "TxtBox_CPF";
            this.TxtBox_CPF.Size = new System.Drawing.Size(156, 20);
            this.TxtBox_CPF.TabIndex = 6;
            this.TxtBox_CPF.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtBox_CPF_KeyPress);
            // 
            // TxtBox_RG
            // 
            this.TxtBox_RG.Location = new System.Drawing.Point(440, 169);
            this.TxtBox_RG.Name = "TxtBox_RG";
            this.TxtBox_RG.Size = new System.Drawing.Size(156, 20);
            this.TxtBox_RG.TabIndex = 7;
            this.TxtBox_RG.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtBox_RG_KeyPress);
            // 
            // lbl_Email
            // 
            this.lbl_Email.AutoSize = true;
            this.lbl_Email.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Email.Location = new System.Drawing.Point(92, 242);
            this.lbl_Email.Name = "lbl_Email";
            this.lbl_Email.Size = new System.Drawing.Size(75, 23);
            this.lbl_Email.TabIndex = 8;
            this.lbl_Email.Text = "E-Mail:";
            // 
            // TxtBox_Email
            // 
            this.TxtBox_Email.Location = new System.Drawing.Point(204, 246);
            this.TxtBox_Email.Name = "TxtBox_Email";
            this.TxtBox_Email.Size = new System.Drawing.Size(392, 20);
            this.TxtBox_Email.TabIndex = 9;
            this.TxtBox_Email.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtBox_Email_KeyPress);
            // 
            // btn_Incluir
            // 
            this.btn_Incluir.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Incluir.Location = new System.Drawing.Point(204, 338);
            this.btn_Incluir.Name = "btn_Incluir";
            this.btn_Incluir.Size = new System.Drawing.Size(101, 31);
            this.btn_Incluir.TabIndex = 10;
            this.btn_Incluir.Text = "Incluir";
            this.btn_Incluir.UseVisualStyleBackColor = true;
            this.btn_Incluir.Click += new System.EventHandler(this.btn_Incluir_Click);
            // 
            // btn_Limpar
            // 
            this.btn_Limpar.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Limpar.Location = new System.Drawing.Point(495, 338);
            this.btn_Limpar.Name = "btn_Limpar";
            this.btn_Limpar.Size = new System.Drawing.Size(101, 31);
            this.btn_Limpar.TabIndex = 11;
            this.btn_Limpar.Text = "Limpar";
            this.btn_Limpar.UseVisualStyleBackColor = true;
            // 
            // CadAlunos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 450);
            this.Controls.Add(this.btn_Limpar);
            this.Controls.Add(this.btn_Incluir);
            this.Controls.Add(this.TxtBox_Email);
            this.Controls.Add(this.lbl_Email);
            this.Controls.Add(this.TxtBox_RG);
            this.Controls.Add(this.TxtBox_CPF);
            this.Controls.Add(this.TxtBox_Nome);
            this.Controls.Add(this.TxtBox_Prontuario);
            this.Controls.Add(this.lbl_RG);
            this.Controls.Add(this.lbl_CPF);
            this.Controls.Add(this.lbl_Prontuario);
            this.Controls.Add(this.lbl_Nome);
            this.Name = "CadAlunos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Alunos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Nome;
        private System.Windows.Forms.Label lbl_Prontuario;
        private System.Windows.Forms.Label lbl_CPF;
        private System.Windows.Forms.Label lbl_RG;
        private System.Windows.Forms.TextBox TxtBox_Prontuario;
        private System.Windows.Forms.TextBox TxtBox_Nome;
        private System.Windows.Forms.TextBox TxtBox_CPF;
        private System.Windows.Forms.TextBox TxtBox_RG;
        private System.Windows.Forms.Label lbl_Email;
        private System.Windows.Forms.TextBox TxtBox_Email;
        private System.Windows.Forms.Button btn_Incluir;
        private System.Windows.Forms.Button btn_Limpar;
    }
}

