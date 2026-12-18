using MySql.Data.MySqlClient;
string connectionString ="Server=localhost;Database=college;User ID=root;Password=password;";
using MySqlConnection con = new MySqlConnection(connectionString);

con.Open();
Console.WriteLine("Database Connected Successfully");

string query = "SELECT * FROM students";
using MySqlCommand cmd = new MySqlCommand(query, con);
using MySqlDataReader reader = cmd.ExecuteReader();

while (reader.Read())
{
    Console.WriteLine(reader["id"] + " " + reader["name"] + " " + reader["city"]
    );
}
reader.Close();
con.Close();
Console.WriteLine("Database Connection Closed");