namespace Sotels.SmartCollect.PaymentService.Models
{
    public class Utilities
    {
        public static string CreatePassword(int length)
        {
            //const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@&é-è_çà)*$ù%£";
            //StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            //while (0 < length--)
            //{
            //    res.Append(valid[rnd.Next(valid.Length)]);
            //}

            var res = rnd.Next(1, 999999).ToString("D6");
            return res.ToString();
        }


        public static string CreateCodeModelDevice(int length)
        {
            //const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@&é-è_çà)*$ù%£";
            //StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            //while (0 < length--)
            //{
            //    res.Append(valid[rnd.Next(valid.Length)]);
            //}

            var res = rnd.Next(1, 999999).ToString("D6");
            return res.ToString();
        }


        public static string CreateReference(int length)
        {
            //const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@&é-è_çà)*$ù%£";
            //StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            //while (0 < length--)
            //{
            //    res.Append(valid[rnd.Next(valid.Length)]);
            //}

            var res = rnd.Next(1, 99999999).ToString("D10");
            return res.ToString();
        }



        public static string CreateCodeModel(int length)
        {
            //const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@&é-è_çà)*$ù%£";
            //StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            //while (0 < length--)
            //{
            //    res.Append(valid[rnd.Next(valid.Length)]);
            //}

            var res = rnd.Next(1, 9999).ToString("D4");
            return res.ToString();
        }


        public static string CreateSerialNumber(int length)
        {
            //const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@&é-è_çà)*$ù%£";
            //StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            //while (0 < length--)
            //{
            //    res.Append(valid[rnd.Next(valid.Length)]);
            //}

            var res = rnd.Next(1, 9999).ToString("D4");
            return res.ToString();
        }
    }
}
