namespace e_Keyring
{
    partial class Principal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            gridKeys = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            consultar = new DataGridViewImageColumn();
            alterar = new DataGridViewImageColumn();
            excluir = new DataGridViewImageColumn();
            keyBindingSource1 = new BindingSource(components);
            keyBindingSource = new BindingSource(components);
            btnIncluir = new Button();
            textBox1 = new TextBox();
            btnCancelar = new Button();
            btnConfirmar = new Button();
            txtID = new TextBox();
            txtName = new TextBox();
            txtPass = new TextBox();
            panelCadastro = new Panel();
            label3 = new Label();
            txtQtd = new NumericUpDown();
            chkLower = new CheckBox();
            chkEspecial = new CheckBox();
            chkUpper = new CheckBox();
            chkNumeros = new CheckBox();
            btnGerarSenha = new Button();
            lblCodigo = new Label();
            label2 = new Label();
            label1 = new Label();
            panelPesquisa = new Panel();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)gridKeys).BeginInit();
            ((System.ComponentModel.ISupportInitialize)keyBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)keyBindingSource).BeginInit();
            panelCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtQtd).BeginInit();
            panelPesquisa.SuspendLayout();
            SuspendLayout();
            // 
            // gridKeys
            // 
            gridKeys.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridKeys.AutoGenerateColumns = false;
            gridKeys.BorderStyle = BorderStyle.Fixed3D;
            gridKeys.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridKeys.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, consultar, alterar, excluir });
            gridKeys.DataSource = keyBindingSource1;
            gridKeys.Location = new Point(3, 40);
            gridKeys.MultiSelect = false;
            gridKeys.Name = "gridKeys";
            gridKeys.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Sunken;
            gridKeys.RowHeadersVisible = false;
            gridKeys.RowTemplate.Height = 25;
            gridKeys.Size = new Size(490, 414);
            gridKeys.TabIndex = 0;
            gridKeys.CellContentClick += gridKeys_CellContentClick;
            gridKeys.CellFormatting += gridKeys_CellFormatting;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "Id";
            dataGridViewTextBoxColumn1.HeaderText = "Id";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "Name";
            dataGridViewTextBoxColumn2.HeaderText = "Name";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 350;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "Password";
            dataGridViewTextBoxColumn3.HeaderText = "Password";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Visible = false;
            // 
            // consultar
            // 
            consultar.HeaderText = "";
            consultar.Image = (Image)resources.GetObject("consultar.Image");
            consultar.Name = "consultar";
            consultar.Resizable = DataGridViewTriState.True;
            consultar.Width = 30;
            // 
            // alterar
            // 
            alterar.HeaderText = "";
            alterar.Image = (Image)resources.GetObject("alterar.Image");
            alterar.Name = "alterar";
            alterar.Resizable = DataGridViewTriState.True;
            alterar.Width = 30;
            // 
            // excluir
            // 
            excluir.HeaderText = "";
            excluir.Image = (Image)resources.GetObject("excluir.Image");
            excluir.Name = "excluir";
            excluir.Resizable = DataGridViewTriState.True;
            excluir.Width = 30;
            // 
            // keyBindingSource1
            // 
            keyBindingSource1.DataSource = typeof(DAL.Modelo.Key);
            // 
            // btnIncluir
            // 
            btnIncluir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnIncluir.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnIncluir.Image = (Image)resources.GetObject("btnIncluir.Image");
            btnIncluir.ImageAlign = ContentAlignment.MiddleLeft;
            btnIncluir.Location = new Point(379, 3);
            btnIncluir.Name = "btnIncluir";
            btnIncluir.Size = new Size(113, 31);
            btnIncluir.TabIndex = 2;
            btnIncluir.Text = "New Key";
            btnIncluir.UseVisualStyleBackColor = true;
            btnIncluir.Click += btnIncluir_Click;
            // 
            // textBox1
            // 
            textBox1.AccessibleDescription = "Find Key";
            textBox1.AccessibleName = "Find Key";
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(65, 4);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Find Key";
            textBox1.Size = new Size(311, 29);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(379, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(113, 31);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancel";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirmar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnConfirmar.Image = (Image)resources.GetObject("btnConfirmar.Image");
            btnConfirmar.ImageAlign = ContentAlignment.MiddleLeft;
            btnConfirmar.Location = new Point(263, 3);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(113, 31);
            btnConfirmar.TabIndex = 1;
            btnConfirmar.Text = "Confirm";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // txtID
            // 
            txtID.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtID.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtID.Location = new Point(5, 427);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(101, 26);
            txtID.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(3, 88);
            txtName.Name = "txtName";
            txtName.Size = new Size(190, 26);
            txtName.TabIndex = 3;
            // 
            // txtPass
            // 
            txtPass.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPass.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPass.Location = new Point(199, 88);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(243, 26);
            txtPass.TabIndex = 4;
            // 
            // panelCadastro
            // 
            panelCadastro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelCadastro.BorderStyle = BorderStyle.FixedSingle;
            panelCadastro.Controls.Add(label3);
            panelCadastro.Controls.Add(txtQtd);
            panelCadastro.Controls.Add(chkLower);
            panelCadastro.Controls.Add(chkEspecial);
            panelCadastro.Controls.Add(chkUpper);
            panelCadastro.Controls.Add(chkNumeros);
            panelCadastro.Controls.Add(btnGerarSenha);
            panelCadastro.Controls.Add(lblCodigo);
            panelCadastro.Controls.Add(label2);
            panelCadastro.Controls.Add(label1);
            panelCadastro.Controls.Add(txtID);
            panelCadastro.Controls.Add(txtPass);
            panelCadastro.Controls.Add(btnConfirmar);
            panelCadastro.Controls.Add(txtName);
            panelCadastro.Controls.Add(btnCancelar);
            panelCadastro.Location = new Point(3, 3);
            panelCadastro.Name = "panelCadastro";
            panelCadastro.Size = new Size(498, 459);
            panelCadastro.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(142, 146);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 15;
            label3.Text = "Quantidade ";
            // 
            // txtQtd
            // 
            txtQtd.ImeMode = ImeMode.NoControl;
            txtQtd.Location = new Point(104, 145);
            txtQtd.Name = "txtQtd";
            txtQtd.Size = new Size(34, 23);
            txtQtd.TabIndex = 14;
            txtQtd.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // chkLower
            // 
            chkLower.AutoSize = true;
            chkLower.Checked = true;
            chkLower.CheckState = CheckState.Checked;
            chkLower.Location = new Point(8, 221);
            chkLower.Name = "chkLower";
            chkLower.Size = new Size(86, 19);
            chkLower.TabIndex = 13;
            chkLower.Text = "Minúsculas";
            chkLower.UseVisualStyleBackColor = true;
            chkLower.Visible = false;
            // 
            // chkEspecial
            // 
            chkEspecial.AutoSize = true;
            chkEspecial.Checked = true;
            chkEspecial.CheckState = CheckState.Checked;
            chkEspecial.Location = new Point(8, 196);
            chkEspecial.Name = "chkEspecial";
            chkEspecial.Size = new Size(73, 19);
            chkEspecial.TabIndex = 12;
            chkEspecial.Text = "Especiais";
            chkEspecial.UseVisualStyleBackColor = true;
            // 
            // chkUpper
            // 
            chkUpper.AutoSize = true;
            chkUpper.Checked = true;
            chkUpper.CheckState = CheckState.Checked;
            chkUpper.Location = new Point(8, 171);
            chkUpper.Name = "chkUpper";
            chkUpper.Size = new Size(86, 19);
            chkUpper.TabIndex = 11;
            chkUpper.Text = "Maiúsculos";
            chkUpper.UseVisualStyleBackColor = true;
            // 
            // chkNumeros
            // 
            chkNumeros.AutoSize = true;
            chkNumeros.Checked = true;
            chkNumeros.CheckState = CheckState.Checked;
            chkNumeros.Location = new Point(8, 146);
            chkNumeros.Name = "chkNumeros";
            chkNumeros.Size = new Size(75, 19);
            chkNumeros.TabIndex = 10;
            chkNumeros.Text = "Números";
            chkNumeros.UseVisualStyleBackColor = true;
            // 
            // btnGerarSenha
            // 
            btnGerarSenha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGerarSenha.Image = (Image)resources.GetObject("btnGerarSenha.Image");
            btnGerarSenha.Location = new Point(447, 80);
            btnGerarSenha.Name = "btnGerarSenha";
            btnGerarSenha.Size = new Size(44, 39);
            btnGerarSenha.TabIndex = 8;
            btnGerarSenha.UseVisualStyleBackColor = true;
            btnGerarSenha.Click += btnGerarSenha_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCodigo.Location = new Point(2, 409);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(17, 15);
            lblCodigo.TabIndex = 7;
            lblCodigo.Text = "Id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(197, 70);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 6;
            label2.Text = "Pass";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(1, 70);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 5;
            label1.Text = "Name";
            // 
            // panelPesquisa
            // 
            panelPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelPesquisa.BorderStyle = BorderStyle.FixedSingle;
            panelPesquisa.Controls.Add(lblTitulo);
            panelPesquisa.Controls.Add(gridKeys);
            panelPesquisa.Controls.Add(textBox1);
            panelPesquisa.Controls.Add(btnIncluir);
            panelPesquisa.Location = new Point(3, 3);
            panelPesquisa.Name = "panelPesquisa";
            panelPesquisa.Size = new Size(498, 459);
            panelPesquisa.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitulo.Location = new Point(8, 7);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(51, 24);
            lblTitulo.TabIndex = 4;
            lblTitulo.Text = "Keys";
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(505, 465);
            Controls.Add(panelCadastro);
            Controls.Add(panelPesquisa);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Principal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "e-Keyring";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridKeys).EndInit();
            ((System.ComponentModel.ISupportInitialize)keyBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)keyBindingSource).EndInit();
            panelCadastro.ResumeLayout(false);
            panelCadastro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtQtd).EndInit();
            panelPesquisa.ResumeLayout(false);
            panelPesquisa.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView gridKeys;
        private TextBox textBox1;
        private Button btnIncluir;
        private Button btnConfirmar;
        private Button btnCancelar;
        private TextBox txtID;
        private TextBox txtName;
        private TextBox txtPass;
        private Panel panelCadastro;
        private Panel panelPesquisa;
        private Label label1;
        private Label lblCodigo;
        private Label label2;
        private Label lblTitulo;
        private BindingSource keyBindingSource;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private CheckBox chkLower;
        private CheckBox chkEspecial;
        private CheckBox chkUpper;
        private CheckBox chkNumeros;
        private Button btnGerarSenha;
        private NumericUpDown txtQtd;
        private Label label3;
        private BindingSource keyBindingSource1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewImageColumn consultar;
        private DataGridViewImageColumn alterar;
        private DataGridViewImageColumn excluir;
    }
}