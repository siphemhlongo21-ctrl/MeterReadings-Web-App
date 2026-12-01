using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MeterReadings.Models
{
    public class AccountDetails
    {
    }
    public class Account
    {
        // [JsonProperty("$type")]
        public string Type { get; set; }
        public string accountNumber { get; set; }
        public object referenceNumber { get; set; }
        public object propertyId { get; set; }
        public object property { get; set; }
        public object rateNumber { get; set; }
        public Nullable<int> statusId { get; set; }
        public object status { get; set; }
        public object accountHolder { get; set; }
        public bool isrmsAccount { get; set; }
        public string accountType { get; set; }
        public Nullable<int> id { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public object isLocked { get; set; }
        public Nullable<int> createdBySystemUserId { get; set; }
        public object createdBySystemUser { get; set; }
        public DateTime createdDateTime { get; set; }
        public object modifiedBySystemUserId { get; set; }
        public DateTime modifiedDateTime { get; set; }
        public object data { get; set; }
        public object dataList { get; set; }
    }

    public class Status
    {
        //   [JsonProperty("$type")]
        public string Type { get; set; }
        public Nullable<int> statusTypeId { get; set; }
        public object statusType { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string key { get; set; }
        public Nullable<int> id { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public bool isLocked { get; set; }
        public Nullable<int> createdBySystemUserId { get; set; }
        public object createdBySystemUser { get; set; }
        public DateTime createdDateTime { get; set; }
        public Nullable<int> modifiedBySystemUserId { get; set; }
        public DateTime modifiedDateTime { get; set; }
        public object data { get; set; }
        public object dataList { get; set; }
    }

    public class Customer
    {
        //  [JsonProperty("$type")]
        public string Type { get; set; }
        public Nullable<int> customerTypeId { get; set; }
        public object customerType { get; set; }
        public Nullable<int> identificationTypeId { get; set; }
        public object identificationType { get; set; }
        public object countryOfIssueTypeId { get; set; }
        public object country { get; set; }
        public string identificationNumber { get; set; }
        public Nullable<int> titleTypeId { get; set; }
        public object titleType { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string gender { get; set; }
        public bool isDeceased { get; set; }
        public string emailAddress { get; set; }
        public string workPhoneNumber { get; set; }
        public string homePhoneNumber { get; set; }
        public string cellPhoneNumber { get; set; }
        public object physicalAddress1 { get; set; }
        public object physicalAddress2 { get; set; }
        public string physicalAddress3 { get; set; }
        public string physicalAddress4 { get; set; }
        public string physicalAddress5 { get; set; }
        public Nullable<int> physicalAddressCode { get; set; }
        public object postalAddress1 { get; set; }
        public object postalAddress2 { get; set; }
        public string postalAddress3 { get; set; }
        public string postalAddress4 { get; set; }
        public string postalAddress5 { get; set; }
        public Nullable<int> postalAddressCode { get; set; }
        public Nullable<int> systemUserId { get; set; }
        public object systemUser { get; set; }
        public Nullable<int> statusId { get; set; }
        public Status status { get; set; }
        public object linkedAccounts { get; set; }
        public string fullName { get; set; }
        public string identification { get; set; }
        public string contactNumbers { get; set; }
        public string internationalCellPhoneNumber { get; set; }
        public string physicalAddress { get; set; }
        public string postalAddress { get; set; }
        public Nullable<int> id { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public bool isLocked { get; set; }
        public Nullable<int> createdBySystemUserId { get; set; }
        public object createdBySystemUser { get; set; }
        public DateTime createdDateTime { get; set; }
        public Nullable<int> modifiedBySystemUserId { get; set; }
        public DateTime modifiedDateTime { get; set; }
        public object data { get; set; }
        public object dataList { get; set; }
    }

    public class AccountResponseModel
    {
        //[JsonProperty("$type")]
        public string Type { get; set; }
        public Nullable<int> accountId { get; set; }
        public Account account { get; set; }
        public Nullable<int> customerId { get; set; }
        public Customer customer { get; set; }
        public string emailAddress { get; set; }
        public Nullable<int> recipientTypeId { get; set; }
        public object recipientType { get; set; }
        public Nullable<int> statusId { get; set; }
        public Status status { get; set; }
        public Nullable<int> linkedAccountTypeId { get; set; }
        public object linkedAccountType { get; set; }
        public int id { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public bool? isLocked { get; set; }
        public Nullable<int> createdBySystemUserId { get; set; }
        public object createdBySystemUser { get; set; }
        public DateTime createdDateTime { get; set; }
        public Nullable<int> modifiedBySystemUserId { get; set; }
        public DateTime modifiedDateTime { get; set; }
        public string data { get; set; }
        public object dataList { get; set; }
    }
}
