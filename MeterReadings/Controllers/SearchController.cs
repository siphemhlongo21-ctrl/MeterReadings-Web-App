using MeterReadings.DAL;
using MeterReadings.DMS;
using MeterReadings.Helpers;
using MeterReadings.Models;
using RestClient.Net.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using MeterReadings.ViewModels;
using System.Text;
using MeterReadings.Constants;

namespace MeterReadings.Controllers
{
    public class SearchController : Controller
    {
        JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
        // GET: Search
        public ActionResult UploadDocument(string fileName, string fileType)
        {
            Upload_Response response;
            try
            {
                var DestinationLocation = "";
                if (Session["Water_ID"] != null)
                {
                    DestinationLocation = "9090";
                }
                Upload_Request request = new Upload_Request();

                request.sourceLocation = fileType;
                request.description = "";

                DestinationLocation = "9090";
                request.destinationLocation = DestinationLocation;
                var length = Request.Files[0].ContentLength;
                var length2 = Request.Files[0].FileName;
                var bytesP = new byte[length];
                Request.Files[0].InputStream.Read(bytesP, 0, length);
                Byte[] bytes = bytesP;

                var SourceLocation = "Evidence";

                DMSOperations SendDocumentUploadRequest = new DMSOperations();
                request.fileName = Request.Files[0].FileName;
                request.fileContent = bytes;
                request.sourceLocation = SourceLocation;
                request.description = "Readings";
                request.referenceNo = "MRWEB";

                response = SendDocumentUploadRequest.UploadDocument(request);
                if (response.optStatus == "SUCCESS")
                {

                    var dateUploaded = response.UpladDetails.UploadResult.creation_Date.Replace("T", " ");
                    dateUploaded = dateUploaded.Replace("Z", "");
                    response.UpladDetails.UploadResult.creation_Date = dateUploaded;

                    var DocumentLink = response.UpladDetails.UploadResult.link_url;
                    var reference_Number = response.UpladDetails.UploadResult.reference_Number;

                    Session["DocumentLink"] = DocumentLink;

                    Session["DocumentName"] = length2;
                }

                string result = javaScriptSerializer.Serialize(response);
                if (response.optStatus != "SUCCESS")
                {
                    return Json($"Error uploading document {response.optStatus}", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var error = ex.ToString();
                return Json(error, JsonRequestBehavior.AllowGet);
            }
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeleteDocument(string docName)
        {
            DeleteRequest DeleteRequest = new DeleteRequest();
            DeleteRequest.documentName = docName;
            DMSOperations DMS = new DMSOperations();
            var res = DMS.DeleteDocument(DeleteRequest);
            return Json(res, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> DeleteDocumentAsync(string documentUrl)
        {
            try
            {
                await DocumentManagementHelper.DeleteDocument(documentUrl);
                return Json(new { Success = true, Message = "Document deleted successfully." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { Success = false, Message = "Error deleting document." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> UploadFile()
        {
            try
            {
                if (Request.Files.Count > 0)
                {
                    var file = Request.Files[0];
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Request.Files[0].FileName;
                        var fileType = file.ContentType;
                        var fileContent = new byte[file.ContentLength];
                        await file.InputStream.ReadAsync(fileContent, 0, file.ContentLength);


                        // Call the UploadDocument method to handle the upload
                        DocumentViewModel document = new DocumentViewModel
                        {
                            FileName = fileName,
                            FileContent = fileContent,
                            Application = "MeterReadings"
                        };

                        SharePointDocument sharePointDocument = await DocumentManagementHelper.UploadFile(document);
                        bool success = true;
                        if (sharePointDocument.DocumentId == "-1") success = false;
                        if (success)
                        {
                            Session[SessionConstants.DocumentName] = fileName;
                            Session[SessionConstants.DocumentLink] = sharePointDocument.DocumentUrl;
                        }
                        return Json(new
                        {
                            Success = success,
                            Message = "File uploaded successfully.",
                            sharePointDocument.DocumentId,
                            FileName = fileName,
                            DocumentUrl = sharePointDocument.DocumentUrl
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json("No file uploaded.", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json($"Error uploading file: {ex.Message}", JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Returns the specified document file from SharePoint for inline viewing in the browser.
        /// </summary>
        /// <remarks>The response includes a Content-Disposition header set to inline, allowing supported
        /// browsers to display the document directly. The MIME type is determined based on the file name.</remarks>
        /// <param name="address">The SharePoint address or URL of the document to retrieve. Cannot be null or empty.</param>
        /// <param name="fileName">The name to use for the downloaded file. If null or empty, the original file name from SharePoint is used.</param>
        /// <returns>An <see cref="ActionResult"/> containing the document file and its MIME type, configured for inline display
        /// in the browser.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while downloading the file from SharePoint.</exception>
        public async Task<ActionResult> ViewDocument(string address, string fileName = null)
        {
            string mimeType = null;
            byte[] file;

            try
            {
                SharePointDocument document = await DocumentManagementHelper.DownloadFile(address);

                file = document.FileContent;
                fileName = string.IsNullOrEmpty(fileName) ? document.FileName : fileName;

                var cd = new ContentDisposition()
                {
                    FileName = fileName,
                    Inline = true
                };

                if (mimeType == null)
                    mimeType = MimeMapping.GetMimeMapping(fileName);

                Response.Headers["Content-Disposition"] = cd.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error downloading file: {ex.Message}");
            }

            return File(file, mimeType);
        }
    }
}