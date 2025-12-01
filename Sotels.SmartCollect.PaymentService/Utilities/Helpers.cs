using System.Text.RegularExpressions;
using System.Text;

namespace Sotels.SmartCollect.PaymentService.Utilities
{
    public static class Helpers
    {
        public static string CreatePassword(int length)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < length--)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }
            return res.ToString();
        }
        public static Guid ToGuid(this string valueToConvert)
        {
            var result = Guid.Empty;
            var b = Guid.TryParse(valueToConvert, out result);
            return result;
        }

        public static string ToUserUsername(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            text = text.ToLower();
            text = text.RemoveSpecialChar().ToSingleSpace();
            text = text.Replace(" ", "_");
            return text;
        }


        public static string ToSingleSpace(this string text)
        {
            text = text.Trim();
            RegexOptions options = RegexOptions.None;
            Regex regex = new Regex("[ ../-/-]{2,}", options);
            text = regex.Replace(text, " ");
            return text;
        }



        public static string RemoveSpecialChar(this string text)
        {
            text = text.Trim();
            return Regex.Replace(text, @"[^\w_]", " ", RegexOptions.None, TimeSpan.FromSeconds(1.5));
        }




        /// <summary>
        /// Generate random password
        /// </summary>
        /// <param name="length"> the lengn of the password to generate , default value is 8</param>
        public static string CreateRandomPassword(int length = 8)
        {
            string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789@#$_-";
            Random random = new Random();



            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = validChars[random.Next(0, validChars.Length)];
            }
            return new string(chars);
        }



        /// <summary>
        /// Generate random password, base on random size.
        /// </summary>
        public static string CreateRandomPasswordWithRandomLength()
        {
            Random random = new Random();



            int size = random.Next(8, 15);
            return CreateRandomPassword(size);
        }
    }
    public class MyColorManager
    {
        private static List<string> _colorsCodes;
        public static List<string> ColorsCodes
        {
            get
            {
                if (_colorsCodes == null)
                {
                    _colorsCodes = GetColorsFromFrile();
                }

                return _colorsCodes;
            }
        }

        private static List<string> GetColorsFromFrile()
        {
            //using var jsonStream = new StreamReader("colors.json", System.Text.Encoding.UTF8);

            //var jsonDoc = JsonDocument.Parse(jsonStream.BaseStream);
            //var colors = jsonDoc.RootElement.EnumerateObject();
            var list = new List<string>()
            {   "#b91d47",
                "#00aba9",
                "#2b5797",
                "#e8c3b9",
                "#1e7145",
                "#ff0000",
                "#00ff00",
                "#ff7f00",
                "#964b00"
            };

            //while (colors.MoveNext())
            //{
            //    var color = colors.Current;
            //    Debug.WriteLine(color);

            //    var code = color.Name;
            //    var name = color.Value.ToString();
            //    if (name.Contains("White", StringComparison.OrdinalIgnoreCase) == false
            //        && name.Contains("Light", StringComparison.OrdinalIgnoreCase) == false
            //        && name.Contains("Gray", StringComparison.OrdinalIgnoreCase) == false
            //        && name.Contains("Black", StringComparison.OrdinalIgnoreCase) == false)
            //    {
            //        if (list.Contains(code, StringComparer.OrdinalIgnoreCase) == false)
            //            list.Add(code);
            //    }
            //}
            return list;
        }

        public static IEnumerable<string> GetColors(int count)
        {
            var finalList = new List<string>();

            for (int i = 0; i < count; i++)
            {
                string color = string.Empty;
                do
                {
                    int index = new Random().Next(0, ColorsCodes.Count);
                    color = ColorsCodes.ElementAt(index);
                } while (finalList.Contains(color, StringComparer.OrdinalIgnoreCase));
                finalList.Add(color);
            }

            return finalList;
        }

        public static IEnumerable<string> GetOrderedColors(int count, int skip = 0)
        {
            return ColorsCodes.Skip(skip).Take(count).ToList();
        }

    }
}
