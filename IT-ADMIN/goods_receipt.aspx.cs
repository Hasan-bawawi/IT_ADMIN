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
    public partial class goods_receipt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetDataGoodsReceipt();
            }
        }

        protected void GetDataGoodsReceipt()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_GoodsReceipt";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewListGR");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableGoodsReceipt.DataSource = dtb;
            TableGoodsReceipt.DataBind();

            TableGoodsReceipt.Columns[1].Visible = false;
            TableGoodsReceipt.Columns[4].Visible = false;
            TableGoodsReceipt.Columns[5].Visible = false;
            TableGoodsReceipt.Columns[7].Visible = false;

            TableGoodsReceipt.UseAccessibleHeader = true;
            TableGoodsReceipt.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("create_goods_receipt.aspx");
        }

        protected void TableGoodsReceipt_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableGoodsReceipt_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableGoodsReceipt_SelectedIndexChanged(object sender, EventArgs e)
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