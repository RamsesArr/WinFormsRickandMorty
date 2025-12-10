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
            label1.Location = new Point(14, 24);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 0;
            label1.Text = "Usuario :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 68);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 1;
            label2.Text = "Contraseña :";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(104, 13);
            txtUser.Margin = new Padding(3, 4, 3, 4);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(114, 27);
            txtUser.TabIndex = 2;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(104, 57);
            txtPass.Margin = new Padding(3, 4, 3, 4);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(114, 27);
            txtPass.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(85, 117);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(134, 29);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar sesión";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // dgvPublic
            // 
            dgvPublic.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPublic.Location = new Point(256, 13);
            dgvPublic.Margin = new Padding(3, 4, 3, 4);
            dgvPublic.Name = "dgvPublic";
            dgvPublic.RowHeadersWidth = 51;
            dgvPublic.Size = new Size(645, 155);
            dgvPublic.TabIndex = 5;
            dgvPublic.CellClick += dgvPublic_CellClick;
            dgvPublic.CellContentClick += dgvPublic_CellContentClick;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(546, 221);
            pictureBox.Margin = new Padding(3, 4, 3, 4);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(294, 189);
            pictureBox.TabIndex = 7;
            pictureBox.TabStop = false;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(324, 254);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 10;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(324, 308);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(125, 27);
            txtEstado.TabIndex = 11;
            // 
            // txtEspecie
            // 
            txtEspecie.Location = new Point(324, 363);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(125, 27);
            txtEspecie.TabIndex = 12;
            // 
            // txtGenero
            // 
            txtGenero.Location = new Point(324, 416);
            txtGenero.Name = "txtGenero";
            txtGenero.Size = new Size(125, 27);
            txtGenero.TabIndex = 13;
            // 
            // txtID
            // 
            txtID.Location = new Point(324, 201);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 14;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(85, 201);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(134, 29);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "Buscar ID";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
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
            Margin = new Padding(3, 4, 3, 4);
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
