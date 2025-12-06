using ProyectoBiblioteca_AMT.Modelos;
using System.IO;
using System.Data.SQLite;

namespace ProyectoBiblioteca_AMT.BaseDeDatos
{
internal class BaseDeDatosHelper
{
    private string connectionString = "Data Source=biblioteca.db;Version=3;";

    // Constructor: crea la base de datos y las tablas si no existen
    public BaseDeDatosHelper()
    {
        // Crear el archivo .db si no existe
        if (!File.Exists("biblioteca.db"))
        {
            SQLiteConnection.CreateFile("biblioteca.db");
        }

        CrearTablas();
    }

    // Crear tablas
    private void CrearTablas()
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();

            // Tabla Generos
            string queryGeneros = @"CREATE TABLE IF NOT EXISTS Generos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL
            )";

            // Tabla Libros
            string queryLibros = @"CREATE TABLE IF NOT EXISTS Libros (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL,
                Autor TEXT NOT NULL,
                Anio INTEGER,
                Estado TEXT,
                GeneroId INTEGER,
                FOREIGN KEY(GeneroId) REFERENCES Generos(Id)
            )";

            using (SQLiteCommand cmd = new SQLiteCommand(queryGeneros, conn))
            {
                cmd.ExecuteNonQuery();
            }

            using (SQLiteCommand cmd = new SQLiteCommand(queryLibros, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }


    // ============ CRUD GENEROS ============

    // Obtener todos los géneros
    public List<Genero> ObtenerGeneros()
    {
        List<Genero> generos = new List<Genero>();

        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT Id, Nombre FROM Generos ORDER BY Nombre";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    generos.Add(new Genero
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }
        }

        return generos;
    }

    // Insertar género
    public void InsertarGenero(string nombre)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "INSERT INTO Generos (Nombre) VALUES (@nombre)";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Actualizar género
    public void ActualizarGenero(int id, string nombre)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE Generos SET Nombre = @nombre WHERE Id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Eliminar género
    public void EliminarGenero(int id)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "DELETE FROM Generos WHERE Id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // ============ CRUD LIBROS ============

    // Obtener libros por género
    public List<Libro> ObtenerLibrosPorGenero(int generoId)
    {
        List<Libro> libros = new List<Libro>();

        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT Id, Titulo, Autor, Anio, Estado, GeneroId FROM Libros WHERE GeneroId = @generoId ORDER BY Titulo";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@generoId", generoId);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        libros.Add(new Libro
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Titulo = reader["Titulo"].ToString(),
                            Autor = reader["Autor"].ToString(),
                            Anio = Convert.ToInt32(reader["Anio"]),
                            Estado = reader["Estado"].ToString(),
                            GeneroId = Convert.ToInt32(reader["GeneroId"])
                        });
                    }
                }
            }
        }

        return libros;
    }

    // Buscar libros por texto
    public List<Libro> BuscarLibros(string texto)
    {
        List<Libro> libros = new List<Libro>();

        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT Id, Titulo, Autor, Anio, Estado, GeneroId FROM Libros WHERE Titulo LIKE @texto OR Autor LIKE @texto ORDER BY Titulo";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        libros.Add(new Libro
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Titulo = reader["Titulo"].ToString(),
                            Autor = reader["Autor"].ToString(),
                            Anio = Convert.ToInt32(reader["Anio"]),
                            Estado = reader["Estado"].ToString(),
                            GeneroId = Convert.ToInt32(reader["GeneroId"])
                        });
                    }
                }
            }
        }

        return libros;
    }

    // Insertar libro
    public void InsertarLibro(string titulo, string autor, int anio, string estado, int generoId)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "INSERT INTO Libros (Titulo, Autor, Anio, Estado, GeneroId) VALUES (@titulo, @autor, @anio, @estado, @generoId)";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@titulo", titulo);
                cmd.Parameters.AddWithValue("@autor", autor);
                cmd.Parameters.AddWithValue("@anio", anio);
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@generoId", generoId);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Actualizar libro
    public void ActualizarLibro(int id, string titulo, string autor, int anio, string estado, int generoId)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE Libros SET Titulo = @titulo, Autor = @autor, Anio = @anio, Estado = @estado, GeneroId = @generoId WHERE Id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@titulo", titulo);
                cmd.Parameters.AddWithValue("@autor", autor);
                cmd.Parameters.AddWithValue("@anio", anio);
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@generoId", generoId);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Eliminar libro
    public void EliminarLibro(int id)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string query = "DELETE FROM Libros WHERE Id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
}
