using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Theaters
{
    public partial class TheaterList : Page
    {
        protected GridView gvTheaters;
        protected Label    lblMsg;

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) Bind(); }

        private void Bind()
        {
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT THEATRE_ID, THEATRE_NAME, CITY FROM THEATRE_3 ORDER BY THEATRE_ID");
                gvTheaters.DataSource = dt; gvTheaters.DataBind();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        protected void gvTheaters_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTheater")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    OracleHelper.ExecuteNonQuery("DELETE FROM THEATRE_3 WHERE THEATRE_ID=:id",
                        new Oracle.ManagedDataAccess.Client.OracleParameter(":id", id));
                    ShowMsg("Theater deleted.", true); Bind();
                }
                catch (Exception ex) { ShowMsg("Delete failed: " + ex.Message, false); }
            }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "err-msg"; }
    }
}
