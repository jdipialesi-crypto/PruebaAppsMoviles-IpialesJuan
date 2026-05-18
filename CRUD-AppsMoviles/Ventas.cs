using Microsoft.Data.Sqlite;
using Dapper;

namespace CRUD_AppsMoviles
{
    public class Ventas : IDisposable
    {
        private readonly SqliteConnection _connection;

        public Ventas()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "ventas.db");
            var connectionString = $"Data Source={dbPath}";
            _connection = new SqliteConnection(connectionString);
            _connection.Open();

            _connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Ventas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Producto TEXT NOT NULL,
                    Cantidad INTEGER NOT NULL,
                    PrecioUnitario REAL NOT NULL,
                    Total REAL NOT NULL,
                    Fecha TEXT NOT NULL
                )");
        }

        public Venta Create(string producto, int cantidad, decimal precioUnitario, string fecha)
        {
            decimal total = cantidad * precioUnitario;

            var venta = new Venta
            {
                Producto = producto,
                Cantidad = cantidad,
                PrecioUnitario = precioUnitario,
                Total = total,
                Fecha = fecha
            };

            var recordsAffected = _connection.Execute(
                @"INSERT INTO Ventas (Producto, Cantidad, PrecioUnitario, Total, Fecha)
                  VALUES (@Producto, @Cantidad, @PrecioUnitario, @Total, @Fecha)", venta);

            if (recordsAffected == 0)
                throw new Exception("No se pudo insertar la venta en la base de datos.");

            return venta;
        }

        public Venta? ReadById(int id)
        {
            return _connection.QueryFirstOrDefault<Venta>(
                "SELECT * FROM Ventas WHERE Id = @Id", new { Id = id });
        }

        public List<Venta> ReadAll()
        {
            return _connection.Query<Venta>("SELECT * FROM Ventas").ToList();
        }

        public void Update(int id, string producto, int cantidad, decimal precioUnitario, string fecha)
        {
            decimal total = cantidad * precioUnitario;

            var recordsAffected = _connection.Execute(
                @"UPDATE Ventas SET Producto = @Producto, Cantidad = @Cantidad,
                  PrecioUnitario = @PrecioUnitario, Total = @Total, Fecha = @Fecha
                  WHERE Id = @Id",
                new { Id = id, Producto = producto, Cantidad = cantidad, PrecioUnitario = precioUnitario, Total = total, Fecha = fecha });

            if (recordsAffected == 0)
                throw new Exception($"No se encontró la venta con Id {id} para actualizar.");
        }

        public void Delete(int id)
        {
            var recordsAffected = _connection.Execute(
                "DELETE FROM Ventas WHERE Id = @Id", new { Id = id });

            if (recordsAffected == 0)
                throw new Exception($"No se encontró la venta con Id {id} para eliminar.");
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
