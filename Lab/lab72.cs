namespace ConsoleApp1.Lab;
using System;
using System.Data;
using MySql.Data.MySqlClient;
public class AdoDatabase
{
    private const string User = "root";
    private const string Password = "";
    private const string Database = "products";
    private const string TableName = "Products";
    private const string Server = "localhost";

    private static readonly string ConnectionString = $"Server={Server};Database={Database};Uid={User}; Pwd={Password}; ";
    public static void AllOperations()
    {
        EnsureTableExists();
        CreateProduct("Keyboard", 1500.00m, 150);
        CreateProduct("Mouse", 750.00m, 200);
        CreateProduct("Headphone", 5000.00m, 50);
        CreateProduct("Pendrive", 500.00m, 20);
        UpdateProduct(4, "Pendrive", 500.00m, 120);
        DeleteProduct(2);
        ViewProducts();
    }
    private static void EnsureTableExists()
    {
        using MySqlConnection conn = new(ConnectionString);

        const string query = $@"CREATE TABLE IF NOT EXISTS {TableName} (
            Product_id INT AUTO_INCREMENT PRIMARY KEY,
            Name VARCHAR(100),
            Price DECIMAL(10, 2),
            Stock INT
        );";
        using MySqlCommand cmd = new MySqlCommand(query, conn);
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Table verified");
        }
        catch (MySqlException e)
        {
            Console.WriteLine("An error occured while ensuring table exists:" + e.Message);
        }
    }
    private static void CreateProduct(string name, decimal price, int stock)
    {
        using MySqlConnection conn = new(ConnectionString);
        const string query = $"INSERT INTO {TableName} (Name, Price, Stock) VALUES (@Name, @Price, @Stock);";
        using MySqlCommand cmd = new MySqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@Price", price);
        cmd.Parameters.AddWithValue("@Stock", stock);

        try
        {
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result > 0 ? "Product created successfully" : "Product creation failed");
        }
        catch (MySqlException e)
        {
            Console.WriteLine("An error occured while creating product:" + e.Message);
        }
    }
    // Disconnected Architecture
    public static void ViewProducts()
    {
        using MySqlConnection conn = new(ConnectionString);
        const string query = $"SELECT * from {TableName};";
        try
        {
            conn.Open();
            MySqlDataAdapter adapter = new(query, conn);
            DataTable dataTable = new();
            adapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                Console.WriteLine("Id\tName\t\tPrice\t\tStock");
                Console.WriteLine("-----------------------------------------");
                foreach (DataRow row in dataTable.Rows)
                {
                    Console.WriteLine($"{row["Product_id"]}\t{row["Name"]}\t{row["Price"]}\t\t{row["Stock"]}");
                }
            }
        } catch (MySqlException ex) {
            Console.WriteLine("An error occurred while viewing products: " + ex.Message);
        }
    }
    private static void UpdateProduct(int id, string name, decimal price, int stock) {
        using MySqlConnection conn = new(ConnectionString);
        const string query = $"UPDATE {TableName} SET Name = @Name, Price = @Price, Stock = @Stock WHERE product_id = @Id;";
        using MySqlCommand cmd = new MySqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@Price", price);
        cmd.Parameters.AddWithValue("@Stock", stock);
        try {
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result > 0 ? "Product updated successfully." : "No product found with the given Id.");
        } catch (MySqlException ex) {
            Console.WriteLine("An error occurred while updating product: " + ex.Message);
        }
    }
    private static void DeleteProduct(int id) {
        using MySqlConnection conn = new(ConnectionString);
        const string query = $"DELETE FROM {TableName} WHERE Product_id = @Id;";

        using MySqlCommand cmd = new(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        try {
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            Console.WriteLine(result > 0 ? "Product deleted successfully." : "No product found with the given Id.");
        } catch (MySqlException ex) {
            Console.WriteLine("An error occurred while deleting product: " + ex.Message);
        }
    }
}

