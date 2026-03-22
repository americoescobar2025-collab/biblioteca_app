namespace biblioteca_app
{
    partial class Form1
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
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            btnAgregarLibro = new Button();
            btnEditarLibro = new Button();
            btnEliminarLibro = new Button();
            dataGridLibros = new DataGridView();
            txtNombre = new TextBox();
            btnAgregarUsuario = new Button();
            dataGridUsuarios = new DataGridView();
            txtIdLIbro = new TextBox();
            txtIdUsuario = new TextBox();
            btnPrestamo = new Button();
            dataGridPrestamos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridLibros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridPrestamos).BeginInit();
            SuspendLayout();
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(30, 5);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(150, 31);
            txtTitulo.TabIndex = 0;
            txtTitulo.Text = "Titulo";
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(30, 42);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(150, 31);
            txtAutor.TabIndex = 1;
            txtAutor.Text = "Autor";
            // 
            // btnAgregarLibro
            // 
            btnAgregarLibro.Location = new Point(30, 79);
            btnAgregarLibro.Name = "btnAgregarLibro";
            btnAgregarLibro.Size = new Size(150, 34);
            btnAgregarLibro.TabIndex = 2;
            btnAgregarLibro.Text = "Agregar Libro";
            btnAgregarLibro.UseVisualStyleBackColor = true;
            btnAgregarLibro.Click += btnAgregarLibro_Click;
            // 
            // btnEditarLibro
            // 
            btnEditarLibro.Location = new Point(30, 119);
            btnEditarLibro.Name = "btnEditarLibro";
            btnEditarLibro.Size = new Size(150, 34);
            btnEditarLibro.TabIndex = 3;
            btnEditarLibro.Text = "Editar Libro";
            btnEditarLibro.UseVisualStyleBackColor = true;
            btnEditarLibro.Click += btnEditarLibro_Click;
            // 
            // btnEliminarLibro
            // 
            btnEliminarLibro.Location = new Point(30, 159);
            btnEliminarLibro.Name = "btnEliminarLibro";
            btnEliminarLibro.Size = new Size(150, 34);
            btnEliminarLibro.TabIndex = 4;
            btnEliminarLibro.Text = "Eliminar Libro";
            btnEliminarLibro.UseVisualStyleBackColor = true;
            btnEliminarLibro.Click += btnEliminarLibro_Click;
            // 
            // dataGridLibros
            // 
            dataGridLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridLibros.Location = new Point(30, 199);
            dataGridLibros.Name = "dataGridLibros";
            dataGridLibros.RowHeadersWidth = 62;
            dataGridLibros.Size = new Size(254, 378);
            dataGridLibros.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(505, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 6;
            txtNombre.Text = "Nombre";
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Location = new Point(505, 70);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(150, 34);
            btnAgregarUsuario.TabIndex = 7;
            btnAgregarUsuario.Text = "Usuario";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            btnAgregarUsuario.Click += btnAgregarUsuario_Click;
            // 
            // dataGridUsuarios
            // 
            dataGridUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridUsuarios.Location = new Point(444, 119);
            dataGridUsuarios.Name = "dataGridUsuarios";
            dataGridUsuarios.RowHeadersWidth = 62;
            dataGridUsuarios.Size = new Size(290, 401);
            dataGridUsuarios.TabIndex = 8;
            // 
            // txtIdLIbro
            // 
            txtIdLIbro.Location = new Point(845, -4);
            txtIdLIbro.Name = "txtIdLIbro";
            txtIdLIbro.Size = new Size(150, 31);
            txtIdLIbro.TabIndex = 9;
            txtIdLIbro.Text = "Id LIbro";
            // 
            // txtIdUsuario
            // 
            txtIdUsuario.Location = new Point(845, 33);
            txtIdUsuario.Name = "txtIdUsuario";
            txtIdUsuario.Size = new Size(150, 31);
            txtIdUsuario.TabIndex = 10;
            txtIdUsuario.Text = "Id Usuario";
            // 
            // btnPrestamo
            // 
            btnPrestamo.Location = new Point(845, 79);
            btnPrestamo.Name = "btnPrestamo";
            btnPrestamo.Size = new Size(112, 34);
            btnPrestamo.TabIndex = 11;
            btnPrestamo.Text = "Prestamo";
            btnPrestamo.UseVisualStyleBackColor = true;
            btnPrestamo.Click += btnPrestamo_Click;
            // 
            // dataGridPrestamos
            // 
            dataGridPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridPrestamos.Location = new Point(845, 134);
            dataGridPrestamos.Name = "dataGridPrestamos";
            dataGridPrestamos.RowHeadersWidth = 62;
            dataGridPrestamos.Size = new Size(353, 443);
            dataGridPrestamos.TabIndex = 12;
          
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1301, 641);
            Controls.Add(dataGridPrestamos);
            Controls.Add(btnPrestamo);
            Controls.Add(txtIdUsuario);
            Controls.Add(txtIdLIbro);
            Controls.Add(dataGridUsuarios);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(txtNombre);
            Controls.Add(dataGridLibros);
            Controls.Add(btnEliminarLibro);
            Controls.Add(btnEditarLibro);
            Controls.Add(btnAgregarLibro);
            Controls.Add(txtAutor);
            Controls.Add(txtTitulo);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridLibros).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridPrestamos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitulo;
        private TextBox txtAutor;
        private Button btnAgregarLibro;
        private Button btnEditarLibro;
        private Button btnEliminarLibro;
        private DataGridView dataGridLibros;
        private TextBox txtNombre;
        private Button btnAgregarUsuario;
        private DataGridView dataGridUsuarios;
        private TextBox txtIdLIbro;
        private TextBox txtIdUsuario;
        private Button btnPrestamo;
        private DataGridView dataGridPrestamos;
    }
}