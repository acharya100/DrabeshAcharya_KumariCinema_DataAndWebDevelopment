using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Shows
{
    public partial class ShowList : Page
    {
        protected GridView gvShows;
        protected Label    lblMsg;

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) Bind(); }

        private void Bind()
        {
            try
            {
                string sql = @"
                    SELECT s.SHOW_ID, m.TITLE AS MOVIE, h.HALL_NUMBER, 
                           s.SHOW_DATE, s.SHOW_TIME, s.BASE_PRICE, p.POLICY_TYPE
                    FROM SHOWTIME_3 s
                    JOIN MOVIE_3 m          ON s.MOVIE_ID          = m.MOVIE_ID
                    JOIN HALL_3 h           ON s.HALL_ID           = h.HALL_ID
                    JOIN PRICING_POLICY_3 p ON s.PRICING_POLICY_ID = p.PRICING_POLICY_ID
                    ORDER BY s.SHOW_DATE, s.SHOW_ID";
                DataTable dt = OracleHelper.ExecuteQuery(sql);
                gvShows.DataSource = dt; gvShows.DataBind();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        protected void gvShows_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteShow")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    OracleHelper.ExecuteNonQuery("DELETE FROM SHOWTIME_3 WHERE SHOW_ID=:id",
                        new Oracle.ManagedDataAccess.Client.OracleParameter(":id", id));
                    ShowMsg("Showtime deleted.", true); Bind();
                }
                catch (Exception ex) { ShowMsg("Delete failed (may have linked tickets): " + ex.Message, false); }
            }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "err-msg"; }
    }
}
