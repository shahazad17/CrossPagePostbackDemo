using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CrossPagePostingDemo
{
    public partial class TargetPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (PreviousPage != null && PreviousPage.IsCrossPagePostBack)
            {
                TextBox sourceTextBox = (TextBox)PreviousPage.FindControl("txtName");
                if (sourceTextBox != null)
                {
                    lblMessage.Text = "Hello I came from previous page, " + sourceTextBox.Text;
                }
            }
        }
    }
}

/*PreviousPage: Refers to the page that initiated the post.

IsCrossPagePostBack: Ensures the request came from another page.

FindControl("txtName"): Locates the TextBox on the source page.

lblMessage.Text: Displays the transferred value.
 */