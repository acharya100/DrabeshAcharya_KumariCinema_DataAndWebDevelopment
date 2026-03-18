using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Users
{
    public partial class UserAdd : Page
    {
        protected TextBox txtName, txtEmail, txtPhone, txtAddress;
        protected Label   lblMsg;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            { ShowMsg("Please fill all fields.", false); return; }

            try
            {
                object maxId = OracleHelper.ExecuteScalar("SELECT NVL(MAX(USER_ID), 0) + 1 FROM USER_3");
                OracleHelper.ExecuteNonQuery(
                    "INSERT INTO USER_3 (USER_ID, USER_NAME, EMAIL, PHONE, ADDRESS) VALUES (:id,:n,:e,:p,:a)",
                    new OracleParameter(":id", Convert.ToInt32(maxId)),
                    new OracleParameter(":n",  txtName.Text.Trim()),
                    new OracleParameter(":e",  txtEmail.Text.Trim()),
                    new OracleParameter(":p",  txtPhone.Text.Trim()),
                    new OracleParameter(":a",  txtAddress.Text.Trim()));
                ShowMsg("User '" + txtName.Text + "' added!", true);
                txtName.Text = txtEmail.Text = txtPhone.Text = txtAddress.Text = "";
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
