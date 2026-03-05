using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace MovieWeb
{
    public partial class MoviePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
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
                lblMessage.Text = "Please Select Rating";
                return;
            }
            MovieClass movieClass = new MovieClass()
            {
                Title = txtMovie.Text,
                Director = txtDirector.Text,
                LeadActor = txtLeadActor.Text,
                LeadActress = txtLeadActress.Text,
                ReleaseYear = int.Parse(txtReleaseYear.Text),
                Language = ddlLanguage.Text,
                Country = txtCountry.Text,
                RatingCategory = (RatingValue == 1) ? RatingCategory.General : RatingCategory.Restricted
            };
           MovieDB movieDB = new MovieDB();
           movieDB.InsertMovie(movieClass);

            lblMessage.Text = "Record added successfully!"; 
            txtMovie.Text = string.Empty;
            txtDirector.Text = string.Empty;
            txtLeadActor.Text = string.Empty;
            txtLeadActress.Text = string.Empty;
            txtReleaseYear.Text = string.Empty;
            ddlLanguage.SelectedIndex = -1;
            txtCountry.Text = string.Empty;

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            txtMovie.Text = string.Empty;
            txtDirector.Text = string.Empty;
            txtLeadActor.Text = string.Empty;
            txtLeadActress.Text = string.Empty;
            txtReleaseYear.Text = string.Empty;
            ddlLanguage.SelectedIndex = -1;
            rdbGeneral.Checked = false;
            rdbRestricted.Checked = false;
            txtCountry.Text = string.Empty;
        }

      
    }
}