using System;
using System.Linq;
using System.Windows.Forms;

namespace biblioteca_app
{
    public partial class Form1 : Form
    {
        Biblioteca biblio = new Biblioteca();

        public Form1()
        {
            InitializeComponent();
        }

        // ================= LIBROS =================
        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            if (txtTitulo.Text == "" || txtAutor.Text == "")
            {
                MessageBox.Show("Completa los campos");
                return;
            }

            biblio.Libros.Add(new Libro
            {
                Id = biblio.Libros.Count + 1,
                Titulo = txtTitulo.Text,
                Autor = txtAutor.Text
            });

            dataGridLibros.DataSource = null;
            dataGridLibros.DataSource = biblio.Libros;

            txtTitulo.Clear();
            txtAutor.Clear();
        }

        private void btnEditarLibro_Click(object sender, EventArgs e)
        {
            if (dataGridLibros.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridLibros.CurrentRow.Cells[0].Value);

                var libro = biblio.Libros.FirstOrDefault(l => l.Id == id);

                if (libro != null)
                {
                    libro.Titulo = txtTitulo.Text;
                    libro.Autor = txtAutor.Text;

                    dataGridLibros.DataSource = null;
                    dataGridLibros.DataSource = biblio.Libros;
                }
            }
        }

        private void btnEliminarLibro_Click(object sender, EventArgs e)
        {
            if (dataGridLibros.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridLibros.CurrentRow.Cells[0].Value);

                biblio.Libros.RemoveAll(l => l.Id == id);

                dataGridLibros.DataSource = null;
                dataGridLibros.DataSource = biblio.Libros;
            }
        }

        // ================= USUARIOS =================
        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese nombre");
                return;
            }

            biblio.Usuarios.Add(new Usuario
            {
                Id = biblio.Usuarios.Count + 1,
                Nombre = txtNombre.Text
            });

            dataGridUsuarios.DataSource = null;
            dataGridUsuarios.DataSource = biblio.Usuarios;

            txtNombre.Clear();
        }

        // ================= PRESTAMOS =================
        private void btnPrestamo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("CLICK OK");

            biblio.Prestamos.Add(new Prestamo
            {
                IdLibro = 1,
                IdUsuario = 1,
                Fecha = DateTime.Now.ToShortDateString()
            });

            MessageBox.Show("AGREGADO");

            dataGridPrestamos.DataSource = null;
            dataGridPrestamos.DataSource = biblio.Prestamos;

            MessageBox.Show("REFRESCADO");
        }

        // ================= AUTO RELLENO =================
        private void dataGridLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridLibros.CurrentRow != null)
            {
                txtTitulo.Text = dataGridLibros.CurrentRow.Cells[1].Value.ToString();
                txtAutor.Text = dataGridLibros.CurrentRow.Cells[2].Value.ToString();
            }
        }

      

        }
    }

