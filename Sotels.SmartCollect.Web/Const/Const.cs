namespace Sotels.SmartCollect.Web.Const
{
    public class Const
    {
    }

  
    public class SmartCollectRoles
    {

        public const string AdminRole = "Admin";
        public const string ManagerRole = "Manager";
        public const string Client = "Client";
        public const string BasicRole = "Basic";
        public const string Comptable = "Comptable";
    }

    public class Channel
    {
        public const string TPE = "01";
        public const string Web = "02";
    }
    public class StatusPosCode
    {
        public const string HorsService = "01";
        public const string EnService = "02";
        public const string Enpanne = "03";
        public const string Enstock = "04";
        public const string Désactivé = "05";
        public const string Bloqué = "06";
        public const string Vole = "07";
    }
    public static class StatusReversal
    {
        public const string Paye = "01";
        public const string Nonpaye = "02";
        public const string Attente = "03";
        public const string Echoue = "04";
        public const string Approved = "05";
        public const string Rejet = "06";
        public const string PayInitial = "07";
    }
}
