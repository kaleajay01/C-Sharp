using MySql.Data.MySqlClient;

// 1. Connection string
string connectionString =
    "Server=localhost;Database=college;User ID=root;Password=YOUR_PASSWORD;";

// 2. Create connection object
using MySqlConnection con =
    new MySqlConnection(connectionString);

// 3. Open connection
con.Open();

Console.WriteLine("Database Connected Successfully");

// 4. Write SQL query
string query = "SELECT * FROM students";

// 5. Create command object
using MySqlCommand cmd =
    new MySqlCommand(query, con);

// 6. Execute query
using MySqlDataReader reader = cmd.ExecuteReader();

// 7. Read records
while (reader.Read())
{
    Console.WriteLine(
        reader["id"] + " " +
        reader["name"] + " " +
        reader["city"]
    );
}

// 8. Close connection
reader.Close();
con.Close();

Console.WriteLine("Database Connection Closed");