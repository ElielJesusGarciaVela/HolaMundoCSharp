namespace Ejercicio14
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SQLite;

    namespace HolaMundoWPF
    {
        public class Articulo
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Marca { get; set; }
            public int Stock { get; set; }
            public string Talla { get; set; }
            public string Seccion { get; set; }
            public int Descuento { get; set; }
        }

        public class ArticuloDb
        {
            public static void Insertar(Articulo articulo)
            {
                string sql = "INSERT INTO Articulo (Nombre, Marca, Stock, Talla, Seccion, Descuento) " +
                             "VALUES (@nombre, @marca, @stock, @talla, @seccion, @descuento)";
                Db.Ejecutar(sql,
                    new SQLiteParameter("@nombre", articulo.Nombre),
                    new SQLiteParameter("@marca", articulo.Marca),
                    new SQLiteParameter("@stock", articulo.Stock),
                    new SQLiteParameter("@talla", articulo.Talla),
                    new SQLiteParameter("@seccion", articulo.Seccion),
                    new SQLiteParameter("@descuento", articulo.Descuento));
            }

            public static void Eliminar(int idArticulo)
            {
                string sql = "DELETE FROM Articulo WHERE Id=@Id";
                Db.Ejecutar(sql, new SQLiteParameter("@Id", idArticulo));
            }

            public static List<Articulo> ObtenerTodos()
            {
                DataTable tabla = Db.Consultar("SELECT * FROM Articulo ORDER BY Nombre");
                List<Articulo> lista = new List<Articulo>();
                foreach (DataRow fila in tabla.Rows)
                {
                    lista.Add(DesdeFila(fila));
                }
                return lista;
            }

            private static Articulo DesdeFila(DataRow fila)
            {
                return new Articulo
                {
                    Id = Convert.ToInt32(fila["Id"]),
                    Nombre = fila["Nombre"].ToString(),
                    Marca = fila["Marca"].ToString(),
                    Stock = Convert.ToInt32(fila["Stock"]),
                    Talla = fila["Talla"].ToString(),
                    Seccion = fila["Seccion"].ToString(),
                    Descuento = Convert.ToInt32(fila["Descuento"])
                };
            }
        }
    }

}
