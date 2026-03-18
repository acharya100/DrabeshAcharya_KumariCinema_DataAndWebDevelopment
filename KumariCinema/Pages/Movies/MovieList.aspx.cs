using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Movies
{
    public partial class MovieList : Page
    {
        protected GridView gvMovies;
        protected Label lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindMovies();
        }

        private void BindMovies()
        {
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery(
                    "SELECT MOVIE_ID, TITLE, GENRE, LANGUAGE, DURATION, RELEASE_DATE FROM MOVIE_3 ORDER BY MOVIE_ID ASC");
                gvMovies.DataSource = dt;
                gvMovies.DataBind();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message); }
        }

        protected void gvMovies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteMovie")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    OracleHelper.ExecuteNonQuery("DELETE FROM MOVIE_3 WHERE MOVIE_ID = :id",
                        new Oracle.ManagedDataAccess.Client.OracleParameter(":id", id));
                    ShowMsg("Movie deleted successfully.", true);
                    BindMovies();
                }
                catch (Exception ex) { ShowMsg("Delete failed: " + ex.Message); }
            }
        }

        private void ShowMsg(string msg, bool ok = false)
        {
            lblMsg.Visible = true;
            lblMsg.Text = msg;
            lblMsg.CssClass = ok ? "msg-ok" : "err-msg";
        }
    }
}
