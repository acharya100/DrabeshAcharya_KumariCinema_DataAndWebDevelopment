using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Theaters
{
    public partial class TheaterAdd : Page
    {
        protected TextBox txtName, txtCity;
        protected Label   lblMsg;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCity.Text))
            { ShowMsg("Fill all fields.", false); return; }
            try
            {
                object maxId = OracleHelper.ExecuteScalar("SELECT NVL(MAX(THEATRE_ID),0)+1 FROM THEATRE_3");
                OracleHelper.ExecuteNonQuery(
                    "INSERT INTO THEATRE_3 (THEATRE_ID, THEATRE_NAME, CITY) VALUES (:id,:n,:c)",
                    new OracleParameter(":id", Convert.ToInt32(maxId)),
                    new OracleParameter(":n",  txtName.Text.Trim()),
                    new OracleParameter(":c",  txtCity.Text.Trim()));
                ShowMsg("Theater '" + txtName.Text + "' added!", true);
                txtName.Text = txtCity.Text = "";
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
