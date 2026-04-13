using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class RequestFixedAssetTransferForm : System.Web.UI.Page
    {
        string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetDataFixedAssetTransfer();
            }
        }

        protected void GetDataFixedAssetTransfer()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_FixedAssetTransfer";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableFixedAssetTransfer.DataSource = dtb;
            TableFixedAssetTransfer.DataBind();

            TableFixedAssetTransfer.Columns[1].Visible = false;

            TableFixedAssetTransfer.UseAccessibleHeader = true;
            TableFixedAssetTransfer.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {

        }

        protected void TableFixedAssetTransfer_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableFixedAssetTransfer_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableFixedAssetTransfer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnView_Click(object sender, EventArgs e)
        {

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {

        }
    }
}