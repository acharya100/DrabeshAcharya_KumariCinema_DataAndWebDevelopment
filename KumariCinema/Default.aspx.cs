using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using KumariCinema.Helpers;

namespace KumariCinema
{
    public partial class Default : Page
    {
        protected Label lblUserCount;
        protected Label lblTheaterCount;
        protected Label lblMovieCount;
        protected Label lblShowCount;
        protected Label lblTicketCount;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                string sql = "SELECT " +
                             "(SELECT COUNT(*) FROM MOVIE_3) as MOV, " +
                             "(SELECT COUNT(*) FROM USER_3) as USR, " +
                             "(SELECT COUNT(*) FROM THEATRE_3) as THR, " +
                             "(SELECT COUNT(*) FROM SHOWTIME_3) as SHW, " +
                             "(SELECT COUNT(*) FROM TICKET_3) as TKT FROM DUAL";

                DataTable dt = OracleHelper.ExecuteQuery(sql);
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    lblMovieCount.Text   = r["MOV"].ToString();
                    lblUserCount.Text    = r["USR"].ToString();
                    lblTheaterCount.Text = r["THR"].ToString();
                    lblShowCount.Text    = r["SHW"].ToString();
                    lblTicketCount.Text  = r["TKT"].ToString();
                }
            }
            catch
            {
                lblMovieCount.Text = lblUserCount.Text = 
                lblTheaterCount.Text = lblShowCount.Text = lblTicketCount.Text = "0";
            }
        }
    }
}
