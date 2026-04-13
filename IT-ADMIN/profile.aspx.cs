using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.LinkLabel;
using System.Drawing;
using SkiaSharp;
using ZXing;

namespace IT_ADMIN
{
    public partial class profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lbDetailFullname.Text = Session["fullname"].ToString();
            hlbDetailNIK.Text = Session["nik"].ToString();
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            //lbDetailPosition.Text = Session["tittle"].ToString();

            if (!IsPostBack)
            {
                // Call the method to generate and display the barcode
                GenerateAndDisplayBarcode();
            }
        }

        private void GenerateAndDisplayBarcode()
        {
            // Generate barcode
            string data = "YourData";  // Replace with the actual data you want to encode
            System.Drawing.Image barcodeImage = GenerateBarcodeImage(data);

            // Display the barcode image on the page
            DisplayImageOnPage(barcodeImage);
        }

        private System.Drawing.Image GenerateBarcodeImage(string data)
        {
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options = new ZXing.Common.EncodingOptions
            {
                Width = 100,
                Height = 100
            };

            return barcodeWriter.Write(data);
        }

        private void DisplayImageOnPage(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
            }
        }

        protected void btnChangeSignature_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlChangeSignature').modal();", true);
        }

        protected void btnCloseModalSignature_Click(object sender, EventArgs e)
        {
            Response.Redirect("profile.aspx");
        }

        protected void btnUploadSignature_Click(object sender, EventArgs e)
        {
            HttpPostedFile postedFile = FileUploadSignature.PostedFile;
            string filename = Path.GetFileName(postedFile.FileName);
            string fileExtension = Path.GetExtension(filename);
            int filesize = postedFile.ContentLength;

            if (!FileUploadSignature.HasFile)
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "FailedUpload()", true);
            }
            else if (fileExtension.ToLower() == ".jpg" || fileExtension.ToLower() == ".png")
            {
                byte[] bytes = FileUploadSignature.FileBytes;

                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                using (SqlConnection Con = new SqlConnection(path))
                {
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_Employees";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateSignature");
                    sqlcomm.Parameters.AddWithValue("@nik", hlbDetailNIK.Text.Trim());
                    sqlcomm.Parameters.AddWithValue("@signature", SqlDbType.Image).Value = bytes;
                    sqlcomm.Parameters.AddWithValue("@size", SqlDbType.Int).Value = filesize;

                    sqlcomm.ExecuteNonQuery();
                    
                    Con.Close();
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "FuncUpdate()", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "FailedUpload2()", true);
            }
        }
    }
}