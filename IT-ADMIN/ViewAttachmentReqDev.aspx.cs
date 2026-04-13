using Microsoft.Identity.Client;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;

namespace IT_ADMIN
{
    public partial class ViewAttachmentReqDev : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string requestNo = Request.QueryString["request_no"];

            if (!string.IsNullOrEmpty(requestNo))
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;

                using (SqlConnection con = new SqlConnection(path))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_IT_STOCK_RequestDevelopSystem", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StatementType", "viewattachment");
                    cmd.Parameters.AddWithValue("@request_no", requestNo);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            byte[] fileData = (byte[])reader["upload"];
                            string contentType = reader["format"].ToString();
                            string fileName = reader["attachment"].ToString();

                            string disposition = contentType == "application/pdf" ? "inline" : "attachment";

                            Response.Clear();
                            Response.ContentType = contentType;
                            Response.AddHeader("Content-Disposition", $"{disposition}; filename=\"{fileName}\"");
                            Response.BinaryWrite(fileData);
                            Response.End();
                        }
                        else
                        {
                            Response.Write("File not found.");
                        }
                    }
                }
            }
            else
            {
                Response.Write("Invalid request number.");
            }
        }

    }
}