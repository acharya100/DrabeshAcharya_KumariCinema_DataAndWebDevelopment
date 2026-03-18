using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Reports
{
    public partial class MovieOccupancyReport : Page
    {
        protected DropDownList ddlMovie;
        protected GridView     gvReport;
        protected Label        lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadMovies();
        }

        private void LoadMovies()
        {
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT MOVIE_ID, TITLE FROM MOVIE_3 ORDER BY TITLE");
                ddlMovie.DataSource     = dt;
                ddlMovie.DataTextField  = "TITLE";
                ddlMovie.DataValueField = "MOVIE_ID";
                ddlMovie.DataBind();
                ddlMovie.Items.Insert(0, new ListItem("-- Select Movie --", ""));
            }
            catch (Exception ex) { ShowMsg("Load Error: " + ex.Message); }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (int.TryParse(ddlMovie.SelectedValue, out int mid))
                RunReport(mid);
        }

        private void RunReport(int movieId)
        {
            try
            {
                string sql = @"
                    SELECT *
                    FROM (
                        SELECT
                            th.Theatre_Name, th.City, h.Hall_Number, h.Capacity,
                            COUNT(t.Ticket_ID) AS Tickets_Sold,
                            ROUND((COUNT(t.Ticket_ID) / h.Capacity) * 100, 2) AS Occupancy_Percent,
                            RANK() OVER (
                                ORDER BY ROUND((COUNT(t.Ticket_ID) / h.Capacity) * 100, 2) DESC
                            ) AS Rank_No
                        FROM Movie_3 m
                        JOIN Showtime_3 s  ON m.Movie_ID = s.Movie_ID
                        JOIN Hall_3 h     ON s.Hall_ID  = h.Hall_ID
                        JOIN Theatre_3 th ON h.Theatre_ID  = th.Theatre_ID
                        JOIN Ticket_3 t ON s.Show_ID = t.Show_ID
                        JOIN Booking_Ticket_3 bt ON t.Ticket_ID   = bt.Ticket_ID
                        JOIN Booking_3 b  ON bt.Booking_ID = b.Booking_ID
                        WHERE m.Movie_ID = :p_mid
                          AND b.Booking_Status = 'Confirmed'
                        GROUP BY th.Theatre_Name, th.City, h.Hall_Number, h.Capacity
                    )
                    WHERE Rank_No <= 3
                    ORDER BY Rank_No";

                var param = new Oracle.ManagedDataAccess.Client.OracleParameter(":p_mid", movieId);
                DataTable dt = OracleHelper.ExecuteQuery(sql, param);
                gvReport.DataSource = dt;
                gvReport.DataBind();

                if (dt.Rows.Count == 0)
                    ShowMsg("No occupancy data for this movie. Note: Only 'Confirmed' bookings are counted.");
                else
                    lblMsg.Visible = false;
            }
            catch (Exception ex) { ShowMsg("Query Error: " + ex.Message); }
        }

        private void ShowMsg(string msg) { lblMsg.Visible = true; lblMsg.Text = msg; }
    }
}
