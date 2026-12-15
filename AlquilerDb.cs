using System.Data;
using System.Data.SQLite;

namespace AlquilerBicicletas;

public class AlquilerDb
{
    public static void Insertar(Alquiler alquiler)
    {
        string sql = "INSERT INTO Alquiler (Nombre, Apellidos, Edad, Tipo, MetodoPago, Kilometros) " +
                     "VALUES (@nombre, @apellidos, @edad, @tipo, @metodoPago, @kilometros)";
        Db.Ejecutar(sql,
            new SQLiteParameter("@nombre", alquiler.Nombre),
            new SQLiteParameter("@apellidos", alquiler.Apellidos),
            new SQLiteParameter("@edad", alquiler.Edad),
            new SQLiteParameter("@tipo", alquiler.Tipo),
            new SQLiteParameter("@metodoPago", alquiler.MetodoPago),
            new SQLiteParameter("@kilometros", alquiler.Kilometros));
    }

    public static void Actualizar(Alquiler alquiler)
    {
        string sql = "UPDATE Alquiler " +
                     "SET Nombre = @nombre, Apellidos = @apellidos, Edad = @edad, Tipo = @tipo, " +
                     "MetodoPago = @metodoPago, Kilometros = @kilometros WHERE Id = @id";
        Db.Ejecutar(sql,
            new SQLiteParameter("@nombre", alquiler.Nombre),
            new SQLiteParameter("@apellidos", alquiler.Apellidos),
            new SQLiteParameter("@edad", alquiler.Edad),
            new SQLiteParameter("@tipo", alquiler.Tipo),
            new SQLiteParameter("@metodoPago", alquiler.MetodoPago),
            new SQLiteParameter("@kilometros", alquiler.Kilometros),
            new SQLiteParameter("@id", alquiler.Id));
    }

    public static void Eliminar(int idAlquiler)
    {
        string sql = "DELETE FROM Alquiler WHERE Id = @id";
        Db.Ejecutar(sql, new SQLiteParameter("@id", idAlquiler));
    }

    public static List<Alquiler> ObtenerTodos()
    {
        DataTable tabla = Db.Consultar("SELECT * FROM Alquiler ORDER BY Nombre");
        return ConvertirALista(tabla);
    }

    public static List<Alquiler> ObtenerPorTipo(string tipo)
    {
        DataTable tabla = Db.Consultar(
            "SELECT * FROM Alquiler WHERE Tipo = @tipo ORDER BY Nombre",
            new SQLiteParameter("@tipo", tipo));
        return ConvertirALista(tabla);
    }

    private static List<Alquiler> ConvertirALista(DataTable tabla)
    {
        List<Alquiler> lista = new List<Alquiler>();
        foreach (DataRow fila in tabla.Rows)
        {
            lista.Add(DesdeFila(fila));
        }
        return lista;
    }

    private static Alquiler DesdeFila(DataRow fila)
    {
        return new Alquiler
        {
            Id = Convert.ToInt32(fila["Id"]),   // SQLite devuelve long (Int64)
            Nombre = fila["Nombre"].ToString() ?? "",
            Apellidos = fila["Apellidos"].ToString() ?? "",
            Edad = Convert.ToInt32(fila["Edad"]),
            Tipo = fila["Tipo"].ToString() ?? "",
            MetodoPago = fila["MetodoPago"].ToString() ?? "",
            Kilometros = Convert.ToInt32(fila["Kilometros"])
        };
    }
}
