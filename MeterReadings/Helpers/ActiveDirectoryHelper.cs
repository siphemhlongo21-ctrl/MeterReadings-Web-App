using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.DirectoryServices.AccountManagement;
using System.Configuration;
using MeterReadings.Constants;

namespace MeterReadings.Helpers
{
    public static class ActiveDirectoryHelper
    {
        public static bool IsValidUser(string username, string password)
        {
            using (var context = new PrincipalContext(ContextType.Domain, ConfigurationManager.AppSettings[AppSettingConstants.Domain]))
            {
                return context.ValidateCredentials(username, password);
            }
        }
    }
}