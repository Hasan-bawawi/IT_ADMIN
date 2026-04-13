using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class document_validation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DetailDocument();
                DetailSignature();
            }
        }

        protected void DetailDocument()
        {
            string _id = Request.QueryString["id"];
            string _vPath = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;

            using (SqlConnection _vSQLCon = new SqlConnection(_vPath))
            {
                SqlCommand _vSQLComm = new SqlCommand();
                _vSQLComm.CommandText = "sp_IT_STOCK_RequestItem";
                _vSQLComm.CommandType = CommandType.StoredProcedure;
                _vSQLComm.Connection = _vSQLCon;
                _vSQLComm.Parameters.AddWithValue("@StatementType", "ViewDetailDocumentValidation");
                _vSQLComm.Parameters.AddWithValue("@ticket_no", _id);
                _vSQLCon.Open();
                using (SqlDataReader _rdr = _vSQLComm.ExecuteReader())
                {
                    while (_rdr.Read())
                    {
                        Session.Add("ticket_no", (string)_rdr["ticket_no"]);
                        Session.Add("RequestBy", (string)_rdr["RequestBy"]);
                        Session.Add("request_date", (DateTime)_rdr["request_date"]);
                    }
                }
                _vSQLComm.Dispose();
                _vSQLCon.Close();
                _vSQLCon.Dispose();
            }
            txtTicketNo.Value = Session["ticket_no"].ToString();
            txtRequestby.Value = Session["RequestBy"].ToString();
            txtRequestDate.Value = Session["request_date"].ToString();
        }

        protected void DetailSignature()
        {
            string _nik = Request.QueryString["nik"];
            string _vPath = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;

            using (SqlConnection _vSQLCon = new SqlConnection(_vPath))
            {
                SqlCommand _vSQLComm = new SqlCommand();
                _vSQLComm.CommandText = "sp_IT_STOCK_RequestItem";
                _vSQLComm.CommandType = CommandType.StoredProcedure;
                _vSQLComm.Connection = _vSQLCon;
                _vSQLComm.Parameters.AddWithValue("@StatementType", "ViewDetailSignatureValidation");
                _vSQLComm.Parameters.AddWithValue("@nik", _nik);
                _vSQLCon.Open();
                using (SqlDataReader _rdr = _vSQLComm.ExecuteReader())
                {
                    while (_rdr.Read())
                    {
                        Session.Add("fullname", (string)_rdr["fullname"]);
                        Session.Add("nik", (string)_rdr["nik"]);
                        Session.Add("division", (string)_rdr["division"]);
                    }
                }
                _vSQLComm.Dispose();
                _vSQLCon.Close();
                _vSQLCon.Dispose();
            }
            txtFullnameSignature.Value = Session["fullname"].ToString();
            txtNIKSignature.Value = Session["nik"].ToString();
            txtDivisionSignature.Value = Session["division"].ToString();
        }
    }
}