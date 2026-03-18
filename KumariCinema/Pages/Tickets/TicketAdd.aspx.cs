using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Tickets
{
    public partial class TicketAdd : Page
    {
        protected DropDownList ddlShow, ddlSeat;
        protected TextBox      txtPrice, txtDate;
        protected Label        lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Show: "Movie - Hall - Date Time"
                BindDropDown(ddlShow,
                    @"SELECT s.SHOW_ID, m.TITLE || ' | ' || h.HALL_NUMBER || ' | ' || 
                      TO_CHAR(s.SHOW_DATE,'DD-MON-YYYY') || ' ' || s.SHOW_TIME AS DISP
                      FROM SHOWTIME_3 s JOIN MOVIE_3 m ON s.MOVIE_ID=m.MOVIE_ID
                      JOIN HALL_3 h ON s.HALL_ID=h.HALL_ID ORDER BY s.SHOW_DATE",
                    "DISP", "SHOW_ID");
                BindDropDown(ddlSeat,
                    "SELECT SEAT_ID, SEAT_NUMBER || ' (' || SEAT_TYPE || ')' AS DISP FROM SEAT_3 ORDER BY SEAT_NUMBER",
                    "DISP", "SEAT_ID");
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        private void BindDropDown(DropDownList ddl, string sql, string text, string val)
        {
            DataTable dt = OracleHelper.ExecuteQuery(sql);
            ddl.DataSource = dt; ddl.DataTextField = text; ddl.DataValueField = val; ddl.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtDate.Text))
            { ShowMsg("Fill all fields.", false); return; }
            try
            {
                object maxId = OracleHelper.ExecuteScalar("SELECT NVL(MAX(TICKET_ID),0)+1 FROM TICKET_3");
                int newId = Convert.ToInt32(maxId);

                OracleHelper.ExecuteNonQuery(@"INSERT INTO TICKET_3 (TICKET_ID, ISSUE_DATE, FINAL_PRICE, SHOW_ID, SEAT_ID)
                    VALUES (:tid, :idate, :price, :sid, :seatid)",
                    new OracleParameter(":tid",    newId),
                    new OracleParameter(":idate",  DateTime.Parse(txtDate.Text)),
                    new OracleParameter(":price",  decimal.Parse(txtPrice.Text)),
                    new OracleParameter(":sid",    int.Parse(ddlShow.SelectedValue)),
                    new OracleParameter(":seatid", int.Parse(ddlSeat.SelectedValue)));

                ShowMsg("Ticket #" + newId + " issued successfully!", true);
                txtPrice.Text = ""; txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok = false)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
