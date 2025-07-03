using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Globalization;

namespace emQubeLibrary
{
    public class DataHelper
    {
        #region Declarations
        private SqlConnection _myConnection = null;     // The Connection object
        private SqlDataAdapter mySqlDataAdapter;        // The Sql Data Adapter object
        private SqlCommandBuilder mySqlCommandBuilder;  // The command builder object.
        #endregion

        #region  Private Constructor
        public DataHelper()
        {

        }
        #endregion

        #region Sql Connection Object
        private SqlConnection myConnection
        {
            get
            {
                _myConnection = new SqlConnection();
                _myConnection.ConnectionString = System.Configuration.ConfigurationManager.AppSettings.Get("ConnectionString");

                return _myConnection;
            }
        }
        #endregion

        #region Method to Get Data Table using SQL Command
        /// <summary>
        /// This method returns Data Table using T-Sql
        /// </summary>
        /// <param name="SqlCmd">string</param>
        /// <param name="Table_Name">string</param>
        /// <returns></returns>
        public DataTable GetDataTable(string SqlCmd, string Table_Name)
        {
            // The DataSet object
            DataTable myDataTable = new DataTable(Table_Name);

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();
                // Initialize SqlDataAdapter
                mySqlDataAdapter = new SqlDataAdapter(SqlCmd, myLocalConnection);

                //mySqlDataAdapter.SelectCommand = new SqlCommand(Sqlcmd, myConnection);
                mySqlDataAdapter.Fill(myDataTable);
            }
            return myDataTable;
        }
        #endregion

        #region Get Config Data
        public static string GetTagValue(string TagName)
        {
            return GetTagValue("~/Config.xml", TagName);
        }
        public static string GetTagValue(string ConfigFile, string TagName)
        {

            string xmlFileName = string.Empty;

            System.Data.DataSet configdata = new System.Data.DataSet();
            configdata.Locale = CultureInfo.InvariantCulture;
            try
            {
                xmlFileName = System.Web.HttpContext.Current.Server.MapPath(ConfigFile);
                configdata.ReadXml(xmlFileName);

                xmlFileName = configdata.Tables[0].Rows[0][TagName].ToString();
                configdata = null;
            }
            catch
            {
                try
                {
                    xmlFileName = System.IO.Path.GetFullPath(ConfigFile);
                    configdata.ReadXml(xmlFileName.Replace("~", ""));
                    xmlFileName = configdata.Tables[0].Rows[0][TagName].ToString();
                    configdata = null;
                }
                catch
                {
                    try
                    {
                        //xmlFileName = ConfigurationManager.AppSettings["configxmlpath"];
                        //configdata.ReadXml(xmlFileName);
                        //xmlFileName = configdata.Tables[0].Rows[0][TagName].ToString();
                        //configdata = null;
                        xmlFileName = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~"), ConfigFile);
                        configdata.ReadXml(xmlFileName);
                        xmlFileName = configdata.Tables[0].Rows[0][TagName].ToString();
                        configdata = null;
                    }
                    catch
                    {
                        xmlFileName = AppDomain.CurrentDomain.BaseDirectory;
                        configdata.ReadXml(xmlFileName + "/Config.xml");

                        xmlFileName = configdata.Tables[0].Rows[0][TagName].ToString();
                        configdata = null;


                    }
                }

            }

            return xmlFileName;

        }
        #endregion

        #region Method to get data table using Stored Procedure
        /// <summary>
        /// This method returns Data Table using Stored Procedure
        /// </summary>
        /// <param name="myCommand">sqlcommand</param>
        /// <param name="Table_Name">string</param>
        /// <returns></returns>
        public DataTable GetDataTable(SqlCommand myCommand, string Table_Name)
        {
            // The Data Table object
            DataTable myDataTable = new DataTable(Table_Name);

            // Initialize SqlDataAdapter
            mySqlDataAdapter = new SqlDataAdapter();

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();
                myCommand.Connection = myLocalConnection;
                mySqlDataAdapter.SelectCommand = myCommand;
                mySqlDataAdapter.Fill(myDataTable);
            }
            return myDataTable;
        }
        #endregion

        #region Method to Execute Sql Command using SqlCommand Object doesn't return anything
        /// <summary>
        /// This method executes Procedure and returns SqlCommand type object.
        /// </summary>
        /// <param name="myCommand">sqlcommand</param>
        public void Execute_Proc(SqlCommand myCommand)
        {
            int Rows_Affected;

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();
                myCommand.Connection = myLocalConnection;
                Rows_Affected = myCommand.ExecuteNonQuery();
            }
        }
        #endregion

        #region Method to Execute Stored Procedure Directly and returns no. of records affected
        /// <summary>
        /// This method executes Procedure and returns message and row count
        /// </summary>
        /// <param name="Procedure_Name">string</param>
        /// <returns></returns>
        public string Execute_Proc(string Procedure_Name)
        {
            int Rows_Affected;

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();
                SqlCommand myCommand = new SqlCommand(Procedure_Name, myLocalConnection);
                Rows_Affected = myCommand.ExecuteNonQuery();
            }
            return (Rows_Affected + " Record successfully updated");
        }
        #endregion

        #region Method to Execute Sql Command using SqlCommand Object returns no. of row(s) affected
        /// <summary>
        /// This method executes Procedure and returns affected row count.
        /// </summary>
        /// <param name="myCommand"></param>
        /// <returns></returns>
        public string Execute_ProcNReturn(SqlCommand myCommand)
        {
            int Rows_Affected;

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();
                myCommand.Connection = myLocalConnection;
                Rows_Affected = myCommand.ExecuteNonQuery();
            }
            return (Rows_Affected + " Record successfully updated");
        }
        #endregion

        #region Method to Execute Sql Command using script and returns no. of row(s) affected
        /// <summary>
        /// This method executes given Update/Delete T-Sql and returns affected row count.
        /// </summary>
        /// <param name="Sqlcmd">string</param>
        /// <returns></returns>
        public string Execute_Sql(string Sqlcmd)
        {
            try
            {
                int Rows_Affected;

                using (SqlConnection myLocalConnection = myConnection)
                {
                    myLocalConnection.Open();

                    // The SqlCommand object
                    SqlCommand myCommand = new SqlCommand(Sqlcmd, myLocalConnection);
                    Rows_Affected = myCommand.ExecuteNonQuery();
                }
                return (Rows_Affected + " Record successfully updated");
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion

        #region Method to execute Table Synchronizer
        /// <summary>
        /// This method reconcile (insert/update/delete) Data Table into database 
        /// </summary>
        /// <param name="myDataTable">DataTable</param>
        public void DBSynchronizer(DataTable myDataTable)
        {

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();

                mySqlDataAdapter = new SqlDataAdapter("Select * from " + myDataTable.TableName, myLocalConnection);

                // Create command builder. This line automatically generates the update commands for you, so you don't 
                // have to provide or create your own.
                mySqlCommandBuilder = new SqlCommandBuilder(mySqlDataAdapter);

                //Update Database with SqlDataAdapter
                mySqlDataAdapter.Update(myDataTable);
            }
        }
        #endregion

        #region Method to execute Table Synchronizer and if fails error message is sent to the ref
        public void DBSynchronizer(DataTable myDataTable, ref string ErrorMessages)
        {
            ErrorMessages = "";

            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();

                mySqlDataAdapter = new SqlDataAdapter("Select * from " + myDataTable.TableName, myLocalConnection);
                // Create command builder. This line automatically generates the update commands for you, so you don't 
                // have to provide or create your own.
                mySqlCommandBuilder = new SqlCommandBuilder(mySqlDataAdapter);


                try
                {
                    //Update Database with SqlDataAdapter
                    mySqlDataAdapter.Update(myDataTable);
                }
                catch (SqlException e)
                {
                    for (int i = 0; i < e.Errors.Count; i++)
                    {
                        ErrorMessages += "Index #" + i + " " +
                            "Number: " + e.Errors[i].Number.ToString() + " " +
                            "Message: " + e.Errors[i].Message + " " +
                            "LineNumber: " + e.Errors[i].LineNumber + " " +
                            "Source: " + e.Errors[i].Source + " " +
                            "Procedure: " + e.Errors[i].Procedure + " ";
                    }
                }

                catch (InvalidOperationException e)
                {
                    ErrorMessages = e.Message;
                }
            }
        }
        #endregion

        #region Method to create datatable from string
        /// <summary>
        /// This method creates datatable from the field list user passes
        /// </summary>
        /// <param name="FieldList">string</param>
        /// returns dtMyTable
        public DataTable CreateDatatTable(string FieldList)
        {
            DataTable dtMyTable = new DataTable();
            string[] arrFields = FieldList.Split(new char[] { ',' });
            for (int i = 0; i < arrFields.Length; i++)
            {
                dtMyTable.Columns.Add(arrFields.GetValue(i).ToString());
            }
            return dtMyTable;
        }
        #endregion

        #region Method to Get Data Table using SQL Command
        /// <summary>
        /// This method returns Data Table using T-Sql
        /// </summary>
        /// <param name="SqlCmd">string</param>
        /// <param name="Table_Name">string</param>
        /// <returns></returns>
        public void InsertIntoDataTable(string SqlCmd)
        {  
            using (SqlConnection myLocalConnection = myConnection)
            {
                myLocalConnection.Open();              
                SqlCommand myCommand = new SqlCommand(SqlCmd, myLocalConnection);
                myCommand.ExecuteNonQuery();
            }      
            
        }
        #endregion
    }
}
