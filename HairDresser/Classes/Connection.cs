using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using ADODB;
using System.Threading;
using System.Windows.Forms;
using System.Xml;

namespace HairDresser.Classes
{
    class Connection
    {
        //Inside Class Connection
        //Add  4 Attr
        public static string LocalServerIP
        {
            get; set;
        }
        public static string LocalDBName
        {
            get; set;
        }

        public static string LocalUserName
        {
            get; set;
        }

        public static string LocalUserPWD
        {
            get; set;
        }
        public static string ServerIP
        {
            get; set;
        }

        public static string DBName
        {
            get; set;
        }
       
        public static string UserName
        {
            get; set;
        }

        public static string UserPWD
        {
            get; set;
        }

        public static int TimeOut
        {
            get; set;
        }

        public static string UserDBSQL
        {
            get; set;
        }
        public static string NameBranch
        {
            get; set;
        }
        public static string connection_string
        {
            get; set;
        }
        // Add New Function
        public static void WriteIni()
        {
            string Path = Application.StartupPath + "\\db\\data.xml";
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(Path);

            XmlNodeList aNodes = xmlDoc.SelectNodes("DBConnection");
            foreach (XmlNode xnode in aNodes)
            {
                xnode.SelectSingleNode("ServerIP").InnerText = ServerIP;
                xnode.SelectSingleNode("LocalServerIP").InnerText = LocalServerIP;
                xnode.SelectSingleNode("DataBaseName").InnerText = DBName;
                xnode.SelectSingleNode("LocalDataBaseName").InnerText = LocalDBName;
                xnode.SelectSingleNode("UserSqlServer").InnerText = UserDBSQL;
                xnode.SelectSingleNode("NameBranch").InnerText = NameBranch;
            }
            xmlDoc.Save(Path);
        }

        //Update Function
        public static void ReadIni()
        {
            string Path = Application.StartupPath + "\\db\\data.xml";
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(Path);
            foreach (XmlNode xnode in xmlDoc.SelectNodes("DBConnection"))
            {
                ServerIP = xnode.SelectSingleNode("ServerIP").InnerText;
                DBName = xnode.SelectSingleNode("DataBaseName").InnerText;
                NameBranch = xnode.SelectSingleNode("NameBranch").InnerText;
                UserDBSQL = xnode.SelectSingleNode("UserSqlServer").InnerText;
                UserName = UserDBSQL;//"sa";
               // UserPWD = "p@ssw0RD";
                UserPWD = "cg_as_01&XX";

                LocalServerIP = xnode.SelectSingleNode("LocalServerIP").InnerText;
                LocalDBName = xnode.SelectSingleNode("LocalDataBaseName").InnerText;
                LocalUserName = "";
                LocalUserPWD = "";
            }
        }

        public static SqlConnection Connect()
        {
            SqlConnection con = new SqlConnection();
            try
            {

                connection_string = "data source=" + ServerIP + ";initial catalog=" + DBName + "  ;persist security info=False;user id='" + UserName + "';password='" + UserPWD + "';timeout=" + TimeOut.ToString() + " ";
                con.ConnectionString = connection_string;
                con.Open();
                User.CurrentSqlConn = con;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return con;
        }
        public static SqlConnection ConnectWithoutOpen()
        {
            SqlConnection con = new SqlConnection();
            try
            {
                con.ConnectionString = "data source=" + ServerIP + ";initial catalog=" + DBName + "  ;persist security info=False;user id='" + UserName + "';password='" + UserPWD + "';timeout=" + TimeOut.ToString() + " ";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return con;
        }
        public static ADODB.Connection ADoConnect()
        {

            ADODB.Connection cnnADO = new ADODB.Connection();
            try
            {
                cnnADO.ConnectionString = "PROVIDER=SQLOLEDB;data source=" + ServerIP + ";initial catalog=" + DBName + "  ;persist security info=False;user id='" + UserName + "';password='" + UserPWD + "' ";
                cnnADO.Open(cnnADO.ConnectionString, "", "", 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return cnnADO;
        }
    }
}
