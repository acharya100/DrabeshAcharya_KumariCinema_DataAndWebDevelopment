using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Users
{
    public partial class UserEdit : Page
    {
        protected TextBox txtName, txtEmail, txtPhone, txtAddress;
        protected Label   lblMsg;

        private int UserId => int.TryParse(Request.QueryString["id"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadUser();
        }

        private void LoadUser()
        {
            if (UserId == 0) { Response.Redirect("UserList.aspx"); return; }
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery("SELECT * FROM USER_3 WHERE USER_ID=:id",
                    new OracleParameter(":id", UserId));
                if (dt.Rows.Count == 0) { Response.Redirect("UserList.aspx"); return; }
                DataRow r = dt.Rows[0];
                txtName.Text    = r["USER_NAME"].ToString();
                txtEmail.Text   = r["EMAIL"].ToString();
                txtPhone.Text   = r["PHONE"].ToString();
                txtAddress.Text = r["ADDRESS"].ToString();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                OracleHelper.ExecuteNonQuery(
                    "UPDATE USER_3 SET USER_NAME=:n, EMAIL=:e, PHONE=:p, ADDRESS=:a WHERE USER_ID=:id",
                    new OracleParameter(":n",  txtName.Text.Trim()),
                    new OracleParameter(":e",  txtEmail.Text.Trim()),
                    new OracleParameter(":p",  txtPhone.Text.Trim()),
                    new OracleParameter(":a",  txtAddress.Text.Trim()),
                    new OracleParameter(":id", UserId));
                ShowMsg("User updated!", true);
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        private void ShowMsg(string msg, bool ok)
        { lblMsg.Visible = true; lblMsg.Text = msg; lblMsg.CssClass = ok ? "msg-ok" : "msg-err"; }
    }
}
