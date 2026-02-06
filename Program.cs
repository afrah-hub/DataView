using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        // Connection string - adjust as needed for your SQL Server instance
        string connectionString = @"Server=localhost;Database=studentsql;Trusted_Connection=True;";

        // Create a DataSet
        DataSet dataSet = new DataSet();

        // Create SqlDataAdapter
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // SQL query to select from students table
            string selectQuery = "SELECT * FROM students";

            SqlDataAdapter dataAdapter = new SqlDataAdapter(selectQuery, connection);

            // Generate Insert, Update, Delete commands
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

            // Fill the DataSet
            dataAdapter.Fill(dataSet, "students");

            Console.WriteLine("Data populated from students table:");
            foreach (DataRow row in dataSet.Tables["students"].Rows)
            {
                Console.WriteLine($"ID: {row["id"]}, Name: {row["name"]}, Age: {row["age"]}");
            }

            // Modify data in the DataSet - change age for first student
            if (dataSet.Tables["students"].Rows.Count > 0)
            {
                DataRow firstRow = dataSet.Tables["students"].Rows[0];
                int currentAge = (int)firstRow["age"];
                firstRow["age"] = currentAge + 1; // Increase age by 1
                Console.WriteLine($"\nModified age for student ID {firstRow["id"]} from {currentAge} to {firstRow["age"]}");
            }

            // Update the database with changes
            dataAdapter.Update(dataSet, "students");
            Console.WriteLine("Changes updated to database.");

            // Create DataView and filter by specific age (e.g., age = 20)
            DataView dataView = new DataView(dataSet.Tables["students"]);
            dataView.RowFilter = "age = 20"; // Filter for age 20

            Console.WriteLine("\nFiltered data (age = 20):");
            foreach (DataRowView rowView in dataView)
            {
                Console.WriteLine($"ID: {rowView["id"]}, Name: {rowView["name"]}, Age: {rowView["age"]}");
            }
        }
    }
}
