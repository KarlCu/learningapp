using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace learningapp.Pages;

public class IndexModel : PageModel
{
    public IList<Course> Courses = new List<Course>();

    private readonly ILogger<IndexModel> _logger;

    private IConfiguration _configuration;

    public IndexModel(ILogger<IndexModel> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public void OnGet()
    {
        string connectionString = _configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING")!;
        var sqlConnection = new SqlConnection(connectionString);
        sqlConnection.Open();

        var sqlCommnd = new SqlCommand("SELECT CourseId, CourseName, Rating FROM Course;"
            , sqlConnection);
        using (SqlDataReader sqlDataReader = sqlCommnd.ExecuteReader())
        {
            while (sqlDataReader.Read())
            {
                Courses.Add(new Course()
                {
                    CourseId = Int32.Parse(sqlDataReader["CourseId"].ToString()),
                    CourseName = sqlDataReader["CourseName"].ToString(),
                    Rating = Decimal.Parse(sqlDataReader["Rating"].ToString())
                });
            }
        }
    }
}
