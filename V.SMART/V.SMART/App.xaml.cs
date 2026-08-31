
//namespace V.SMART
//{
//    public partial class App : Application
//    {
//        public App()
//        {
//            InitializeComponent();
//        }

//        protected override Window CreateWindow(IActivationState? activationState)
//        {
//            return new Window(new MainPage()) { Title = "V.SMART" };
//        }
//    }
//}
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IDBBackupSetting_Service;
using V.SMART.Shared.Services.Database_Backup;
using V.SMART.Shared.ViewModels.BackupSettingVM;

namespace V.SMART
{
    public partial class App : Application
    {
        private readonly IDatabaseBackupService _backupService;
        private readonly IDBBackupSettingService _DBBackupSettingService;
        private readonly IConfiguration _Configuration;

        private int _backupStarted;
        private bool _closing;
        public App(IDatabaseBackupService backupService, IDBBackupSettingService dBBackupSettingService, IConfiguration Configuration)
        {
            InitializeComponent();

            _backupService = backupService;

        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage())
            {
                Title = "V.SMART"
            };

            // =====================================================
            // BACKUP DATABASE BEFORE DESKTOP APPLICATION CLOSES
            // =====================================================

            window.Destroying += async (_, _) =>
            {
                await BackupBeforeCloseAsync();
               
            };

            return window;
        }
        private async Task BackupBeforeCloseAsync()
        {
            if (Interlocked.Exchange(ref _backupStarted,1) == 1)
            {
                Debug.WriteLine("Backup already started. Skipping.");
                return;
            }


            try
            {
                // 1. Create database backup
                var result = await _backupService.BackupAsync();

                
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Backup before close failed: {ex}");
            }
        }
        
    }
}