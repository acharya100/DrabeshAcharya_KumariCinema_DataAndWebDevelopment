using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Reports
{
    public partial class UserTicketsReport : Page
    {
        protected DropDownList ddlUser;
        protected GridView     gvReport;
        protected Label        lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT USER_ID, USER_NAME FROM USER_3 ORDER BY USER_ID");
                ddlUser.DataSource     = dt;
                ddlUser.DataTextField  = "USER_NAME";
                ddlUser.DataValueField = "USER_ID";
                ddlUser.DataBind();
                
                // Add initial empty item
                ddlUser.Items.Insert(0, new ListItem("-- Select a Customer --", ""));
            }
            catch (Exception ex) { ShowMsg("Error loading users: " + ex.Message); }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (int.TryParse(ddlUser.SelectedValue, out int uid))
                RunReport(uid);
        }

        private void RunReport(int userId)
        {
            try
            {
                string sql = @"
                    SELECT u.User_ID, u.User_Name, u.Email, u.Phone, u.Address, t.Ticket_ID, t.Issue_Date, t.Final_Price,
                           m.Title       AS Movie_Title,
                           s.Show_Date, s.Show_Time, th.Theatre_Name, th.City,
                           h.Hall_Number, se.Seat_Number, se.Seat_Type
                    FROM User_3 u
                    JOIN Booking_3 b          ON u.User_ID    = b.User_ID
                    JOIN Booking_Ticket_3 bt  ON b.Booking_ID = bt.Booking_ID
                    JOIN Ticket_3 t           ON bt.Ticket_ID = t.Ticket_ID
                    JOIN Showtime_3 s         ON t.Show_ID    = s.Show_ID
                    JOIN Movie_3 m            ON s.Movie_ID   = m.Movie_ID
                    JOIN Hall_3 h             ON s.Hall_ID    = h.Hall_ID
                    JOIN Theatre_3 th         ON h.Theatre_ID = th.Theatre_ID
                    JOIN Seat_3 se            ON t.Seat_ID    = se.Seat_ID
                    WHERE u.User_ID = :p_user
                      AND t.Issue_Date >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY t.Issue_Date DESC";

                var param = new Oracle.ManagedDataAccess.Client.OracleParameter(":p_user", userId);
                DataTable dt = OracleHelper.ExecuteQuery(sql, param);
                gvReport.DataSource = dt;
                gvReport.DataBind();

                if (dt.Rows.Count == 0)
                    ShowMsg("No ticket records found for this user in the last 6 months.");
                else
                    lblMsg.Visible = false;
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message); }
        }

        private void ShowMsg(string msg)
        { lblMsg.Visible = true; lblMsg.Text = msg; }
    }
}
