using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core
{
    public enum ResponseStatus
    {
        Successful = 1,
        Failed = 0
    }

    public enum MessageType
    {
        Info,
        Warning,
        Error,
        Critical,
        Confirmation
    }

	public enum BusinessUnit
	{
		FUN88 = 1,
		TLC = 2,
		RB88 = 3,
		SPIN8 = 4,
		LT118 = 5,
		BETWAY = 6,
        GG = 7,
        JBO = 8
	}
    /// <summary>
    /// Copy From Target Group Follow BI/OLAP Standard
    /// </summary>
    public enum Currency
    {
        CNY = 1,
        THB = 2,
        EUR = 3,
        //GBP = 4,
        IDR = 5,
        //MYR = 6,
        //SGD = 7,
        USD = 8,
        //UUS = 9,
        VND = 10,
        KRW = 11,
    }

    public enum DBAccess
    {
        Read = 0,
        Write = 1
    }
}
