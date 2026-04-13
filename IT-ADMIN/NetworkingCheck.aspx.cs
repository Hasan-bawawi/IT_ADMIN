using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class NetworkingCheck : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtLocation.Value = Session["nama_branch"].ToString();
            hlbnikpic.Value = Session["nik"].ToString();
            txtPIC.Value = Session["fullname"].ToString();
            txtSection.Value = Session["section"].ToString();
            btnGenerateReport.Visible = false;
        }

        protected void GetTableNetworking()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_NetworkingCheck";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAll");
            
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableNetworkingLog.DataSource = dtb;
            TableNetworkingLog.DataBind();

            TableNetworkingLog.Columns[10].Visible = false;
            TableNetworkingLog.Columns[11].Visible = false;
            TableNetworkingLog.Columns[12].Visible = false;
            TableNetworkingLog.Columns[13].Visible = false;
            TableNetworkingLog.Columns[14].Visible = false;
            TableNetworkingLog.Columns[15].Visible = false;
            TableNetworkingLog.Columns[16].Visible = false;
            TableNetworkingLog.Columns[17].Visible = false;
            TableNetworkingLog.Columns[18].Visible = false;

            TableNetworkingLog.UseAccessibleHeader = true;
            TableNetworkingLog.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetCheck()
        {
            btnGenerateReport.Visible = true;
            if (txtMonth.Value == "")
            {
                GetTableNetworking();
            }
            else
            {
                string _Submonth = txtMonth.Value;
                string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

                string _Subyears = txtMonth.Value;
                string _getYears = _Subyears.Substring(3, 4);



                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_NetworkingCheck";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewByMonthYears");
                sqlcomm.Parameters.AddWithValue("@month", _getMonth);
                sqlcomm.Parameters.AddWithValue("@years", _getYears);

                sqlcomm.Connection = Con;

                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableNetworkingLog.DataSource = dtb;
                TableNetworkingLog.DataBind();

                TableNetworkingLog.Columns[10].Visible = false;
                TableNetworkingLog.Columns[11].Visible = false;
                TableNetworkingLog.Columns[12].Visible = false;
                TableNetworkingLog.Columns[13].Visible = false;
                TableNetworkingLog.Columns[14].Visible = false;
                TableNetworkingLog.Columns[15].Visible = false;
                TableNetworkingLog.Columns[16].Visible = false;
                TableNetworkingLog.Columns[17].Visible = false;
                TableNetworkingLog.Columns[18].Visible = false;

                TableNetworkingLog.UseAccessibleHeader = true;
                TableNetworkingLog.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
            }
        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            GetCheck();
        }

        protected void TableNetworkingLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    string status;
            //    status = e.Row.Cells[19].Text.ToString();
            //    TableCell statusCell = e.Row.Cells[19];
            //    if (status > 5)
            //    {
            //        // e.Row.BackColor = System.Drawing.Color.White;
            //        statusCell.Text = "Aman";
            //        statusCell.ControlStyle.Font.Bold = true;
            //        statusCell.BackColor = System.Drawing.Color.White;
            //    }
            //    else if (stok <= 2 && stok != 0)
            //    {
            //        // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
            //        statusCell.Text = "Kurang";
            //        statusCell.ControlStyle.Font.Bold = true;

            //        statusCell.BackColor = System.Drawing.Color.Yellow;
            //    }
            //    else if (stok == 0)
            //    {
            //        // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
            //        statusCell.Text = "Habis";
            //        statusCell.ControlStyle.Font.Bold = true;
            //        statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
            //        statusCell.BackColor = System.Drawing.Color.Red;
            //    }
            //    else
            //    {
            //        // e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
            //        statusCell.Text = "Cukup";
            //        statusCell.ControlStyle.Font.Bold = true;
            //        statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
            //        statusCell.BackColor = System.Drawing.Color.Green;
            //    }
            //}
        }

        protected void TableNetworkingLog_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableNetworkingLog_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewLog').modal();", true);
            if (txtLocation.Value == "YLID-JKT" && txtPIC.Value == "DUDY SETIADI")
            {
                divJKTHO.Visible = true;
                divSOEWARNA.Visible = true;
                divAirCargo.Visible = true;
                divCBT.Visible = true;
                divSUB.Visible = true;
                divSRG.Visible = true;
            }
            else if (txtLocation.Value == "YLID-JKT" && txtPIC.Value == "IBNU ALDHILA ABDI")
            {
                divJKTHO.Visible = true;
                divSOEWARNA.Visible = true;
                divAirCargo.Visible = true;
                divCBT.Visible = true;
                divSUB.Visible = true;
                divSRG.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CGK")
            {
                divJKTHO.Visible = false;
                divSOEWARNA.Visible = true;
                divAirCargo.Visible = true;
                divCBT.Visible = false;
                divSUB.Visible = false;
                divSRG.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CBT")
            {
                divJKTHO.Visible = false;
                divSOEWARNA.Visible = false;
                divAirCargo.Visible = false;
                divCBT.Visible = true;
                divSUB.Visible = false;
                divSRG.Visible = true;
            }
            else if(txtLocation.Value == "YLID-JKT")
            {
                divJKTHO.Visible = true;
                divSOEWARNA.Visible = false;
                divAirCargo.Visible = false;
                divCBT.Visible = false;
                divSUB.Visible = false;
                divSRG.Visible = true;
            }
            else
            {
                divJKTHO.Visible = false;
                divSOEWARNA.Visible = false;
                divAirCargo.Visible = false;
                divCBT.Visible = false;
                divSUB.Visible = true;
                divSRG.Visible = false;
            }
        }

        protected void chkNetworkingofSite_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void CheckUploadDocument()
        {
            if (FileUploadDocument.HasFiles)
            {
                int filecount = 0;
                int fileuploadcount = 0;
                //check No of Files Selected  
                filecount = FileUploadDocument.PostedFiles.Count();
                string type = String.Empty;
                if (filecount <= 5)
                {
                    foreach (HttpPostedFile postfiles in FileUploadDocument.PostedFiles)
                    {
                        //Get The File Extension  
                        string filetype = Path.GetExtension(postfiles.FileName);
                        if (filetype.ToLower() == ".pdf" || filetype.ToLower() == ".png" || filetype.ToLower() == ".jpg" || filetype.ToLower() == ".xlsx")
                        {
                            //Get The File Size In Bite  
                            double filesize = postfiles.ContentLength;
                            if (filesize < (2048576))
                            {
                                fileuploadcount++;
                                string serverfolder = string.Empty;
                                string serverpath = string.Empty;
                                // Adding File Into Scecific Folder Depend On his Extension
                                switch (filetype)
                                {
                                    case ".pdf":
                                        type = ".pdf";
                                        break;
                                    case ".png":
                                        type = ".png";
                                        break;
                                    case ".jpg":
                                        type = ".jpg";
                                        break;
                                    case ".xlsx":
                                        type = ".xlsx";
                                        break;

                                }
                                string _vDate1 = txtCheckedDate.Value.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
                                serverfolder = Server.MapPath("~/UploadDocumentNetworking/" + _vDate1 + "/");
                                //check Folder avlalible or not  
                                if (!Directory.Exists(serverfolder))
                                {
                                    // create Folder  
                                    Directory.CreateDirectory(serverfolder);
                                }
                                serverpath = serverfolder + Path.GetFileName(postfiles.FileName);
                                FileUploadDocument.SaveAs(serverpath);
                                label2.Text += "[" + postfiles.FileName + "]- pdf file uploaded  successfully<br/>";
                                hlbUploadOK.Value = "OK";
                            }
                            else
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedMaxSize();", true);
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewLog').modal();", true);
                            }
                        }
                        else
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedMustBePDF();", true);
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewLog').modal();", true);
                        }
                    }
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedMaximumUpload();", true);
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewLog').modal();", true);
                }

            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedUpload();", true);
            }

        }

        protected void CheckUpdateUploadDocument()
        {
            if (FileUpdateUploadDocument.HasFiles)
            {
                int filecount = 0;
                int fileuploadcount = 0;
                //check No of Files Selected  
                filecount = FileUpdateUploadDocument.PostedFiles.Count();
                string type = String.Empty;
                if (filecount <= 6)
                {
                    foreach (HttpPostedFile postfiles in FileUpdateUploadDocument.PostedFiles)
                    {
                        //Get The File Extension  
                        string filetype = Path.GetExtension(postfiles.FileName);
                        if (filetype.ToLower() == ".pdf" || filetype.ToLower() == ".png" || filetype.ToLower() == ".jpg" || filetype.ToLower() == ".xlsx")
                        {
                            //Get The File Size In Bite  
                            double filesize = postfiles.ContentLength;
                            if (filesize < (2048576))
                            {
                                fileuploadcount++;
                                string serverfolder = string.Empty;
                                string serverpath = string.Empty;
                                // Adding File Into Scecific Folder Depend On his Extension
                                switch (filetype)
                                {
                                    case ".pdf":
                                        type = ".pdf";
                                        break;
                                    case ".png":
                                        type = ".png";
                                        break;
                                    case ".jpg":
                                        type = ".jpg";
                                        break;
                                    case ".xlsx":
                                        type = ".xlsx";
                                        break;

                                }
                                string _vDate1 = txtChackedDateUpdate.Value.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
                                serverfolder = Server.MapPath("~/UploadDocumentNetworking/" + _vDate1 + "/");
                                //check Folder avlalible or not  
                                if (!Directory.Exists(serverfolder))
                                {
                                    // create Folder  
                                    Directory.CreateDirectory(serverfolder);
                                }
                                serverpath = serverfolder + Path.GetFileName(postfiles.FileName);
                                FileUpdateUploadDocument.SaveAs(serverpath);
                                label3.Text += "[" + postfiles.FileName + "]- pdf file uploaded  successfully<br/>";
                                hlbUploadUpdateOK.Value = "OK";
                            }
                            else
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedMaxSize();", true);
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlEditLog').modal();", true);
                            }
                        }
                        else
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedMustBePDF();", true);
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlEditLog').modal();", true);
                        }
                    }
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedMaximumUpload();", true);
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlEditLog').modal();", true);
                }

            }
            else
            {
                hlbUploadUpdateOK.Value = "OK";
            }

        }

        public bool CheckDataInput(string check_date)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_NetworkingCheck";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "CheckData");
            sqlcomm.Parameters.AddWithValue("@check_date", check_date);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();



            if (dr.Read())
            {

                Session.Add("id", (int)dr["id"]);
                Session.Add("check_date", (DateTime)dr["check_date"]);
                
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool isexistsData = CheckDataInput(txtCheckedDate.Value.ToString());
            if (isexistsData)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "DuplicateDate();", true);
            }
            else
            {
                CheckUploadDocument();
                if (hlbUploadOK.Value == "OK")
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_NetworkingCheck";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@nik_pic", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@jkt_ho", ckJKTHO.Checked);
                    sqlcomm.Parameters.AddWithValue("@remaks_ho", txtRemaksJKTHO.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@soewarna", ckSoewarna.Checked);
                    sqlcomm.Parameters.AddWithValue("@remaks_soewarna", txtRemaksSoewarna.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@air_cargo", ckAirCargo.Checked);
                    sqlcomm.Parameters.AddWithValue("@remaks_aircargo", txtRemaksAirCargo.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@cibitung", ckCibitung.Checked);
                    sqlcomm.Parameters.AddWithValue("@remaks_cibitung", txtRemaksCibitung.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@surabaya", ckSurabaya.Checked);
                    sqlcomm.Parameters.AddWithValue("@remaks_surabaya", txtRemaksSurabaya.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@semarang", ckSemarang.Checked);
                    sqlcomm.Parameters.AddWithValue("@remaks_semarang", txtRemaksSemarang.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            CheckUpdateUploadDocument();
            if (hlbUploadUpdateOK.Value == "OK")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_NetworkingCheck";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
                sqlcomm.Parameters.AddWithValue("@nik_pic", hlbnikpic.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@jkt_ho", ckJKTHOUpdate.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks_ho", txtRemaksJKTHOUpdate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@soewarna", ckSoewarnaUpdate.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks_soewarna", txtRemaksSoewarnaUpdate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@air_cargo", ckAirCargoUpdate.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks_aircargo", txtRemaksAirCargoUpdate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@cibitung", ckCibitungUpdate.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks_cibitung", txtRemaksCibitungUpdate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@surabaya", ckSurabayaUpdate.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks_surabaya", txtRemaksSurabayaUpdate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@semarang", ckSemarangUpdate.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks_semarang", txtRemaksSemarangUpdate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@id", lblID.Value);

                sqlcomm.ExecuteNonQuery();
                Con.Close();

                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
                GetCheck();
            }

        }

        protected void btnGeneratePDF_Click(object sender, EventArgs e)
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_NetworkingCheck";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerNetworkingCheck.ProcessingMode = ProcessingMode.Local;
            ReportViewerNetworkingCheck.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportNetworkingCheck.rdlc");
            ReportViewerNetworkingCheck.LocalReport.DataSources.Clear();
            ReportViewerNetworkingCheck.LocalReport.DataSources.Add(new ReportDataSource("DataSetReportNetworkingCheck", dtb));
            ReportViewerNetworkingCheck.LocalReport.Refresh();

            string FileName = "networking_cheklist_" + DateTime.Now.ToString() + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerNetworkingCheck.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void btnGenerateExcel_Click(object sender, EventArgs e)
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_NetworkingCheck";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerNetworkingCheck.ProcessingMode = ProcessingMode.Local;
            ReportViewerNetworkingCheck.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportNetworkingCheck.rdlc");
            ReportViewerNetworkingCheck.LocalReport.DataSources.Clear();
            ReportViewerNetworkingCheck.LocalReport.DataSources.Add(new ReportDataSource("DataSetReportNetworkingCheck", dtb));
            ReportViewerNetworkingCheck.LocalReport.Refresh();

            string FileName = "networking_cheklist_" + DateTime.Now.ToString() + ".xlsx";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            string renderFormat = (FileName.EndsWith(".xlsx") ? "EXCELOPENXML" : "Excel");
            Byte[] mybytes = ReportViewerNetworkingCheck.LocalReport.Render(renderFormat, null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string _vDateDownload = row.Cells[2].Text.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
            string[] files = Directory.GetFiles(Server.MapPath("~/UploadDocumentNetworking" + "/" + _vDateDownload));
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                lblFilesUploaded.Text += "[" + fileName + "]<br/>";
            }

            CheckBox chjkt = (CheckBox)row.Cells[4].FindControl("chkJKTHO");
            CheckBox chkSwn = (CheckBox)row.Cells[5].FindControl("chkSOEWARNA");
            CheckBox chkAC = (CheckBox)row.Cells[6].FindControl("chkAIRCARGO");
            CheckBox chkCBT = (CheckBox)row.Cells[7].FindControl("chkcibitung");
            CheckBox chkSUB = (CheckBox)row.Cells[8].FindControl("chksurabaya");
            CheckBox chkSRG = (CheckBox)row.Cells[9].FindControl("chksemarang");
            ckJKTHOUpdate.Checked = chjkt.Checked;
            ckSoewarnaUpdate.Checked = chkSwn.Checked;
            ckAirCargoUpdate.Checked = chkAC.Checked;
            ckCibitungUpdate.Checked = chkCBT.Checked;
            ckSurabayaUpdate.Checked = chkSUB.Checked;
            ckSemarangUpdate.Checked = chkSRG.Checked;
            txtChackedDateUpdate.Value = row.Cells[2].Text.ToString();
            txtPICUpdate.Value = row.Cells[3].Text.ToString();
            txtSectionUpdate.Value = row.Cells[10].Text.ToString();
            txtLocationUpdate.Value = row.Cells[11].Text.ToString();

            if (row.Cells[12].Text.Trim() == "&nbsp;")
            {
                txtRemaksJKTHOUpdate.Value = "";
            }
            else
            {
                txtRemaksJKTHOUpdate.Value = row.Cells[12].Text.Trim();
            }
            if (row.Cells[13].Text.Trim() == "&nbsp;")
            {
                txtRemaksSoewarnaUpdate.Value = "";
            }
            else
            {
                txtRemaksSoewarnaUpdate.Value = row.Cells[13].Text.ToString();
            }
            if (row.Cells[14].Text.Trim() == "&nbsp;")
            {
                txtRemaksAirCargoUpdate.Value = "";
            }
            else
            {
                txtRemaksAirCargoUpdate.Value = row.Cells[14].Text.ToString();
            }
            if (row.Cells[15].Text.Trim() == "&nbsp;")
            {
                txtRemaksCibitungUpdate.Value = "";
            }
            else
            {
                txtRemaksCibitungUpdate.Value = row.Cells[15].Text.ToString();
            }
            if (row.Cells[16].Text.Trim() == "&nbsp;")
            {
                txtRemaksSurabayaUpdate.Value = "";
            }
            else
            {
                txtRemaksSurabayaUpdate.Value = row.Cells[16].Text.ToString();
            }
            if (row.Cells[17].Text.Trim() == "&nbsp;")
            {
                txtRemaksSemarangUpdate.Value = "";
            }
            else
            {
                txtRemaksSemarangUpdate.Value = row.Cells[17].Text.ToString();
            }
            lblID.Value = row.Cells[18].Text.ToString();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlEditLog').modal();", true);
            if (txtLocation.Value == "YLID-JKT" && txtPIC.Value == "DUDY SETIADI")
            {
                divJKTHOUpdate.Visible = true;
                divSOEWARNAUpdate.Visible = true;
                divAirCargoUpdate.Visible = true;
                divCBTUpdate.Visible = true;
                divSUBUpdate.Visible = true;
                divSRGUpdate.Visible = true;
            }
            else if (txtLocation.Value == "YLID-JKT" && txtPIC.Value == "IBNU ALDHILA ABDI")
            {
                divJKTHOUpdate.Visible = true;
                divSOEWARNAUpdate.Visible = true;
                divAirCargoUpdate.Visible = true;
                divCBTUpdate.Visible = true;
                divSUBUpdate.Visible = true;
                divSRGUpdate.Visible = true;
            }
            else if (txtLocation.Value == "YLID-JKT")
            {
                divJKTHOUpdate.Visible = true;
                divSOEWARNAUpdate.Visible = false;
                divAirCargoUpdate.Visible = false;
                divCBTUpdate.Visible = false;
                divSUBUpdate.Visible = false;
                divSRGUpdate.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CGK")
            {
                divJKTHOUpdate.Visible = false;
                divSOEWARNAUpdate.Visible = true;
                divAirCargoUpdate.Visible = true;
                divCBTUpdate.Visible = false;
                divSUBUpdate.Visible = false;
                divSRGUpdate.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CBT")
            {
                divJKTHOUpdate.Visible = false;
                divSOEWARNAUpdate.Visible = false;
                divAirCargoUpdate.Visible = false;
                divCBTUpdate.Visible = true;
                divSUBUpdate.Visible = false;
                divSRGUpdate.Visible = true;
            }
            else
            {
                divJKTHOUpdate.Visible = false;
                divSOEWARNAUpdate.Visible = false;
                divAirCargoUpdate.Visible = false;
                divCBTUpdate.Visible = false;
                divSUBUpdate.Visible = true;
                divSRGUpdate.Visible = false;
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string zipFileName = row.Cells[2].Text + ".zip";
            string _vDateDownload = row.Cells[2].Text.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
            Response.ContentType = "application/zip";
            Response.AddHeader("content-disposition", "fileName=" + zipFileName);
            byte[] buffer = new byte[4096];
            ZipOutputStream zipOutputStream = new ZipOutputStream(Response.OutputStream);
            zipOutputStream.SetLevel(3);
            try
            {
                DirectoryInfo DI = new DirectoryInfo(Server.MapPath("~/UploadDocumentNetworking" + "/" + _vDateDownload));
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

        protected void btnCloseModalAddNew_Click(object sender, EventArgs e)
        {
            GetCheck();
            lblFilesUploaded.Text = "";
        }

        protected void btnCloseModalEdit_Click(object sender, EventArgs e)
        {
            GetCheck();
            lblFilesUploaded.Text = "";
        }
    }
}