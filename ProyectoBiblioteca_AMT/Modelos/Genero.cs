using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBiblioteca_AMT.Modelos
{
    public class Genero
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // Para mostrar en ListBox
        public override string ToString()
        {
            return Nombre;
        }
    }
}
