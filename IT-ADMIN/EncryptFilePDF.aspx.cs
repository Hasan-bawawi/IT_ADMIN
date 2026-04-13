using AjaxControlToolkit;
using ICSharpCode.SharpZipLib.Zip;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class EncryptFilePDF : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlInputPassword').modal();", true);
        }

        protected void OnUploadComplete(object sender, AjaxFileUploadEventArgs e)
        {
            //Upload and save the file
            string fileName = System.IO.Path.GetFileName(e.FileName);
            AjaxFileUpload11.SaveAs(Server.MapPath("~/EncryptPDF/" + fileName));

            using (Stream inputPdfStream = new FileStream(Server.MapPath("~/EncryptPDF/" + fileName), FileMode.Open, FileAccess.Read, FileShare.Read))
            using (Stream outputPdfStream = new FileStream(Server.MapPath("~") + "/EncryptPDF/" + fileName + "-Encrypted.pdf", FileMode.Create, FileAccess.Write, FileShare.None))
            {
                PdfReader reader = new PdfReader(inputPdfStream);
                PdfEncryptor.Encrypt(reader, outputPdfStream, true, "123456", "123456", PdfWriter.ALLOW_PRINTING);
            }
            File.Delete(Server.MapPath("~/EncryptPDF/" + fileName));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // Here we will create zip file & download

            string zipFileName = "PDFEncrypted_WithPassword.zip";
            Response.ContentType = "application/zip";
            Response.AddHeader("content-disposition", "fileName=" + zipFileName);
            byte[] buffer = new byte[4096];
            ZipOutputStream zipOutputStream = new ZipOutputStream(Response.OutputStream);
            zipOutputStream.SetLevel(3);
            try
            {
                DirectoryInfo DI = new DirectoryInfo(Server.MapPath("~/EncryptPDF/"));

                foreach (var i in DI.GetFiles())
                {
                    Stream fs = File.OpenRead(i.FullName);
                    ZipEntry zipEntry = new ZipEntry(ZipEntry.CleanName(i.Name));
                    zipEntry.Size = fs.Length;
                    zipOutputStream.PutNextEntry(zipEntry);
                    int count = fs.Read(buffer, 0, buffer.Length);
                    while (count > 0)
                    {
                        zipOutputStream.Write(buffer, 0, count);
                        count = fs.Read(buffer, 0, buffer.Length);
                        if (!Response.IsClientConnected)
                        {
                            break;
                        }
                        Response.Flush();
                    }
                    fs.Close();

                    File.Delete(i.FullName);
                }
                zipOutputStream.Close();
                Response.Flush();
                Response.End();

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}