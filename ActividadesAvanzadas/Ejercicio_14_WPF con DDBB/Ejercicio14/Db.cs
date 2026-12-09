using System.Data;
using System.Data.SQLite;

namespace Ejercicio14
{
    public class Db
    {
        private const string cadenaConexion = "Data Source=tienda_ropa.db";

        public static SQLiteConnection Abrir()
        {
            SQLiteConnection con = new SQLiteConnection(cadenaConexion);
            con.Open();
            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", con))
            {
                cmd.ExecuteNonQuery();
            }
            return con;
        }

        public static void Inicializar()
        {
            using (SQLiteConnection con = Abrir())
            {
                string tablas = @"
                CREATE TABLE IF NOT EXISTS Articulo (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre      TEXT NOT NULL,
                    Marca       TEXT NOT NULL,
                    Stock       INTEGER NOT NULL,
                    Talla       TEXT NOT NULL,
                    Seccion     TEXT NOT NULL,
                    Descuento   INTEGER NOT NULL
                );";
                new SQLiteCommand(tablas, con).ExecuteNonQuery();
            }
        }

        public static int Ejecutar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Consultar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                var da = new SQLiteDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }
    }
}
