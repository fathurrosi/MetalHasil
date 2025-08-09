using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Windows.Forms;

using System.Text.RegularExpressions;
using MetalHasil.Dto;
using MetalHasil.Dta;

namespace MetalHasil.Logic
{
    public class MonthHelper
    {
        public MonthHelper(int id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
        public int ID { get; set; }
        public string Name { get; set; }
    }
    public class SQL
    {
        public const string DATE_FORMART = "%Y-%m-%d";
    }

    public class Utilities
    {
        public static string KEY_EDIT_USER { get { return GetText("EDIT_USER"); } }
        public static string KEY_ADD_USER { get { return GetText("ADD_USER"); } }
        public static string KEY_EDIT_ROLE { get { return GetText("EDIT_ROLE"); } }
        public static string KEY_ADD_ROLE { get { return GetText("ADD_ROLE"); } }
        public static string KEY_EDIT_MENU { get { return GetText("EDIT_MENU"); } }
        public static string KEY_ADD_MENU { get { return GetText("ADD_MENU"); } }
        public static string KEY_EDIT_Privilege { get { return GetText("EDIT_Privilege"); } }
        public static string KEY_ADD_Privilege { get { return GetText("ADD_Privilege"); } }


        public static decimal GetBuyPricePerClass(Catalog item, string level)
        {
            decimal result = 0;
            if (item == null) return result;
            switch (level)
            {
                case "1": result = item.bp_1; break;
                case "2": result = item.bp_2; break;
                case "3": result = item.bp_3; break;
                case "4": result = item.bp_4; break;
                case "5": result = item.bp_5; break;
                default: result = item.bp_1; break;
            }
            return result;
        }

        public static decimal GetSellPricePerClass(Catalog item, string level)
        {
            decimal result = 0;
            if (item == null) return result;
            switch (level)
            {
                case "1": result = item.sp_1; break;
                case "2": result = item.sp_2; break;
                case "3": result = item.sp_3; break;
                case "4": result = item.sp_4; break;
                case "5": result = item.sp_5; break;
                default: result = item.sp_1; break;
            }
            return result;
        }

        private static List<Language> langList = new List<Language>();
        public static void Clear()
        {
            langList.Clear();
        }
        public static string GetText(string key)
        {
            string label = key;
            key = key.Trim().ToLower();
            if (langList.Count == 0)
            {
                langList = LanguageItem.GetAll();
            }
            Language lang = langList.Where(t => t.ID == key).FirstOrDefault();
            if (lang != null) label = lang.Label;
            return label;
        }
        public static List<MonthHelper> GetAllMonth()
        {
            string[] months = new string[] { "Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember" };

            List<MonthHelper> list = new List<MonthHelper>();
            for (int i = 1; i <= months.Length; i++)
            {
                list.Add(new MonthHelper(i, months[i - 1]));
            }
            return list;
        }
        /// <summary>
        /// input format 10,000.32
        /// output format 10000,32
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static string ToString(decimal d)
        {
            return d.ToString(FORMAT_Money);
            //return sTemp.Replace(",", "");
        }

        public static string ToString(decimal d, string format)
        {
            return d.ToString(format);
            //return sTemp.Replace(",", "");
        }

        public static decimal ToDecimal(string p)
        {
            //string sTemp = p.Replace(",", ".");
            decimal dTemp = 0;
            decimal.TryParse(p, out dTemp);
            return dTemp;
        }
        public static string ToIndonesiaFormatStrukBesar(DateTime date)
        {
            string[] day = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jum\'at", "Sabtu" };
            string[] month = { "Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "Nopember", "Desember" };

            string today = day[(int)date.DayOfWeek];
            string this_month = month[date.Month - 1];
            string full_date = string.Format("{0}, {1} {2} {3}", "Jakarta", date.Day, this_month, date.Year);
            return full_date;
        }
        public static string ToIndonesiaFormat(DateTime date)
        {
            string[] day = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jum\'at", "Sabtu" };
            string[] month = { "Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "Nopember", "Desember" };

            string today = day[(int)date.DayOfWeek];
            string this_month = month[date.Month - 1];
            string full_date = string.Format("{0}, {1} {2} {3}", today, date.Day, this_month, date.Year);
            return full_date;
        }

        public static string ToString(DateTime date)
        {

            return date == null ? "" : date.ToString(FORMAT_Date);
        }

        public static string ThousandSeparator
        {
            get
            {

                return Config.GetThousandSeparator();
            }
        }

        public static string CommaSeparator
        {
            get
            {

                return Config.GetCommaSeparator();
            }
        }

        public static bool IsValidNumberWithComma(object sender, char keyChar)
        {
            string separator = Utilities.CommaSeparator;
            if ((Keys)keyChar == Keys.Back)
                return true;
            else if (char.IsNumber(keyChar))
                return true;
            else if (string.Format("{0}", keyChar) == separator)
            {
                TextBox tb = (TextBox)sender;
                string[] temps = tb.Text.Split(char.Parse(separator));
                //hanya boleh satu tanda titik
                if (temps.Length > 1) return false;
                return true;
            }

            return false;
        }

        public static bool IsValidNumber(char keyChar)
        {
            if ((Keys)keyChar == Keys.Back)
                return true;
            else if (char.IsNumber(keyChar))
                return true;
            //else if (string.Format("{0}", keyChar) == ",") return true;

            return false;
        }
        public static DialogResult ShowInformation(string text)
        {
            return MessageBox.Show(text, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static DialogResult ShowValidation(string text)
        {
            return MessageBox.Show(text, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public const string FORMAT_Date = "dd MMM yyyy";
        public const string FORMAT_DateTime = "dd MMM yyyy HH:mm:ss";
        public const string FORMAT_DateTime_Flat = "yyyyMMddHHmmss";
        public const string FORMAT_Date_Flat = "ddMMyyyy";
        public const string FORMAT_Money = "N0";

        public static string FormatToMoney(decimal? money)
        {
            //id-ID

            return !money.HasValue ? 0.ToString() : string.Format("{0:N0}", money);
        }

        public static bool IsSuperAdmin()
        {
            List<Role> roleList = Utilities.CurrentUser.Roles;
            return roleList.Where(t => string.Format("{0}", t.Name).Replace(" ", "").ToLower() == Config.GetSuperAdmin()).Count() > 0;
        }

        public static Image GetImage(Stream stream)
        {
            return Image.FromStream(stream);
        }

        public static byte[] GetBytes(Image image)
        {
            return (byte[])(new ImageConverter()).ConvertTo(image, typeof(byte[]));
        }

        public static byte[] StreamToBytes(Stream input)
        {
            using (var ms = new MemoryStream())
            {
                input.CopyTo(ms);
                return ms.ToArray();
            }
        }

        public static Image BytesToImage(byte[] bytes)
        {
            Image result =null;
            try
            {

                if (bytes == null) return null;
                MemoryStream ms = new MemoryStream(bytes);
                result= Image.FromStream(ms);
            }
            catch (Exception)
            {                
                //throw;
            }

            return result;
        }

        public static Bitmap Resize(byte[] bytes, Size size)
        {
            int newWidth;
            int newHeight;
            Image img = BytesToImage(bytes);
            int originalWidth = img.Width;
            int originalHeight = img.Height;
            float percentWidth = (float)size.Width / (float)originalWidth;
            float percentHeight = (float)size.Height / (float)originalHeight;
            float percent = percentHeight < percentWidth ? percentHeight : percentWidth;
            newWidth = (int)(originalWidth * percent);
            newHeight = (int)(originalHeight * percent);

            return new Bitmap(img, newWidth, newHeight);
        }

        public static Bitmap Resize(Stream stream, int width, int height)
        {
            int newWidth;
            int newHeight;
            Image img = Image.FromStream(stream);
            int originalWidth = img.Width;
            int originalHeight = img.Height;
            float percentWidth = (float)width / (float)originalWidth;
            float percentHeight = (float)height / (float)originalHeight;
            float percent = percentHeight < percentWidth ? percentHeight : percentWidth;
            newWidth = (int)(originalWidth * percent);
            newHeight = (int)(originalHeight * percent);

            return new Bitmap(img, newWidth, newHeight);
        }

        private static string ConvertImageToBase64(Image image,
 System.Drawing.Imaging.ImageFormat format)
        {
            byte[] imageArray;

            using (System.IO.MemoryStream imageStream = new System.IO.MemoryStream())
            {
                image.Save(imageStream, format);
                imageArray = new byte[imageStream.Length];
                imageStream.Seek(0, System.IO.SeekOrigin.Begin);
                imageStream.Read(imageArray, 0, (int)imageStream.Length);
            }

            return Convert.ToBase64String(imageArray);
        }
        public static string ImageToBase64(Image image,
 System.Drawing.Imaging.ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                image.Save(ms, format);
                byte[] imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }


        public static string CorrectFormat(string textValue)
        {
            //string separator = CommaSeparator;
            //string[] temps = textValue.Split(char.Parse(separator));

            decimal decTemp = 0;
            decimal.TryParse(textValue, out decTemp);
            //if (temps.Length > 1 && temps[1].Length == 0)
            //{
            //    return string.Format("{0}{1}", ToString(decTemp), separator);
            //}
            //else
            //{
            return ToString(decTemp);
            //}
        }

        public static string CorrectFormat(string textValue, string format)
        {
            //string[] temps = textValue.Split('.');
            //string temp = string.Empty;
            //if (temps.Length == 1)
            //    temp = temps[0];
            //else if (temps.Length > 1)
            //    temp = string.Format("{0},{1}", temps[0], Utilities.Crop(temps[1], 2));

            decimal decTemp = 0;
            decimal.TryParse(textValue, out decTemp);

            return ToString(decTemp, format);
        }


        public static string RawNumberFormat(string textValue)
        {
            //textValue = Regex.Replace(textValue, "^[0-9]", string.Empty);

            textValue = textValue.Replace(Utilities.ThousandSeparator, string.Empty);
            return textValue;
        }
        public static string Crop(string text, int length)
        {
            if (text == null) text = string.Empty;
            if (text.Length > length)
            {
                text = text.Substring(0, length);
            }
            return text;
        }
        //Return a hardware identifier
        private static string identifier(string wmiClass, string wmiProperty)
        {
            string result = "";
            System.Management.ManagementClass mc =
  new System.Management.ManagementClass(wmiClass);
            System.Management.ManagementObjectCollection moc = mc.GetInstances();
            foreach (System.Management.ManagementObject mo in moc)
            {
                //Only get the first one
                if (result == "")
                {
                    try
                    {
                        result = mo[wmiProperty].ToString();
                        break;
                    }
                    catch
                    {
                    }
                }
            }
            return result;
        }
        public static string GetDiskId()
        {
            return identifier("Win32_DiskDrive", "Model")
            + identifier("Win32_DiskDrive", "Manufacturer")
            + identifier("Win32_DiskDrive", "Signature")
            + identifier("Win32_DiskDrive", "TotalHeads");
        }
        //Motherboard ID
        public static string GetBaseId()
        {
            return identifier("Win32_BaseBoard", "Model")
            + identifier("Win32_BaseBoard", "Manufacturer")
            + identifier("Win32_BaseBoard", "Name")
            + identifier("Win32_BaseBoard", "SerialNumber");
        }
        //Primary video controller ID
        private static string videoId()
        {
            return identifier("Win32_VideoController", "DriverVersion")
            + identifier("Win32_VideoController", "Name");
        }
        //First enabled network card ID
        //    private static string macId()
        //    {
        //        return identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
        //    }
        public static string GetComputerName()
        {
            var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
            return hostEntry.HostName;
        }

        public static string cpuId()
        {
            //Uses first CPU identifier available in order of preference
            //Don't get all identifiers, as it is very time consuming
            string retVal = identifier("Win32_Processor", "UniqueId");
            if (retVal == "") //If no UniqueID, use ProcessorID
            {
                retVal = identifier("Win32_Processor", "ProcessorId");
                if (retVal == "") //If no ProcessorId, use Name
                {
                    retVal = identifier("Win32_Processor", "Name");
                    if (retVal == "") //If no Name, use Manufacturer
                    {
                        retVal = identifier("Win32_Processor", "Manufacturer");
                    }
                    //Add clock speed for extra security
                    retVal += identifier("Win32_Processor", "MaxClockSpeed");
                }
            }
            return retVal;
        }
        //BIOS Identifier
        public static string biosId()
        {
            return identifier("Win32_BIOS", "Manufacturer")
            + identifier("Win32_BIOS", "SMBIOSBIOSVersion")
            + identifier("Win32_BIOS", "IdentificationCode")
            + identifier("Win32_BIOS", "SerialNumber")
            + identifier("Win32_BIOS", "ReleaseDate")
            + identifier("Win32_BIOS", "Version");
        }
        public static string GetIpAddress()
        {
            string IpAddress = string.Empty;
            var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var item in hostEntry.AddressList)
            {
                if (item.AddressFamily.ToString() == "InterNetwork")
                {
                    IpAddress = item.ToString();
                    break;
                }
            }

            return Utilities.Crop(IpAddress, 15);
        }


        public static string Username { get; set; }
        public static string DiskID { get; set; }
        public static string BaseID { get; set; }
        private static MetalHasil.Dto.User _CurrentUser;

        public static MetalHasil.Dto.User CurrentUser
        {
            get { return _CurrentUser == null ? new User() : _CurrentUser; }
            set { _CurrentUser = value; }
        }

        public static List<Privilege> PrivilegeList { get; set; }


    }
}
                                                                                        
