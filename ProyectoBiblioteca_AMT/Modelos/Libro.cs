using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBiblioteca_AMT.Modelos
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int GeneroId { get; set; }

        public override string ToString()
        {
            return $"{Titulo} - {Autor} ({Anio})";
        }
    }
}
