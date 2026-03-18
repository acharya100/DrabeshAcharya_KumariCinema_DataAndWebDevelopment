using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Shows
{
    public partial class ShowAdd : Page
    {
        protected DropDownList ddlMovie, ddlHall, ddlPolicy, ddlTime;
        protected TextBox      txtDate, txtPrice;
        protected Label        lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropDown(ddlMovie,"SELECT MOVIE_ID, TITLE FROM MOVIE_3 ORDER BY TITLE","TITLE","MOVIE_ID");
                BindDropDown(ddlHall, "SELECT h.HALL_ID, h.HALL_NUMBER || ' - ' || t.THEATRE_NAME AS DISP FROM HALL_3 h JOIN THEATRE_3 t ON h.THEATRE_ID=t.THEATRE_ID ORDER BY DISP","DISP","HALL_ID");
                BindDropDown(ddlPolicy,"SELECT PRICING_POLICY_ID, POLICY_TYPE FROM PRICING_POLICY_3 ORDER BY PRICING_POLICY_ID","POLICY_TYPE","PRICING_POLICY_ID");
            }
        }

        private void BindDropDown(DropDownList ddl, string sql, string text, string val)
        {
            DataTable dt = OracleHelper.ExecuteQuery(sql);
            ddl.DataSource     = dt;
            ddl.DataTextField  = text;
            ddl.DataValueField = val;
            ddl.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            { ShowMsg("Fill all fields.", false); return; }

            try
            {
                object maxId = OracleHelper.ExecuteScalar("SELECT NVL(MAX(SHOW_ID),0)+1 FROM SHOWTIME_3");
                OracleHelper.ExecuteNonQuery(@"INSERT INTO SHOWTIME_3 
                    (SHOW_ID, SHOW_DATE, SHOW_TIME, BASE_PRICE, MOVIE_ID, HALL_ID, PRICING_POLICY_ID)
                    VALUES (:sid, :sdate, :stime, :price, :mid, :hid, :pid)",
                    new OracleParameter(":sid",   Convert.ToInt32(maxId)),
                    new OracleParameter(":sdate", DateTime.Parse(txtDate.Text)),
                    new OracleParameter(":stime", ddlTime.SelectedValue),
                    new OracleParameter(":price", decimal.Parse(txtPrice.Text)),
                    new OracleParameter(":mid",   int.Parse(ddlMovie.SelectedValue)),
                    new OracleParameter(":hid",   int.Parse(ddlHall.SelectedValue)),
                    new OracleParameter(":pid",   int.Parse(ddlPolicy.SelectedValue)));

                ShowMsg("Showtime added successfully!", true);
                txtDate.Text = txtPrice.Text = "";
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok = false)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
