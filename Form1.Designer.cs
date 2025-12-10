namespace WinFormsRickandMorty
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            dgvPublic = new DataGridView();
            pictureBox = new PictureBox();
            txtNombre = new TextBox();
            txtEstado = new TextBox();
            txtEspecie = new TextBox();
            txtGenero = new TextBox();
            txtID = new TextBox();
            btnBuscar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPublic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Usuario :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 51);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 1;
            label2.Text = "Contraseña :";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(91, 10);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 2;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(91, 43);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(100, 23);
            txtPass.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(74, 88);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(117, 22);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar sesión";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // dgvPublic
            // 
            dgvPublic.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPublic.Location = new Point(224, 10);
            dgvPublic.Name = "dgvPublic";
            dgvPublic.RowHeadersWidth = 51;
            dgvPublic.Size = new Size(564, 116);
            dgvPublic.TabIndex = 5;
            dgvPublic.CellClick += dgvPublic_CellClick;
            dgvPublic.CellContentClick += dgvPublic_CellContentClick;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(432, 132);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(361, 316);
            pictureBox.TabIndex = 7;
            pictureBox.TabStop = false;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(284, 190);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(110, 23);
            txtNombre.TabIndex = 10;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(284, 231);
            txtEstado.Margin = new Padding(3, 2, 3, 2);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(110, 23);
            txtEstado.TabIndex = 11;
            // 
            // txtEspecie
            // 
            txtEspecie.Location = new Point(284, 272);
            txtEspecie.Margin = new Padding(3, 2, 3, 2);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(110, 23);
            txtEspecie.TabIndex = 12;
            // 
            // txtGenero
            // 
            txtGenero.Location = new Point(284, 312);
            txtGenero.Margin = new Padding(3, 2, 3, 2);
            txtGenero.Name = "txtGenero";
            txtGenero.Size = new Size(110, 23);
            txtGenero.TabIndex = 13;
            // 
            // txtID
            // 
            txtID.Location = new Point(284, 151);
            txtID.Margin = new Padding(3, 2, 3, 2);
            txtID.Name = "txtID";
            txtID.Size = new Size(110, 23);
            txtID.TabIndex = 14;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(74, 151);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(117, 22);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "Buscar ID";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBuscar);
            Controls.Add(txtID);
            Controls.Add(txtGenero);
            Controls.Add(txtEspecie);
            Controls.Add(txtEstado);
            Controls.Add(txtNombre);
            Controls.Add(pictureBox);
            Controls.Add(dgvPublic);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPublic).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private DataGridView dgvPublic;
        private PictureBox pictureBox;
        private TextBox txtNombre;
        private TextBox txtEstado;
        private TextBox txtEspecie;
        private TextBox txtGenero;
        private TextBox txtID;
        private Button btnBuscar;
    }
}
