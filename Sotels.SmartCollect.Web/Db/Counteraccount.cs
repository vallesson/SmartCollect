using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.Web.Db
{
    public partial class Counteraccount
    {
        public string Alphabet { get; set; } = null!;
        public decimal Number { get; set; }
        public bool Limit { get; set; }
    }
}
