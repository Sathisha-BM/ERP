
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
using V.SMART.Shared.Services.Database_Backup;

namespace V.SMART
{
    public partial class App : Application
    {
        private readonly IDatabaseBackupService _backupService;

        private int _backupStarted;

        public App(IDatabaseBackupService backupService)
        {
            InitializeComponent();

            _backupService = backupService;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        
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
            // Prevent backup from running more than once
            if (Interlocked.Exchange(ref _backupStarted, 1) == 1)
            {
                return;
            }

            try
            {
                var result = await _backupService.BackupAsync();

                System.Diagnostics.Debug.WriteLine($"Database Backup: {result.Message}");

                if (result.Success)
                {
                    System.Diagnostics.Debug.WriteLine($"Backup File: {result.BackupFile}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database backup failed: {ex}");
            }
        }
    }
}