using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CrossPagePostingDemo
{
    public partial class AutoPostBackDemo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void ddlColors_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "You selected: " + ddlColors.SelectedValue;
        }
    }
}