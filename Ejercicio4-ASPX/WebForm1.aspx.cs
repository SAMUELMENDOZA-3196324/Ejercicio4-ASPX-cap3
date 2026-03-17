using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ejercicio4_ASPX
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // DECLARE AND LOAD ARRAY

            String[] strCategoryArray = new string[5];
            strCategoryArray[0] = "Footwear -Men's";
            strCategoryArray[1] = "Clothing - Mens";
            strCategoryArray[2] = "Racquets";
            strCategoryArray[3] = "Footwear - Women's";
            strCategoryArray[4] = "Clothing - Women´s";

            //SAVE THE ARRAY IN A SESSION VARIABLE FOR FUTURE USE
            Session["strCategoryArray"] = strCategoryArray;

            //GO TO THE NEXT PAGE
            Response.Redirect("WebForm2.aspx");
        }
    }
}