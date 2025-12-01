namespace Sotels.SmartCollect.PaymentService.Consts
{
    public class Const
    {
        public static string ActionPayment = "Payment";
        public static string ActionTransfert = "Transfert";
        public static string Hsmv = "SmartPayV1#";
        public const string reponseequeuCallBack = "reponseequeuCallBack";
    }

    public class DemandeStatus
    {
        public const string Enattente = "En attente";
        public const string Effectuee = "Effectué";
        public const string Rejetee = "Rejeté";
        public const string Echouee = "Echoué";
        public const string Annule = "Annulé";
        public const string EnCours = "En cours";
        public const string Approved = "Approuvé";
        public const string PayInitial = "Paiement initié";
    }
    public class CodeTransaction
    {
        public const string CodeTransactionSuccess = "01";
        public const string CodeTransactionCanceled = "02";
        public const string CodeTransactionIsPending = "03";
        public const string CodeTransactionFailed = "04";
        public const string CodeTransactionAwaitingCodeCoris = "05";
        public const string CodeTransactionEmittedCodeCoris = "06";
    }
    public static class TransactionTypeCode
    {
        public const string MobileMoney = "01";
        public const string Cash = "02";
    }
    public static class TransactionStatus
    {
        public const string CodeTransactionSuccess = "01";
        public const string CodeTransactionCanceled = "02";
        public const string CodeTransactionIsPending = "03";
        public const string CodeTransactionFailed = "04";
    }
    public static class CollectSmart
    {
        public const string Hsmv = "SMV01#";

    }
    public static class Queues
    {
        public const string payment = "payment";
        public const string paymentResponse = "paymentResponse";
        public const string responsepayment = "responsepayement";
        public const string enqueueCollect = "enqueueCollect";
        public const string televersTransactions = "televersTransactions";
    }
    public class Channel
    {
        public const string TPE = "01";
        public const string Web = "02";
        public const string Mobile = "03";
    }
    public static class CollectorDefayultCode
    {
        public const string CollectorCode = "2024";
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
