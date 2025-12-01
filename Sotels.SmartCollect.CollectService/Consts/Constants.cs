using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.Consts
{
    public class Constants
    {

        public static class AmountFixed
        {
            public const string MontantFixe = "00";
            public const string MontantVariable = "01";
        }

        public static class Queues
        {
            public const string enqueueCollect = "enqueueCollect";
            public const string enqueueSaveCommission = "enqueueSaveCommission";
        }

    }
}
