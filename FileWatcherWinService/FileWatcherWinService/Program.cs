using System;
using System.Linq;
using System.ServiceProcess;
using FileWatcherWinService.Models;
using FileWatcherWinService.BL;
using System.Data.Entity;

namespace FileWatcherWinService
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[] 
            { 
                new FileWatcherService() 
            };
            ServiceBase.Run(ServicesToRun);
            
        }
    }
}
