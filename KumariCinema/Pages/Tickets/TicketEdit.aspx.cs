using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Tickets
{
    public partial class TicketEdit : Page
    {
        protected DropDownList ddlShow, ddlSeat;
        protected TextBox      txtPrice, txtDate;
        protected Label        lblMsg;

        private int TicketId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropDown(ddlShow,
                    @"SELECT s.SHOW_ID, m.TITLE || ' | ' || h.HALL_NUMBER || ' | ' || 
                      TO_CHAR(s.SHOW_DATE,'DD-MON-YYYY') || ' ' || s.SHOW_TIME AS DISP
                      FROM SHOWTIME_3 s JOIN MOVIE_3 m ON s.MOVIE_ID=m.MOVIE_ID
                      JOIN HALL_3 h ON s.HALL_ID=h.HALL_ID ORDER BY s.SHOW_DATE",
                    "DISP", "SHOW_ID");
                BindDropDown(ddlSeat,
                    "SELECT SEAT_ID, SEAT_NUMBER || ' (' || SEAT_TYPE || ')' AS DISP FROM SEAT_3 ORDER BY SEAT_NUMBER",
                    "DISP", "SEAT_ID");
                LoadTicket();
            }
        }

        private void BindDropDown(DropDownList ddl, string sql, string text, string val)
        {
            DataTable dt = OracleHelper.ExecuteQuery(sql);
            ddl.DataSource = dt; ddl.DataTextField = text; ddl.DataValueField = val; ddl.DataBind();
        }

        private void LoadTicket()
        {
            if (TicketId == 0) { Response.Redirect("TicketList.aspx"); return; }
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT * FROM TICKET_3 WHERE TICKET_ID=:tid",
                    new OracleParameter(":tid", TicketId));
                if (dt.Rows.Count == 0) { Response.Redirect("TicketList.aspx"); return; }
                DataRow r = dt.Rows[0];
                ddlShow.SelectedValue = r["SHOW_ID"].ToString();
                ddlSeat.SelectedValue = r["SEAT_ID"].ToString();
                txtPrice.Text         = r["FINAL_PRICE"].ToString();
                if (r["ISSUE_DATE"] != DBNull.Value)
                    txtDate.Text = Convert.ToDateTime(r["ISSUE_DATE"]).ToString("yyyy-MM-dd");
            }
            catch (Exception ex) { ShowMsg("Load error: " + ex.Message, false); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                OracleHelper.ExecuteNonQuery(@"UPDATE TICKET_3 SET SHOW_ID=:sid, SEAT_ID=:seatid, 
                    FINAL_PRICE=:price, ISSUE_DATE=:idate WHERE TICKET_ID=:tid",
                    new OracleParameter(":sid",    int.Parse(ddlShow.SelectedValue)),
                    new OracleParameter(":seatid", int.Parse(ddlSeat.SelectedValue)),
                    new OracleParameter(":price",  decimal.Parse(txtPrice.Text)),
                    new OracleParameter(":idate",  DateTime.Parse(txtDate.Text)),
                    new OracleParameter(":tid",    TicketId));
                ShowMsg("Ticket updated!", true);
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok = false)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
