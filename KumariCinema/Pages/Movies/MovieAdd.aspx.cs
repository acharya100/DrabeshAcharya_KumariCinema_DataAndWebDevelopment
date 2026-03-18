using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Movies
{
    public partial class MovieAdd : Page
    {
        protected TextBox     txtTitle;
        protected TextBox     txtDuration;
        protected TextBox     txtReleaseDate;
        protected DropDownList ddlGenre;
        protected DropDownList ddlLanguage;
        protected Label       lblMsg;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDuration.Text) ||
                string.IsNullOrWhiteSpace(txtReleaseDate.Text) ||
                string.IsNullOrWhiteSpace(ddlGenre.SelectedValue) ||
                string.IsNullOrWhiteSpace(ddlLanguage.SelectedValue))
            {
                ShowMsg("Please fill in all required fields.", false);
                return;
            }

            try
            {
                // Get the next Movie_ID from the DB
                object maxId = OracleHelper.ExecuteScalar("SELECT NVL(MAX(MOVIE_ID), 0) + 1 FROM MOVIE_3");
                int newId = Convert.ToInt32(maxId);

                DateTime releaseDate = DateTime.Parse(txtReleaseDate.Text);

                string sql = @"INSERT INTO MOVIE_3 (MOVIE_ID, TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE) 
                               VALUES (:id, :title, :dur, :lang, :genre, :rdate)";

                OracleHelper.ExecuteNonQuery(sql,
                    new OracleParameter(":id",    newId),
                    new OracleParameter(":title", txtTitle.Text.Trim()),
                    new OracleParameter(":dur",   int.Parse(txtDuration.Text)),
                    new OracleParameter(":lang",  ddlLanguage.SelectedValue),
                    new OracleParameter(":genre", ddlGenre.SelectedValue),
                    new OracleParameter(":rdate", releaseDate));

                ShowMsg("Movie '" + txtTitle.Text + "' registered successfully! (ID: " + newId + ")", true);
                // Clear the form
                txtTitle.Text = txtDuration.Text = txtReleaseDate.Text = "";
                ddlGenre.SelectedIndex = ddlLanguage.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowMsg("Error saving movie: " + ex.Message, false);
            }
        }

        private void ShowMsg(string msg, bool success)
        {
            lblMsg.Visible = true;
            lblMsg.Text = msg;
            lblMsg.CssClass = success ? "msg-ok" : "msg-err";
        }
    }
}
