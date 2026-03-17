using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ejercicio4_ASPX
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //DECLARE A NEW ARRAY
            String[] strCategoryArray = new string[5];

            //GET THE ARRAY FROM THE SESSION VARIABLE
            strCategoryArray = Session["strCategoryArray"] as String[];

            //USE THE ARRAY AS NORMAL
            Int32 i32Index = Convert.ToInt32(txtIndex.Text);
            lblCategory.Text = strCategoryArray[i32Index];
        }
    }
}