using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class DetailRegisteredMembersSUBSRG : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GetDataTableRegisteredMemberSUBSRG();
        }

        protected void GetDataTableRegisteredMemberSUBSRG()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewEmployeeRegisteredSUBSRG");

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableEmployeesSUBSRG.DataSource = dtb;
            TableEmployeesSUBSRG.DataBind();

            TableEmployeesSUBSRG.UseAccessibleHeader = true;
            TableEmployeesSUBSRG.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }
    }
}