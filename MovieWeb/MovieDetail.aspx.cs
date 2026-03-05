using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MovieWeb
{
    public partial class MovieDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //int movieId = int.Parse(Request.QueryString["movieId"]);
            //string mode = Request.QueryString["mode"];
            int movieId = Convert.ToInt32(Session["movieId"]);
            string mode = Convert.ToString(Session["mode"]);
            if (!IsPostBack)
            {
                DataSet dataset = new DataSet();
                MovieDB db = new MovieDB();
                dataset = db.GetMovie(movieId);
                ViewState["movie"] = dataset;
                
                if (mode == "view")
                {
                    dvMovieDetail.DataSource = dataset;
                    dvMovieDetail.DataBind();

                    pnlMovieDetail.Visible = true;
                    pnlMovieEdit.Visible = false;
                    btnSave.Visible = false;
                }
                else if (mode == "edit")
                {
                    txtMovie.Text = dataset.Tables[0].Rows[0]["Title"].ToString();
                    txtDirector.Text = dataset.Tables[0].Rows[0]["Director"].ToString();
                    txtLeadActor.Text = dataset.Tables[0].Rows[0]["LeadActor"].ToString();
                    txtLeadActress.Text = dataset.Tables[0].Rows[0]["LeadActress"].ToString();
                    txtReleaseYear.Text = dataset.Tables[0].Rows[0]["ReleaseYear"].ToString();
                    ddlLanguage.Items.IndexOf(ddlLanguage.Items.FindByValue(dataset.Tables[0].Rows[0]["Language"].ToString()));
                    rdbGeneral.Checked = dataset.Tables[0].Rows[0]["RatingCategory"].ToString() == "1";
                    rdbRestricted.Checked = dataset.Tables[0].Rows[0]["RatingCategory"].ToString() == "2";

                    txtCountry.Text = dataset.Tables[0].Rows[0]["Country"].ToString();

                    txtMovie.Enabled = false;
                    txtReleaseYear.Enabled = false;
                    ddlLanguage.Enabled = false;
                    
                    pnlMovieDetail.Visible = false;
                    pnlMovieEdit.Visible = true;
                }
                else
                {
                    pnlMovieDetail.Visible = false;
                    pnlMovieEdit.Visible = false;
                }


                
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            MovieClass movieClass = new MovieClass();
            int movieId = Convert.ToInt32(Session["movieId"]);// movieClass.Id = int.Parse(Request.QueryString["movieId"]);
            movieClass.Language = ddlLanguage.Text;
            movieClass.Director = txtDirector.Text;
            int RatingValue = 0;
            if (rdbGeneral.Checked)
            {
                RatingValue = (int)RatingCategory.General;
            }
            else if (rdbRestricted.Checked)
            {
                RatingValue = (int)RatingCategory.Restricted;
            }
            else
            {
                RatingValue = 0;
                DataSet dataset = (DataSet)ViewState["movie"];
                RatingValue = Convert.ToInt32(dataset.Tables[0].Rows[0]["RatingCategory"]);

            }
            movieClass.RatingCategory = (RatingValue == 1) ? RatingCategory.General : RatingCategory.Restricted;
            movieClass.Country = txtCountry.Text;

            MovieDB db = new MovieDB();
            db.UpdateMovie(movieClass);

            Session["movieId"] = null;
            Session["movieId"] = null;
            ViewState["movie"] = null;

            Response.Redirect("MovieList.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session["movieId"] = null;
            Session["movieId"] = null;
            ViewState["movie"] = null;
            Response.Redirect("MovieList.aspx");
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            DataSet dataset = (DataSet)ViewState["movie"];

            txtMovie.Text = dataset.Tables[0].Rows[0]["Title"].ToString();
            txtDirector.Text = dataset.Tables[0].Rows[0]["Director"].ToString();
            txtLeadActor.Text = dataset.Tables[0].Rows[0]["LeadActor"].ToString();
            txtLeadActress.Text = dataset.Tables[0].Rows[0]["LeadActress"].ToString();
            txtReleaseYear.Text = dataset.Tables[0].Rows[0]["ReleaseYear"].ToString();
            ddlLanguage.Items.IndexOf(ddlLanguage.Items.FindByValue(dataset.Tables[0].Rows[0]["Language"].ToString()));
            rdbGeneral.Checked = (dataset.Tables[0].Rows[0]["RatingCategory"].ToString() == "1") ? true : false;
            rdbRestricted.Checked = (dataset.Tables[0].Rows[0]["RatingCategory"].ToString() == "2") ? true : false;
            txtCountry.Text = dataset.Tables[0].Rows[0]["Country"].ToString();

        }
    }
}