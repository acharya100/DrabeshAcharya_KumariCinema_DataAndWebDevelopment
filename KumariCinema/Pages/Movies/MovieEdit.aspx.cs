using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Movies
{
    public partial class MovieEdit : Page
    {
        protected TextBox      txtTitle, txtDuration, txtReleaseDate;
        protected DropDownList ddlGenre, ddlLanguage;
        protected Label        lblMsg;

        private int MovieId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadMovie();
        }

        private void LoadMovie()
        {
            if (MovieId == 0) { Response.Redirect("MovieList.aspx"); return; }
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery(
                    "SELECT * FROM MOVIE_3 WHERE MOVIE_ID = :id",
                    new OracleParameter(":id", MovieId));
                if (dt.Rows.Count == 0) { Response.Redirect("MovieList.aspx"); return; }
                DataRow r = dt.Rows[0];
                txtTitle.Text             = r["TITLE"].ToString();
                txtDuration.Text          = r["DURATION"].ToString();
                ddlGenre.SelectedValue    = r["GENRE"].ToString();
                ddlLanguage.SelectedValue = r["LANGUAGE"].ToString();
                if (r["RELEASE_DATE"] != DBNull.Value)
                    txtReleaseDate.Text = Convert.ToDateTime(r["RELEASE_DATE"]).ToString("yyyy-MM-dd");
            }
            catch (Exception ex) { ShowMsg("Error loading: " + ex.Message, false); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"UPDATE MOVIE_3 SET TITLE=:t, GENRE=:g, LANGUAGE=:l, 
                               DURATION=:d, RELEASE_DATE=:rd WHERE MOVIE_ID=:id";
                OracleHelper.ExecuteNonQuery(sql,
                    new OracleParameter(":t",  txtTitle.Text.Trim()),
                    new OracleParameter(":g",  ddlGenre.SelectedValue),
                    new OracleParameter(":l",  ddlLanguage.SelectedValue),
                    new OracleParameter(":d",  int.Parse(txtDuration.Text)),
                    new OracleParameter(":rd", DateTime.Parse(txtReleaseDate.Text)),
                    new OracleParameter(":id", MovieId));
                ShowMsg("Movie updated successfully!", true);
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok)
        {
            lblMsg.Visible = true;
            lblMsg.Text    = msg;
            lblMsg.CssClass = ok ? "msg-ok" : "msg-err";
        }
    }
}
