using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.ViewModels
{
    public class DocumentViewModel
    {
        public byte[] FileContent { get; set; }
        public string ReferenceId { get; set; }
        public string FileName { get; set; }
        public string SharePointSite { get; set; }
        public string Application { get; set; }
        public string SharePointLibrary { get; set; }
        public bool IsSharePointOnline { get; set; } = false; // Default to false for SharePoint On-Premises
    }
}