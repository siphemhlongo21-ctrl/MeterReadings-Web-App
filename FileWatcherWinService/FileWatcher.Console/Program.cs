using FileWatcher.Console.BL;
using FileWatcherWinService;
using FileWatcherWinService.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Email = FileWatcher.Console.BL.Email;

namespace FileWatcher.Console
{
    // Use a console app to test your service code.
    class Program
    {
        static void Main(string[] args)
        {
            NotificationCore.ProcessReadings();
        }
    }
}
