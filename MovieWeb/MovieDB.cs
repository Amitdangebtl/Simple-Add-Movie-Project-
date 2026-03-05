using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


namespace MovieWeb
{
    public class MovieDB
    {
        string connectionString = "Server=DESKTOP-JH2LFHC\\SQLEXPRESS;Database=Moviedb;Trusted_Connection=True;";
        public void InsertMovie(MovieClass movieClass)
        {
           
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand();
            //sqlCommand.CommandText = "INSERT INTO [dbo].[Movies] ([Title], [Director], [LeadActor], [LeadActress], [ReleaseYear], [Language]) " +
            //             "VALUES ('" + movieClass.Title + "','" + movieClass.Director + "','" + movieClass.LeadActor + "','" + movieClass.LeadActress +
            //             "','" + movieClass.ReleaseYear + "','" + movieClass.Language + "')";

            sqlCommand.CommandText = "INSERT INTO [dbo].[Movies] ([Title], [Director], [LeadActor], [LeadActress], [ReleaseYear], [Language], [Country], [RatingCategory]) " +
                         "VALUES (@Title, @Director, @LeadActor, @LeadActress, @ReleaseYear, @Language, @Country, @RatingCategory)";

            sqlCommand.Parameters.AddWithValue("@Title", movieClass.Title);
            sqlCommand.Parameters.AddWithValue("@Director", movieClass.Director);
            sqlCommand.Parameters.AddWithValue("@LeadActor", movieClass.LeadActor);
            sqlCommand.Parameters.AddWithValue("@LeadActress", movieClass.LeadActress);
            sqlCommand.Parameters.AddWithValue("@ReleaseYear", movieClass.ReleaseYear);
            sqlCommand.Parameters.AddWithValue("@Language", movieClass.Language);
            sqlCommand.Parameters.AddWithValue("@Country", movieClass.Country);
            sqlCommand.Parameters.AddWithValue("@RatingCategory", movieClass.RatingCategory);



            sqlCommand.Connection = sqlConnection;
            sqlCommand.CommandType = System.Data.CommandType.Text;
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }

        public void UpdateMovie(MovieClass movieClass)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.Connection = sqlConnection;
                    sqlCommand.CommandText = "UPDATE Movies SET [Language] = @Language, [Director] = @Director, [Country] = @Country, [RatingCategory] = @RatingCategory WHERE Id = @movieId";

                    sqlCommand.Parameters.AddWithValue("@Language", movieClass.Language);
                    sqlCommand.Parameters.AddWithValue("@Director", movieClass.Director);
                    sqlCommand.Parameters.AddWithValue("@Country", movieClass.Country);
                    sqlCommand.Parameters.AddWithValue("@RatingCategory", movieClass.RatingCategory);
                    sqlCommand.Parameters.AddWithValue("@movieId", movieClass.Id);

                    sqlCommand.CommandType = System.Data.CommandType.Text;
                    sqlCommand.ExecuteNonQuery();
                }
            }
        }



        public void DeleteMovie(int movieId)
        {

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                //sqlCommand.CommandText = "Delete from Movies Where id = " + movieId;

                sqlCommand.CommandText = "DELETE FROM Movies WHERE Id = @Id";
                sqlCommand.Parameters.AddWithValue("@Id", movieId);

                sqlCommand.Connection = sqlConnection;
                sqlCommand.CommandType = System.Data.CommandType.Text;
                sqlCommand.ExecuteNonQuery();
            }
            
        }

        public DataSet GetMovies()
        {

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandText = "select * from dbo.Movies";

                sqlCommand.CommandType = System.Data.CommandType.Text;
                sqlCommand.Connection = sqlConnection;

                DataSet dataSet = new DataSet();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(dataSet);
                
                return dataSet;
            }
        }
        public DataSet GetMovie( int movieId)
        {
            
            using(SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand();
                //sqlCommand.CommandText = "SELECT * FROM dbo.Movies WHERE Id = " + movieId;
                sqlCommand.CommandText = "SELECT * FROM dbo.Movies WHERE Id = @Id";
                sqlCommand.Parameters.AddWithValue("@Id", movieId);


                sqlCommand.CommandType = System.Data.CommandType.Text;
                sqlCommand.Connection = sqlConnection;

                DataSet dataSet = new DataSet();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(dataSet);
                
                return dataSet;
            }
        }

        public DataSet SearchMovie(MovieClass movieClass)
        {
            DataSet dataSet = new DataSet();
            string searchQuery = "Select * From dbo.Movies";

            if (string.IsNullOrEmpty(movieClass.Title) && movieClass.ReleaseYear > 0 && string.IsNullOrEmpty(movieClass.Language))
            {
                return dataSet;
            }
            else
            {
                searchQuery += " Where ";
                bool isFirstCondition = true;

                if (!string.IsNullOrEmpty(movieClass.Title))
                {
                    searchQuery += " Title = '" + movieClass.Title + "'";
                    isFirstCondition = false;
                }

                if (movieClass.ReleaseYear > 0)
                {
                    if (!isFirstCondition)
                    {
                        searchQuery += " AND ";
                    }
                    searchQuery += " ReleaseYear = '" + movieClass.ReleaseYear + "'";
                    isFirstCondition = false;
                }

                if (!string.IsNullOrEmpty(movieClass.Language))
                {
                    if (!isFirstCondition)
                    {
                        searchQuery += " AND ";
                    }
                    searchQuery += " [Language] LIKE '%" + movieClass.Language + "%'";
                }


                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = searchQuery;
                    sqlCommand.CommandType = System.Data.CommandType.Text;
                    sqlCommand.Connection = sqlConnection;

                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                    sqlDataAdapter.Fill(dataSet);
                    
                    return dataSet;
                }
            }
        }
    }
}