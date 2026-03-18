using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinema.Helpers;

namespace KumariCinema.Pages.Users
{
    public partial class UserList : Page
    {
        protected GridView gvUsers;
        protected Label    lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindUsers();
        }

        private void BindUsers()
        {
            try
            {
                DataTable dt = OracleHelper.ExecuteQuery(
                    "SELECT USER_ID, USER_NAME, EMAIL, PHONE, ADDRESS FROM USER_3 ORDER BY USER_ID");
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
            catch (Exception ex) { ShowMsg("Error: " + ex.Message, false); }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUser")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    OracleHelper.ExecuteNonQuery("DELETE FROM USER_3 WHERE USER_ID = :id",
                        new Oracle.ManagedDataAccess.Client.OracleParameter(":id", id));
                    ShowMsg("User deleted.", true);
                    BindUsers();
                }
                catch (Exception ex) { ShowMsg("Delete failed: " + ex.Message, false); }
            }
        }

        private void ShowMsg(string msg, bool ok)
        {
            lblMsg.Visible = true;
            lblMsg.Text    = msg;
            lblMsg.CssClass = ok ? "msg-ok" : "err-msg";
        }
    }
}
