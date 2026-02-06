using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔹 Enable Swagger middleware
app.UseSwagger();
app.UseSwaggerUI();

// 🔹 ADO.NET connection string
string connectionString =
    "Server=.;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;";

// 🔹 API endpoint to demonstrate DataAdapter task
app.MapGet("/students", () =>
{
    SqlDataAdapter adapter =
        new SqlDataAdapter("SELECT * FROM Students", connectionString);

    DataSet ds = new DataSet();
    adapter.Fill(ds, "Students");

    // Modify data inside DataSet
    if (ds.Tables["Students"].Rows.Count > 0)
    {
        ds.Tables["Students"].Rows[0]["Age"] = 25;
    }

    // Push changes back to database
    SqlCommandBuilder builderCmd = new SqlCommandBuilder(adapter);
    adapter.Update(ds, "Students");

    // Filter using DataView
    DataView dv = new DataView(ds.Tables["Students"]);
    dv.RowFilter = "Age > 20";

    // Convert result to simple list for Swagger display
    var result = new List<object>();
    foreach (DataRowView row in dv)
    {
        result.Add(new
        {
            StudentID = row["StudentID"],
            FirstName = row["FirstName"],
            LastName = row["LastName"],
            Age = row["Age"]
        });
    }

    return result;
});

app.Run();
