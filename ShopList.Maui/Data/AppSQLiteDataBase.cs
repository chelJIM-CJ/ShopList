using Microsoft.Data.Sqlite;
using ShopList.Maui.Data.Configuration;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSQLiteDataBase
    {
        public static async Task InitalizeDatabaseAsync()
        {
            // creando la base de datos si no existe
            using var connection = 
                new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            //creamos la tabla
            using var command = connection.CreateCommand();
            command.CommandText =
                @"CREATE TABLE IF NOT EXISTS ShopListItem (
                        Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        Nombre NVARCHAR(64) NOT NULL,
                        Cantidad INTEGER NOT NULL DEFAULT 1,
                        Comprado INTEGER NOT NULL DEFAULT 0
                    )";
            await command.ExecuteNonQueryAsync();
        }
        public static async Task<IEnumerable<ShopListItem>> GetAllAsync() 
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT * FROM ShopListItem";
            var reader = await query.ExecuteReaderAsync();

            //recuperamos los datos obtenidos de la base de datos
            var items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var shopListItem = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };
                items.Add(shopListItem);
            }
            return items;
        }
        public static async Task AddItemAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText = @"INSERT INTO ShopListItem
                                 (Nombre,Cantidad,Comprado)
                                 Values($nombre, $cantidad, $comprado)";
            query.Parameters.AddWithValue("$nombre", item.Nombre);
            query.Parameters.AddWithValue("$cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$comprado", item.Comprado);
            await query.ExecuteNonQueryAsync();
        }

    }
}
