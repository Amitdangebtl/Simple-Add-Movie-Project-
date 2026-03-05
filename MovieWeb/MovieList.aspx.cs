using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MovieWeb
{
    public partial class MovieList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BindMovieList();
        }

        protected void gvMovieList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int movieId = int.Parse(e.CommandArgument.ToString());
            Session["movieId"] = movieId;
            if (e.CommandName == "SelectMovie")
            {
                
                Session["mode"] = "view";
                Response.Redirect("MovieDetail.aspx");
                //Response.Redirect("MovieDetail.aspx?movieId=" + movieId +"&mode=view");
            }
            else if(e.CommandName == "EditMovie")
            {
                Session["mode"] = "edit";
                Response.Redirect("MovieDetail.aspx");
               // Response.Redirect("MovieDetail.aspx?movieId=" + movieId + "&mode=edit");
            }
            else if(e.CommandName == "DeleteMovie")
            {

               MovieDB db = new MovieDB();
                db.DeleteMovie(movieId);
               
            }
          BindMovieList();
        }

        public void BindMovieList()
        {
            MovieDB movieDB = new MovieDB();
            gvMovieList.DataSource = movieDB.GetMovies();
            gvMovieList.DataBind();
        }
    }
}