using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using MeterReadings.DMS;
namespace MeterReadings.DAL
{
    public class DMSOperations
    {

        
        public DMS.DocumentManagementSystemClient UploadRequest = new DMS.DocumentManagementSystemClient();
        public Upload_Response UploadDocument(Upload_Request request)
        {

            DMS.Upload_Response response = new DMS.Upload_Response();
            try
            {
                if (UploadRequest.State == System.ServiceModel.CommunicationState.Faulted)
                {
                    UploadRequest.Abort(); // Ensure the service is closed
                    UploadRequest = new DMS.DocumentManagementSystemClient();
                }
                response = UploadRequest.UploadDocument(request);

                return response;
            }
            catch (Exception e)
            {
              

                var em = e.Message;
                response.optStatus = "ErrorMessage:" + e.Message;
                return response;
            }

        }
        public DeleteDocumentResponse DeleteDocument(DeleteRequest DeleteRequest)
        {
         //  DeleteRequest.ApplicationName = "Enforcement";

            DMS.DeleteDocumentResponse deleteDocumentReq = new DMS.DeleteDocumentResponse();
            try
            {

                DMS.DeleteRequest deleteDocuments = new DMS.DeleteRequest();
                deleteDocuments.documentName = DeleteRequest.documentName;// Convert.ToString(Session["ReferenceNo"]);               
                deleteDocumentReq.DeleteResponse = UploadRequest.DeleteDocument(deleteDocuments);
                UploadRequest.Close();
                return (deleteDocumentReq);
            }
            catch (Exception ex)
            {
                DeleteResponse delete_Response = new DeleteResponse();
                delete_Response.Status = "Error";
                delete_Response.Status = "Error";
                // var dd = GetDocumentsReq.response;
                var em = ex.Message;
                deleteDocumentReq.DeleteResponse = delete_Response;
                return (deleteDocumentReq);
            }
        }
        public SearchDocumentResponse GetDocument(string folderName)
        {
            DMS.SearchDocumentResponse GetDocumentsReq = new DMS.SearchDocumentResponse();
            try
            {

                DMS.Search_Request GetDocuments = new DMS.Search_Request();
                GetDocuments.FolderName = folderName;// Convert.ToString(Session["ReferenceNo"]);               
                GetDocumentsReq.response = UploadRequest.SearchDocument(GetDocuments);
                UploadRequest.Close();
                return (GetDocumentsReq);
            }
            catch (Exception ex)
            {
                GetDocumentsReq.response = null;
                // var dd = GetDocumentsReq.response;
                var em = ex.Message;
                return (GetDocumentsReq);
            }
        }
    }
}