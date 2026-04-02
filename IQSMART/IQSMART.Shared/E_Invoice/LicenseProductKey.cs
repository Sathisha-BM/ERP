using IQSMART.Shared.E_Invoice.E_InvoiceHelper;
using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.E_Invoice
{
    public class LicenseProductKey: ILicenseProductKey
    {
        IDictionary<string, string> decryptedDictionary;


        public LicenseProductKey(string productKey)
        {
            decryptedDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(Decrypt(productKey));

        }

        public static string Decrypt(string base64EncryptedData)
        {
            string encryptKey = "VxJj2VVb/c5z6wIEuKEpC9dEw6BU4NUngl0ajF27kTM=";
            string encryptiv = "DXv+We6MtMadzJ4H6Qylqw==";
            byte[] encryptedData = Convert.FromBase64String(base64EncryptedData);
            byte[] key = Convert.FromBase64String(encryptKey);
            byte[] iv = Convert.FromBase64String(encryptiv);
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (MemoryStream ms = new MemoryStream(encryptedData))
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
        private bool CheckForNoOfDays(string endDate, out int noOfDays)
        {
            noOfDays = 0;

            if (!string.IsNullOrWhiteSpace(endDate))
            {
                DateTime startDate = DateTime.Today;

                string[] formats =
                {
                     "dd-MM-yyyy HH:mm:ss",
                     "dd-MM-yyyy",
                     "yyyy-MM-dd HH:mm:ss",
                     "yyyy-MM-dd"
                 };

                if (!DateTime.TryParseExact(
                        endDate.Trim(),
                        formats,
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime parsedDate))
                {
                    throw new Exception($"Invalid EndDate format: {endDate}");
                }

                TimeSpan difference = parsedDate - startDate;
                noOfDays = (int)difference.TotalDays;
            }

            return noOfDays > 0;
        }

        public async Task<bool> IsValidProductKey()
        {
            try
            {
                if (decryptedDictionary != null)
                {
                    if (decryptedDictionary.TryGetValue("EndDate", out var endDate))
                    {
                        if (!CheckForNoOfDays(endDate, out var noOfDays))
                        {
                            throw new InvalidOperationException("Sorry!!! Evaluation of E-Invoice has been Expired! Please contact Bhargavi Soft-Tech Pvt Ltd: +91-9844046791, 8660821782, BHARGAVI SOFT-TECH PVT LTD");
                            //await _js.ToastrWarning("Sorry!!! Evaluation of E-Invoice has been Expired! Please contact Bhargavi Soft-Tech Pvt Ltd: +91-9844046791, 8660821782, BHARGAVI SOFT-TECH PVT LTD");
                            //return false;
                        }
                        else if (noOfDays < 7)
                        {
                            throw new InvalidOperationException("E-Invoice License is going to expire in {noOfDays} days, Please contact: +91-9844046791, 8660821782, BHARGAVI SOFT-TECH PVT LTD");
                            //await _js.ToastrWarning($"E-Invoice License is going to expire in {noOfDays} days, Please contact: +91-9844046791, 8660821782, BHARGAVI SOFT-TECH PVT LTD");
                        }
                    }
                }
                return true;

            }
            catch (InvalidOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<AuthEinvoice> GetUserName()
        {
            if (decryptedDictionary != null)
            {
                if (decryptedDictionary.TryGetValue("username", out var username) && decryptedDictionary.TryGetValue("password", out var password))
                {
                    return new AuthEinvoice { UserName = username, Password = password };
                }
            }
            //await _js.ToastrWarning($"User Name or Password not correct in the license key Please contact: +91-9844046791, 8660821782, BHARGAVI SOFT-TECH PVT LTD");
            Environment.Exit(1);
            return null;
        }

        public async Task<AuthEWay> GetUserNameEway()
        {
            if (decryptedDictionary != null)
            {
                if (decryptedDictionary.TryGetValue("username", out var username) && decryptedDictionary.TryGetValue("password", out var password))
                {
                    //return new AuthEWay { };
                    return new AuthEWay { UserName = username, Password = password };
                }
            }
            //await _js.ToastrWarning($"User Name or Password not correct in the license key Please contact: +91-9844046791, 8660821782, BHARGAVI SOFT-TECH PVT LTD");
            Environment.Exit(1);
            return null;
        }

    }
}
