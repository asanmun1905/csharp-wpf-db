using System.Data;
using System.Data.SQLite;

namespace AlquilerBicicletas;

public class Db
{
    private const string cadenaConexion = "Data Source=alquileres.db";

    public static SQLiteConnection Abrir()
    {
        SQLiteConnection con = new SQLiteConnection(cadenaConexion);
        con.Open();
        // En SQLite las claves ajenas vienen APAGADAS: las encendemos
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
            CREATE TABLE IF NOT EXISTS Alquiler (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre     TEXT    NOT NULL,
                Apellidos  TEXT    NOT NULL,
                Edad       INTEGER NOT NULL,
                Tipo       TEXT    NOT NULL,
                MetodoPago TEXT    NOT NULL,
                Kilometros INTEGER NOT NULL
            );";
            using (SQLiteCommand cmd = new SQLiteCommand(tablas, con))
            {
                cmd.ExecuteNonQuery();
            }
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
