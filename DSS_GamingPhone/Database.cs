using System.Data.SqlClient;

class Database
{
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(
            @"Data Source=LAPTOP-G3EK34HT\SQLEXPRESS;
              Initial Catalog=DSS_GamingPhone;
              Integrated Security=True"
        );
    }
}