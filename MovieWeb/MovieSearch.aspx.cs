using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Runtime.Remoting.Proxies;
using System.IO;

namespace MovieWeb
{
    public partial class MovieSearch : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int releaseYear = 0;
            int.TryParse(txtReleaseYear.Text, out releaseYear);
            MovieClass movieClass = new MovieClass()
            {
                Title = TxtTitle.Text,
                ReleaseYear = releaseYear, 
                Language = txtLanguage.Text
            };
            MovieDB db = new MovieDB();
            db.SearchMovie(movieClass);
            string searchQuery = "Select * From dbo.Movies";
            //if(!string.IsNullOrEmpty(TxtTitle.Text))
            //{
            //    searchQuery += " WHERE Title = '" + TxtTitle.Text +"'";
            //}
            //if(!string.IsNullOrEmpty(txtReleaseYear.Text))
            //{
            //    searchQuery += " WHERE ReleaseYear = '" + txtReleaseYear.Text +"'";
            //}
            //if(!string.IsNullOrEmpty(txtLanguage.Text))
            //{
            //    searchQuery += " WHERE [Language] = '" + txtLanguage.Text +"'";
            //}

            if (string.IsNullOrEmpty(TxtTitle.Text) && string.IsNullOrEmpty(txtReleaseYear.Text) && string.IsNullOrEmpty(txtLanguage.Text))
            {
                lblMessage.Text = "Please enter at least one field to search.";
                return;
            }

            searchQuery += " Where ";
            bool isFirstCondition = true;

            if (!string.IsNullOrEmpty(TxtTitle.Text))
            {
                searchQuery += " Title = '" + TxtTitle.Text + "'";
                isFirstCondition = false;
            }

            if (!string.IsNullOrEmpty(txtReleaseYear.Text))
            {
                if (!isFirstCondition)
                {
                    searchQuery += " AND ";
                }
                searchQuery += " ReleaseYear = '" + txtReleaseYear.Text + "'";
                isFirstCondition = false;
            }

            if (!string.IsNullOrEmpty(txtLanguage.Text))
            {
                if (!isFirstCondition)
                {
                    searchQuery += " AND ";
                }
                searchQuery += " [Language] LIKE '%" + txtLanguage.Text + "%'";
            }

            string connectionString = "Server=DESKTOP-JH2LFHC\\SQLEXPRESS;Database=Moviedb;Trusted_Connection=True;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandText = searchQuery;
            sqlCommand.CommandType = System.Data.CommandType.Text;
            sqlCommand.Connection = sqlConnection;

            DataSet dataSet = new DataSet();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            sqlDataAdapter.Fill(dataSet);
            gvSearchMovie.DataSource = dataSet;
            gvSearchMovie.DataBind();
            sqlConnection.Close();
        }
    }
}