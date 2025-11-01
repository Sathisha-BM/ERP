using IQSMART.Shared.Data.Master.Admin;

namespace IQSMART.Shared.Data.Master.MasterScreeenManagement
{
    public class Screens
    {
        public int Id { get; set; }
        public int ScreenCode { get; set; }
        public string ScreenName { get; set; }
        public bool IsPrintRequired { get; set; }

        public ICollection<UserRight> UserRights { get; set; }

    }
}
