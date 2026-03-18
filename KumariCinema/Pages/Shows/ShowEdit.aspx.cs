using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Shows
{
    public partial class ShowEdit : Page
    {
        protected DropDownList ddlMovie, ddlHall, ddlPolicy, ddlTime;
        protected TextBox      txtDate, txtPrice;
        protected Label        lblMsg;

        private int ShowId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropDown(ddlMovie, "SELECT MOVIE_ID, TITLE FROM MOVIE_3 ORDER BY TITLE","TITLE","MOVIE_ID");
                BindDropDown(ddlHall,  "SELECT h.HALL_ID, h.HALL_NUMBER || ' - ' || t.THEATRE_NAME AS DISP FROM HALL_3 h JOIN THEATRE_3 t ON h.THEATRE_ID=t.THEATRE_ID ORDER BY DISP","DISP","HALL_ID");
                BindDropDown(ddlPolicy,"SELECT PRICING_POLICY_ID, POLICY_TYPE FROM PRICING_POLICY_3 ORDER BY PRICING_POLICY_ID","POLICY_TYPE","PRICING_POLICY_ID");
                LoadShow();
            }
        }

        private void BindDropDown(DropDownList ddl, string sql, string text, string val)
        {
            DataTable dt = OracleHelper.ExecuteQuery(sql);
            ddl.DataSource = dt; ddl.DataTextField = text; ddl.DataValueField = val; ddl.DataBind();
        }

        private void LoadShow()
        {
            if (ShowId == 0) { Response.Redirect("ShowList.aspx"); return; }
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT * FROM SHOWTIME_3 WHERE SHOW_ID=:sid",
                    new OracleParameter(":sid", ShowId));
                if (dt.Rows.Count == 0) { Response.Redirect("ShowList.aspx"); return; }
                DataRow r = dt.Rows[0];
                ddlMovie.SelectedValue  = r["MOVIE_ID"].ToString();
                ddlHall.SelectedValue   = r["HALL_ID"].ToString();
                ddlPolicy.SelectedValue = r["PRICING_POLICY_ID"].ToString();
                ddlTime.SelectedValue   = r["SHOW_TIME"].ToString();
                txtPrice.Text           = r["BASE_PRICE"].ToString();
                if (r["SHOW_DATE"] != DBNull.Value)
                    txtDate.Text = Convert.ToDateTime(r["SHOW_DATE"]).ToString("yyyy-MM-dd");
            }
            catch (Exception ex) { ShowMsg("Load error: " + ex.Message, false); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                OracleHelper.ExecuteNonQuery(@"UPDATE SHOWTIME_3 SET 
                    MOVIE_ID=:mid, HALL_ID=:hid, PRICING_POLICY_ID=:pid,
                    SHOW_DATE=:sdate, SHOW_TIME=:stime, BASE_PRICE=:price
                    WHERE SHOW_ID=:sid",
                    new OracleParameter(":mid",   int.Parse(ddlMovie.SelectedValue)),
                    new OracleParameter(":hid",   int.Parse(ddlHall.SelectedValue)),
                    new OracleParameter(":pid",   int.Parse(ddlPolicy.SelectedValue)),
                    new OracleParameter(":sdate", DateTime.Parse(txtDate.Text)),
                    new OracleParameter(":stime", ddlTime.SelectedValue),
                    new OracleParameter(":price", decimal.Parse(txtPrice.Text)),
                    new OracleParameter(":sid",   ShowId));
                ShowMsg("Showtime updated!", true);
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok = false)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
