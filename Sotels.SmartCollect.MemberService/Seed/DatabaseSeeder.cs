using Serilog;
using Sotels.SmartCollect.MemberService.Db;
using System.Text.Json;

namespace Sotels.SmartCollect.MemberService.Seed
{
    public class DatabaseSeeder
    {
        public static Dictionary<string, string> Currencies { get; } = new Dictionary<string, string>();
        public static void SeedCountiresAndCurrencies(sc_memberContext context)
        {
            LoadCurrencies(context);

            if (!File.Exists(@"Seed/Countries.json"))
            {
                Serilog.Log.Warning("Countries seeding file not available!");
                return;
            }
            if (context.Country.Any())
            {
                return;
            }

            var countryList = new List<Country>();
            var jsonText = File.ReadAllText("Seed/Countries.json");
            using var jsonDoc = JsonDocument.Parse(jsonText);
            var root = jsonDoc.RootElement;
            for (int i = 0; i < root.GetArrayLength(); i++)
            {
                var countryElement = root[i];

                var currency = countryElement.GetProperty("currencies")[0];
                var currencyCode = currency.GetProperty("code").GetString();
                var currencyName = currency.GetProperty("name").GetString();
                //Currencies[currencyCode] = currencyName;
                //var testValue = string.Empty;


                if (context.Currency.Any(e => e.Code == currencyCode))
                {
                    var countryIso = new Country()
                    {
                        //CountryIsoCode = countryElement.GetProperty("alpha3Code").GetString(),
                        Name = countryElement.GetProperty("name").GetString(),
                        Countryisocode3 = countryElement.GetProperty("alpha3Code").GetString(),
                        Countryisocode2 = countryElement.GetProperty("alpha2Code").GetString(),
                        Internetdomain = countryElement.GetProperty("topLevelDomain")[0].GetString(),
                        Currencycode = currencyCode,
                    };
                    countryList.Add(countryIso);
                }
            }
            context.AddRange(countryList);

            context.SaveChanges();
        }

        public static void LoadCurrencies(sc_memberContext context)
        {
            if (!File.Exists(@"Seed/Currencies.json"))
            {
                Serilog.Log.Warning("Currencies seeding file not available!");
                return;
            }
            if (context.Currency.Any())
            {
                return;
            }
            var currenciesList = new List<Currency>();
            var jsonText = File.ReadAllText(@"Seed/Currencies.json");
            using var jsonDoc = JsonDocument.Parse(jsonText);
            var root = jsonDoc.RootElement;
            for (int i = 0; i < root.GetArrayLength(); i++)
            {
                var currencyElement = root[i];

                //var currency = countryElement.GetProperty("currencies")[0];
                var currencyCode = currencyElement.GetProperty("code").GetString();
                var currencyName = currencyElement.GetProperty("name").GetString();
                var currencySymbol = currencyElement.GetProperty("symbol").GetString();

                var currency = new Currency()
                {
                    Code = currencyCode,
                    Name = currencyName,
                    Symbol = currencySymbol
                };
                currenciesList.Add(currency);
                Currencies[currencyCode] = currencyName;
            }

            context.AddRange(currenciesList);

            context.SaveChanges();
        }

        public static void seedGender(sc_memberContext context)
        {
            try
            {
                if (context.Gender.Any())
                    return;

                if (!File.Exists(@"Seed/Gender.json"))
                {
                    Log.Warning("Gender seeding file not available");
                    return;
                }

                var jsonText = File.ReadAllText("Seed/Gender.json");
                var statut = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<Gender>>(jsonText);
                var entities = statut.Select(s => new Gender
                {
                    Gendercode = s.Gendercode,
                    Value = s.Value,
                }).ToList();
                context.AddRange(entities);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
