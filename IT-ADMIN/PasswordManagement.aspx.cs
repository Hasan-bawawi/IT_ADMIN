using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class PasswordManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            if (Session["level_user"].ToString() == "USER")
            {
                Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
            }

            if (!IsPostBack)
            {
                GetDataManagePassword();
            }
        }

        protected void GetDataManagePassword()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ManagementPassword";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableManagePassword.DataSource = dtb;
            TableManagePassword.DataBind();

            TableManagePassword.Columns[1].Visible = false;
            TableManagePassword.Columns[4].Visible = false;

            TableManagePassword.UseAccessibleHeader = true;
            TableManagePassword.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewManagePasswordNew').modal();", true);
            GetDataManagePassword();
            
            txtCreateByNew.Value = Session["Fullname"].ToString();
            txtCreateDateNew.Value = DateTime.Now.ToString();
            txtModifiedByNew.Value = Session["Fullname"].ToString();
            txtModifiedDateNew.Value = DateTime.Now.ToString();
        }

        protected void TableManagePassword_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableManagePassword_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewManagePassword').modal();", true);
            GetDataManagePassword();
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            txtDeviceName.Value = row.Cells[2].Text.ToString();
            txtUsername.Value = row.Cells[3].Text.ToString();
            //txtPassword.Attributes.Add("value", row.Cells[4].Text.ToString());
            txtPassword.Attributes.Add("value", DecryptCipherTextToPlainText(row.Cells[4].Text.ToString()));
            txtPassword.Attributes["type"] = "text";
            txtExpiredDate.Value = row.Cells[7].Text.ToString();
            lblNamaBranch.Text = row.Cells[8].Text.ToString();
            txtCreateBy.Value = row.Cells[9].Text.ToString();
            txtCreateDate.Value = row.Cells[10].Text.ToString();
            txtModifiedBy.Value = row.Cells[11].Text.ToString();
            txtModifiedDate.Value = row.Cells[12].Text.ToString();
            hlbID.Text = row.Cells[1].Text.ToString();

        }

        #region OLDCODE
        //private string Encrypt(string clearText)
        //{
        //    int mod4 = clearText.Length % 4;

        //    if (mod4 > 0)
        //    {
        //        clearText += new string('=', 4 - mod4);
        //    }

        //    string EncryptionKey = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";
        //    byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(clearBytes, 0, clearBytes.Length);
        //                cs.Close();
        //            }
        //            clearText = Convert.ToBase64String(ms.ToArray());
        //        }
        //    }
        //    return clearText;
        //}
        //private string Decrypt(string clearText)
        //{
        //    //clearText = clearText.Replace(" ", "+");
        //    //int mod4 = clearText.Length % 4;
        //    //if (mod4 > 0)
        //    //{
        //    //    clearText += new string('=', 4 - mod4);
        //    //}

        //    int mod4 = clearText.Length % 4;

        //    if (mod4 > 0)
        //    {
        //        clearText += new string('=', 4 - mod4);
        //    }

        //    //string EncryptionKey = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";
        //    //byte[] clearBytes = Convert.FromBase64String(clearText);
        //    //using (Aes encryptor = Aes.Create())
        //    //{
        //    //    Rfc2898DeriveBytes pdb = new
        //    //        Rfc2898DeriveBytes(EncryptionKey, new byte[]
        //    //        { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //    //    encryptor.Key = pdb.GetBytes(32);
        //    //    encryptor.IV = pdb.GetBytes(16);
        //    //    using (MemoryStream ms = new MemoryStream())
        //    //    {
        //    //        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
        //    //        {
        //    //            cs.Write(clearBytes, 0, clearBytes.Length);
        //    //            cs.Close();
        //    //        }
        //    //        clearText = Encoding.Unicode.GetString(ms.ToArray());
        //    //    }
        //    //}
        //    //return clearText;

        //    if (clearText == null || clearText.Length <= 0)
        //        throw new ArgumentNullException("plainText");

        //    String key = "0102030405060708";
        //    String iv = "1020304050607080";

        //    if (key == null || key.Length <= 0)
        //        throw new ArgumentNullException("Key");

        //    if (iv == null || iv.Length <= 0)
        //        throw new ArgumentNullException("IV");

        //    byte[] bytearraytodecrypt = Convert.FromBase64String(clearText);

        //    AesCryptoServiceProvider keydecrypt = new AesCryptoServiceProvider();
        //    keydecrypt.BlockSize = 128;
        //    keydecrypt.KeySize = 128;
        //    keydecrypt.Key = System.Text.Encoding.UTF8.GetBytes(key);
        //    keydecrypt.IV = System.Text.Encoding.UTF8.GetBytes(iv);
        //    keydecrypt.Padding = PaddingMode.PKCS7;
        //    keydecrypt.Mode = CipherMode.CBC;

        //    ICryptoTransform crypto1 = keydecrypt.CreateDecryptor(keydecrypt.Key, keydecrypt.IV);

        //    byte[] returnbytearray = crypto1.TransformFinalBlock(bytearraytodecrypt, 0, bytearraytodecrypt.Length);
        //    crypto1.Dispose();
        //    return System.Text.Encoding.UTF8.GetString(returnbytearray);

        //}

        //private string Decrypt(string cipherText)
        //{
        //    cipherText = cipherText.Replace("-", "+");
        //    cipherText = cipherText.Replace(" ", "+");
        //    int mod4 = cipherText.Length % 4;
        //    if (mod4 > 0)
        //    {
        //        cipherText += new string('=', 4 - mod4);
        //    }
        //    //if (cipherText.Length % 4 > 0)
        //    //{
        //    //    cipherText = cipherText.PadRight(cipherText.Length + 4 - cipherText.Length % 4, '=');
        //    //}

        //    string EncryptionKey = "MAKV2SPBNI99212";
        //    byte[] cipherBytes = Convert.FromBase64String(cipherText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        encryptor.Mode = CipherMode.CBC;
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(cipherBytes, 0, cipherBytes.Length);
        //                cs.Close();
        //                cs.FlushFinalBlock();
        //            }
        //            cipherText = Encoding.Unicode.GetString(ms.ToArray());
        //        }
        //    }

        //    return cipherText;
        //    //cipherText = cipherText.Replace("-", "+");
        //    //cipherText = cipherText.Replace(" ", "+");

        //    //int mod4 = cipherText.Length % 4;
        //    //if (mod4 > 0)
        //    //{
        //    //    cipherText += new string('=', 4 - mod4);
        //    //}

        //    //System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
        //    //System.Text.Decoder utf8Decode = encoder.GetDecoder();

        //    //byte[] todecode_byte = Convert.FromBase64String(cipherText);
        //    //int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        //    //char[] decoded_char = new char[charCount];
        //    //utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        //    //string result = new String(decoded_char);

        //    //return result;
        //}

        //private string Encrypt(string clearText)
        //{
        //    string EncryptionKey = "MAKV2SPBNI99212";
        //    byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.IV = pdb.GetBytes(16);
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
        //            {
        //                cs.Write(clearBytes, 0, clearBytes.Length);
        //                cs.Close();
        //            }
        //            clearText = Convert.ToBase64String(ms.ToArray());
        //        }
        //    }
        //    return clearText;
        //}
        #endregion
        private const string SecurityKey = "BhbNMNMHuNAdj!@#$%^&&&^()_dJKASNAHmsJKJ12123128676936";

        public static string EncryptPlainTextToCipherText(string PlainText)
        {
            // Getting the bytes of Input String.
            byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();
            //Gettting the bytes from the Security Key and Passing it to compute the Corresponding Hash Value.
            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
            //De-allocatinng the memory after doing the Job.
            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();
            //Assigning the Security key to the TripleDES Service Provider.
            objTripleDESCryptoService.Key = securityKeyArray;
            //Mode of the Crypto service is Electronic Code Book.
            objTripleDESCryptoService.Mode = CipherMode.ECB;
            //Padding Mode is PKCS7 if there is any extra byte is added.
            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


            var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();
            //Transform the bytes array to resultArray
            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
            objTripleDESCryptoService.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        public static string DecryptCipherTextToPlainText(string CipherText)
        {
            // Check if the input string is null or empty
            if (string.IsNullOrEmpty(CipherText))
            {
                // Handle the case where CipherText is empty
                return "Invalid input: CipherText is empty";
            }

            // Remove any whitespace characters from the input string (optional)
            CipherText = CipherText.Replace(" ", "");

            byte[] toEncryptArray = Convert.FromBase64String(CipherText); /*FromBase64String*/
            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

            //Gettting the bytes from the Security Key and Passing it to compute the Corresponding Hash Value.
            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();
            //Assigning the Security key to the TripleDES Service Provider.
            objTripleDESCryptoService.Key = securityKeyArray;
            //Mode of the Crypto service is Electronic Code Book.
            objTripleDESCryptoService.Mode = CipherMode.ECB;
            //Padding Mode is PKCS7 if there is any extra byte is added.
            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

            var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();
            //Transform the bytes array to resultArray
            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            objTripleDESCryptoService.Clear();

            //Convert and return the decrypted data/byte into string format.
            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ManagementPassword";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@device_system", txtDeviceNameNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@username", txtUsernameNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@password", EncryptPlainTextToCipherText(txtPasswordNew.Value.Trim()));
            sqlcomm.Parameters.AddWithValue("@expired_date", txtExpiredDateNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text.Trim());
            sqlcomm.Parameters.AddWithValue("@createby", txtCreateByNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@create_date", txtCreateDateNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@modifiedby", txtModifiedByNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@modified_date", txtModifiedDateNew.Value.Trim());

            sqlcomm.ExecuteNonQuery();
            GetDataManagePassword();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            Con.Close();
           
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ManagementPassword";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@id", hlbID.Text.Trim());
            sqlcomm.Parameters.AddWithValue("@device_system", txtDeviceName.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@username", txtUsername.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@password", EncryptPlainTextToCipherText(txtPassword.Value.Trim()));
            sqlcomm.Parameters.AddWithValue("@expired_date", txtExpiredDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text.Trim());
            sqlcomm.Parameters.AddWithValue("@modifiedby", Session["Fullname"].ToString());

            sqlcomm.ExecuteNonQuery();
            GetDataManagePassword();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
            Con.Close();
        }

        protected void TableManagePassword_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int32 daytoexpired;
                daytoexpired = Convert.ToInt32(e.Row.Cells[6].Text.ToString());
                if (daytoexpired > 0)
                {
                    e.Row.Cells[6].Text = daytoexpired.ToString();
                }
                else
                {
                    e.Row.Cells[6].Text = "Has Expired";
                    e.Row.Cells[6].ForeColor = Color.Red;

                    e.Row.Cells[2].ForeColor = Color.Red;
                    e.Row.Cells[3].ForeColor = Color.Red;
                    e.Row.Cells[4].ForeColor = Color.Red;
                    e.Row.Cells[5].ForeColor = Color.Red;
                    e.Row.Cells[7].ForeColor = Color.Red;
                    e.Row.Cells[8].ForeColor = Color.Red;
                    e.Row.Cells[9].ForeColor = Color.Red;
                    e.Row.Cells[10].ForeColor = Color.Red;
                    e.Row.Cells[11].ForeColor = Color.Red;
                    e.Row.Cells[12].ForeColor = Color.Red;
                }
            }
        }

        protected void btnCloseModalNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("PasswordManagement.aspx");
        }
    }
}