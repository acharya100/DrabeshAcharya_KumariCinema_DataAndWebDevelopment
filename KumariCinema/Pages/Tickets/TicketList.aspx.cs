using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Tickets
{
    public partial class TicketList : Page
    {
        protected GridView gvTickets;
        protected Label    lblMsg;

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) Bind(); }

        private void Bind()
        {
            try
            {
                string sql = @"
                    SELECT t.TICKET_ID, m.TITLE AS MOVIE, se.SEAT_NUMBER, se.SEAT_TYPE,
                           t.FINAL_PRICE AS PRICE_NPR, t.ISSUE_DATE
                    FROM TICKET_3 t
                    JOIN SHOWTIME_3 s ON t.SHOW_ID = s.SHOW_ID
                    JOIN MOVIE_3 m    ON s.MOVIE_ID = m.MOVIE_ID
                    JOIN SEAT_3 se   ON t.SEAT_ID   = se.SEAT_ID
                    ORDER BY t.TICKET_ID ASC";
                DataTable dt = OracleHelper.ExecuteQuery(sql);
                gvTickets.DataSource = dt; gvTickets.DataBind();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTicket")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    // Delete from junction table first, then the ticket
                    OracleHelper.ExecuteNonQuery("DELETE FROM BOOKING_TICKET_3 WHERE TICKET_ID=:id",
                        new Oracle.ManagedDataAccess.Client.OracleParameter(":id", id));
                    OracleHelper.ExecuteNonQuery("DELETE FROM TICKET_3 WHERE TICKET_ID=:id",
                        new Oracle.ManagedDataAccess.Client.OracleParameter(":id", id));
                    ShowMsg("Ticket deleted.", true); Bind();
                }
                catch (Exception ex) { ShowMsg("Delete failed: " + ex.Message, false); }
            }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "err-msg"; }
    }
}
