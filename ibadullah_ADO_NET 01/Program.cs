using System;
using System.Data.SqlClient;

SqlConnection connection = default!;

string connectionString = "Server=.;Database=UsersDB;Trusted_Connection=True;";

SqlCommand command = new();
using (connection = new(connectionString))
{

}
