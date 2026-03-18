using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Reports
{
    public partial class TheaterMoviesReport : Page
    {
        protected DropDownList btnTheater; // Matches ID in ASPX
        protected GridView     gvReport;
        protected Label        lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadTheaters();
        }

        private void LoadTheaters()
        {
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT THEATRE_ID, THEATRE_NAME FROM THEATRE_3 ORDER BY THEATRE_NAME");
                btnTheater.DataSource     = dt;
                btnTheater.DataTextField  = "THEATRE_NAME";
                btnTheater.DataValueField = "THEATRE_ID";
                btnTheater.DataBind();
                btnTheater.Items.Insert(0, new ListItem("-- Select Theater --", ""));
            }
            catch (Exception ex) { ShowMsg("Load Error: " + ex.Message); }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (int.TryParse(btnTheater.SelectedValue, out int tid))
                RunReport(tid);
        }

        private void RunReport(int theaterId)
        {
            try
            {
                string sql = @"
                    SELECT
                        th.Theatre_Name, th.City, h.Hall_Number, h.Capacity, m.Title, m.Language, 
                        m.Genre, m.Release_Date, s.Show_Date, s.Show_Time, s.Base_Price, pp.Policy_Type,
                        ROUND(s.Base_Price * pp.Price_Multiplier, 2) AS Final_Price
                    FROM Theatre_3 th
                    JOIN Hall_3 h            ON th.Theatre_ID        = h.Theatre_ID
                    JOIN Showtime_3 s        ON h.Hall_ID            = s.Hall_ID
                    JOIN Movie_3 m           ON s.Movie_ID           = m.Movie_ID
                    JOIN Pricing_Policy_3 pp ON s.Pricing_Policy_ID  = pp.Pricing_Policy_ID
                    WHERE th.Theatre_ID = :p_tid
                    ORDER BY s.Show_Date, s.Show_Time";

                var param = new Oracle.ManagedDataAccess.Client.OracleParameter(":p_tid", theaterId);
                DataTable dt = OracleHelper.ExecuteQuery(sql, param);
                gvReport.DataSource = dt;
                gvReport.DataBind();

                if (dt.Rows.Count == 0)
                    ShowMsg("No shows found for this theater.");
                else
                    lblMsg.Visible = false;
            }
            catch (Exception ex) { ShowMsg("Query Error: " + ex.Message); }
        }

        private void ShowMsg(string msg) { lblMsg.Visible = true; lblMsg.Text = msg; }
    }
}
