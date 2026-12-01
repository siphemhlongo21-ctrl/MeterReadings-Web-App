using MeterReadings.Models;
using MeterReadings.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace MeterReadings.Helpers
{
    public static class DocumentManagementHelper
    {
        /// <summary>
        /// Downloads the file from SharePoint.
        /// </summary>
        /// <param name="address">The SharePoint Address</param>
        /// <returns></returns>
        public static async Task<SharePointDocument> DownloadFile(string address)
        {
            string sharePointApiBaseUrl = ConfigurationManager.AppSettings["SharePointApiBaseUrl"];
            try
            {
                HttpClient client = new HttpClient();
                //L.M.20240606 - Encoded Url to handle special charecters on the filename.
                address = HttpUtility.UrlEncode(address, Encoding.UTF8);
                string url = $"{sharePointApiBaseUrl}/api/dms-engine/download?sharePointAddress={address}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);

                var result = await client.SendAsync(request);
                result.EnsureSuccessStatusCode();

                StreamReader loResponseStream = new StreamReader(result.Content.ReadAsStreamAsync().Result, Encoding.UTF8);
                string response_from_server = loResponseStream.ReadToEnd();

                var response = JsonConvert.DeserializeObject<SharePointDocument>(response_from_server);
                return response;
            }
            catch (Exception ex)
            {
                //TODO: Log Error
                return new SharePointDocument { ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// Uploads a document to a SharePoint server using the specified document details.
        /// </summary>
        /// <remarks>This method sends the document data as a JSON payload to the SharePoint server's
        /// upload API.  Ensure that the SharePoint API base URL is correctly configured in the application settings 
        /// under the key <c>SharePointApiBaseUrl</c>.</remarks>
        /// <param name="document">The document to upload, represented as a <see cref="DocumentViewModel"/>.  This must contain all necessary
        /// metadata and content for the upload.</param>
        /// <returns>A <see cref="SharePointDocument"/> object containing the details of the uploaded document,  including its
        /// unique identifier and any additional metadata. If the upload fails,  the returned object will have a
        /// <c>DocumentId</c> of "-1" and an <c>ErrorMessage</c> describing the error.</returns>
        public static async Task<SharePointDocument> UploadFile(DocumentViewModel document)
        {
            string sharePointApiBaseUrl = ConfigurationManager.AppSettings["SharePointApiBaseUrl"];
            if (string.IsNullOrEmpty(sharePointApiBaseUrl))
                throw new Exception("Invalid or missing SharePoint API Base Url.");
            string sharePointSite = ConfigurationManager.AppSettings["SharePointSite"];
            if (string.IsNullOrEmpty(sharePointSite))
                throw new Exception("Invalid or missing SharePoint Site.");
            string sharePointDocumentLibrary = ConfigurationManager.AppSettings["SharePointDocumentLibary"];
            if (string.IsNullOrEmpty(sharePointDocumentLibrary))
                throw new Exception("Invalid or missing SharePoint Document Libary.");
            try
            {
                HttpClient client = new HttpClient();
                string url = $"{sharePointApiBaseUrl}/api/dms-engine/upload";

                document.SharePointSite = sharePointSite;
                document.SharePointLibrary = sharePointDocumentLibrary;
                document.IsSharePointOnline = false;
                string jsonData = JsonConvert.SerializeObject(document);

                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var result = await client.PostAsync(url, content);
                result.EnsureSuccessStatusCode();

                StreamReader loResponseStream = new StreamReader(result.Content.ReadAsStreamAsync().Result, Encoding.UTF8);
                string response_from_server = loResponseStream.ReadToEnd();

                var response = JsonConvert.DeserializeObject<SharePointDocument>(response_from_server);

                return response;
            }
            catch (Exception ex)
            {
                return new SharePointDocument { DocumentId = "-1", ErrorMessage = ex.Message };
            }
        }

        public static Task DeleteDocument(string documentUrl)
        {
            try
            {
                using(HttpClient client= new HttpClient())
                {
                    string sharePointApiBaseUrl = ConfigurationManager.AppSettings["SharePointApiBaseUrl"];
                    if (string.IsNullOrEmpty(sharePointApiBaseUrl))
                        throw new Exception("Invalid or missing SharePoint API Base Url.");

                    string url = $"{sharePointApiBaseUrl}/api/dms-engine/delete?documentUrl={HttpUtility.UrlEncode(documentUrl)}";
                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    var result = client.SendAsync(request).Result;
                    result.EnsureSuccessStatusCode();
                    return Task.CompletedTask;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}