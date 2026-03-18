using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Theaters
{
    public partial class TheaterEdit : Page
    {
        protected TextBox txtName, txtCity;
        protected Label   lblMsg;

        private int TheaterId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) Load(); }

        private void Load()
        {
            if (TheaterId == 0) { Response.Redirect("TheaterList.aspx"); return; }
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT * FROM THEATRE_3 WHERE THEATRE_ID=:id",
                    new OracleParameter(":id", TheaterId));
                if (dt.Rows.Count == 0) { Response.Redirect("TheaterList.aspx"); return; }
                txtName.Text = dt.Rows[0]["THEATRE_NAME"].ToString();
                txtCity.Text = dt.Rows[0]["CITY"].ToString();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                OracleHelper.ExecuteNonQuery(
                    "UPDATE THEATRE_3 SET THEATRE_NAME=:n, CITY=:c WHERE THEATRE_ID=:id",
                    new OracleParameter(":n",  txtName.Text.Trim()),
                    new OracleParameter(":c",  txtCity.Text.Trim()),
                    new OracleParameter(":id", TheaterId));
                ShowMsg("Theater updated!", true);
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
