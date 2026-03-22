using System.Collections.Generic;

namespace biblioteca_app
{
    public class Biblioteca
    {
        public List<Libro> Libros = new List<Libro>();
        public List<Usuario> Usuarios = new List<Usuario>();
        public List<Prestamo> Prestamos = new List<Prestamo>();
    }
}