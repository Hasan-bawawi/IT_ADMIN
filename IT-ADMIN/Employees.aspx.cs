using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class Employees : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            if (!Page.IsPostBack)
            {
                GetDataEmploye();
                Fldemployee.Visible = false;
                //divBtnSave.Visible = true;
                //divBtnUpdate.Visible = false;
                //txtNIK.Disabled = true;
                //txtFullname.Disabled = true;
                //txtEmail.Disabled = true;
                //btnDelete.Attributes.Add("onclick", "javascript:return DeleteConfirm()");
            }
        }

        protected void GetDataEmploye()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableEmployees.DataSource = dtb;
            TableEmployees.DataBind();

            TableEmployees.UseAccessibleHeader = true;
            TableEmployees.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {



            if (ddlTitle.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckTittle();", true);
            }
            else if (ddlDiv.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckDivision();", true);
            }
            else if (ddlSection.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckSection();", true);
            }
            else if (ddlBranch.SelectedItem.Text == "Select Branch")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckBranch();", true);
            }
            else
            {



                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Employees";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                sqlcomm.Parameters.AddWithValue("@kode_karyawan", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@fullname", txtFullname.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value.ToString().Trim());
                sqlcomm.Parameters.AddWithValue("@EmployeeHRISID", string.IsNullOrEmpty(hlbemployeeHRISID.Value) ? (object)DBNull.Value : Guid.Parse(hlbemployeeHRISID.Value));
                sqlcomm.Parameters.AddWithValue("@tittle", /*ddlTitle.SelectedItem.Text.ToString()*/ ddlTitle.Value.ToString());
                sqlcomm.Parameters.AddWithValue("@division", /*ddlDiv.SelectedItem.Text.ToString()*/ ddlDiv.Value.ToString());
                sqlcomm.Parameters.AddWithValue("@section", /*ddlSection.SelectedItem.Text.ToString()*/ ddlSection.Value.ToString());
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@status", ddlStatus.Value.ToString());
                sqlcomm.Parameters.AddWithValue("@email", txtEmail.Value.Trim());
                //sqlcomm.Parameters.AddWithValue("@user_approval_yunas", "0");
                //sqlcomm.Parameters.AddWithValue("@user_request_system", "0");

                using (SqlDataReader reader = sqlcomm.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        bool isSuccess = reader["IsSuccess"].ToString().ToLower() == "true";
                        string errorMessage = reader["Error"].ToString();

                        if (!isSuccess)
                        {
                        
                            Page.ClientScript.RegisterStartupScript( this.GetType(),"text",
                            $"Checkemployees('{errorMessage}');",true);


                            Fldemployee.Visible = true;
                            txtEmail.Disabled = false;
                            divBtnSave.Visible = true;
                            divBtnUpdate.Visible = false;
                            fldlistemployees.Visible = false;
                            txtFullname.Disabled = true;
                            ddlTitle.Disabled = true;
                            ddlDiv.Disabled = true;
                            ddlSection.Disabled = true;
                            divBtnCancel.Visible = true;

                            menu.Value = "New";


                    }
                        else
                        {
                        
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text",
                                "FuncSave();", true);
                        }
                    }
                }




                //sqlcomm.ExecuteNonQuery();
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                //Con.Close();
              
                GetDataEmploye();
            
            }
            
        }

        protected void btnCancel_Click (object sender, EventArgs e)
        {
            Response.Redirect("Employees.aspx");

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@fullname", txtFullname.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@tittle", /*ddlTitle.SelectedItem.Text.ToString()*/ ddlTitle.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@division", /*ddlDiv.SelectedItem.Text.ToString())*/ddlDiv.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@section", /*ddlSection.SelectedItem.Text.ToString()*/ ddlSection.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@EmployeeHRISID",  string.IsNullOrEmpty(hlbemployeeHRISID.Value) ? (object)DBNull.Value : Guid.Parse(hlbemployeeHRISID.Value));
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@status", ddlStatus.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@email", txtEmail.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_karyawan", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));

            sqlcomm.ExecuteNonQuery();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
            Con.Close();
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            GetDataEmploye();
        }

        protected void DeleteRecord(string empid)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");
            sqlcomm.Parameters.AddWithValue("@nik", empid);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //foreach (GridViewRow grow in TableEmployees.Rows)
            //{
            //    //Searching CheckBox("chkSelect") in an individual row of Grid  
            //    CheckBox chkdel = (CheckBox)grow.FindControl("chkSelect");
            //    //If CheckBox is checked than delete the record with particular empid  
            //    if (chkdel.Checked)
            //    {
            //        string empid = grow.Cells[3].Text;
            //        DeleteRecord(empid);
            //    }
            //}
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            txtNIK.Value = row.Cells[3].Text.ToString();

            DeleteRecord(txtNIK.Value);
            //Displaying the Data in GridView  
            GetDataEmploye();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        }

        protected void TableEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        protected void ddlTitle_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlDiv_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlSection_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btExport_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Data_Employees");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Data_Employees.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        { 


            Fldemployee.Visible = true;
            fldlistemployees.Visible = false;
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = true;
            txtNIK.Disabled = true;
            txtFullname.Disabled = true;
            txtFullname.Disabled = true;
            ddlTitle.Disabled = true;
            ddlDiv.Disabled = true;
            ddlSection.Disabled = true;
            txtEmail.Disabled = false;
            divBtnCancel.Visible = true;
            btnSearch.Enabled = false;


            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowindex = row.RowIndex;

            Guid employeehrisid = (Guid)TableEmployees.DataKeys[rowindex].Value;

            txtNIK.Value = row.Cells[3].Text.ToString();
            txtFullname.Value = Server.HtmlDecode(row.Cells[2].Text.ToString());
            ddlTitle.Value = row.Cells[4].Text.ToString();
            ddlDiv.Value = row.Cells[5].Text.ToString();
            ddlSection.Value = HttpUtility.HtmlDecode(row.Cells[6].Text);
            ddlBranch.SelectedItem.Text = row.Cells[7].Text.ToString();
            ddlStatus.Value = row.Cells[8].Text.ToString();
            txtEmail.Value = row.Cells[9].Text.ToString();
            hlbID.Value = row.Cells[1].Text.ToString();
            hlbemployeeHRISID.Value = employeehrisid.ToString();
            menu.Value = "Edit";

            //row.Cells[10].Text.ToString();
            //GetDataEmploye();

        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            //txtNIK.Disabled = false;
            //txtFullname.Disabled = false;
            Fldemployee.Visible = true;
            txtEmail.Disabled = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            fldlistemployees.Visible = false;
            txtFullname.Disabled = true;
            ddlTitle.Disabled = true;
            ddlDiv.Disabled = true;
            ddlSection.Disabled = true;
            divBtnCancel.Visible = true;

            menu.Value = "New";
            //GetDataEmploye();

        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {


            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection Con = new SqlConnection(path))
            {
                Con.Open();
                using (SqlCommand sqlcomm = new SqlCommand("sp_IT_STOCK_Employees", Con))
                {
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SearchEmployee");
                    sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value.ToString().Trim());



                    using (SqlDataReader reader = sqlcomm.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                
                                //Response.Write("Ditemukan: " + reader["fullname"].ToString());

                                txtFullname.Value = reader["fullname"].ToString();
                                ddlTitle.Value = reader["tittle"].ToString();
                                ddlDiv.Value = reader["division"].ToString();
                                ddlSection.Value = reader["section"].ToString();
                                ddlStatus.Value = reader["status"].ToString();
                                hlbemployeeHRISID.Value = reader["id"].ToString();

                                // Show and disable fields
                                Fldemployee.Visible = true;
                                txtEmail.Disabled = false;
                                



                                if (menu.Value == "New")
                                {
                                    divBtnSave.Visible = true;
                                    divBtnUpdate.Visible = false;
                                    divBtnCancel.Visible = true;
                                }
                                else
                                {

                                    divBtnSave.Visible = false;
                                    divBtnUpdate.Visible = true;
                                    divBtnCancel.Visible = true;
                                }

                            
                               
                                fldlistemployees.Visible = false;

                                txtFullname.Disabled = true;
                                ddlTitle.Disabled = true;
                                ddlDiv.Disabled = true;
                                ddlSection.Disabled = true;
                            }
                        }
                        else
                        {
                           
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckEmployee();", true);

                                
                                Fldemployee.Visible = true;
                                txtEmail.Disabled = false;
                                divBtnSave.Visible = true;
                                divBtnUpdate.Visible = false;
                                fldlistemployees.Visible = false;

                                txtFullname.Disabled = true;
                                ddlTitle.Disabled = true;
                                ddlDiv.Disabled = true;
                                ddlSection.Disabled = true;
                        }
                    }


                }
            }

        }

    }

}