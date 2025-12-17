using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000A09 RID: 2569
	public class XPService
	{
		// Token: 0x060063DF RID: 25567 RVA: 0x000C718C File Offset: 0x000C538C
		public static AxieLevelInfo GetByTotalXP(long axp)
		{
			List<AxieLevelInfo> list = Locator<DataSystem>.Instance.Get<AxieLevelInfos>(null).ToList<AxieLevelInfo>();
			if (axp <= 0L)
			{
				return list.First<AxieLevelInfo>();
			}
			list.Sort((AxieLevelInfo x, AxieLevelInfo y) => y.totalAxp.CompareTo(x.totalAxp));
			return list.First((AxieLevelInfo x) => (long)x.totalAxp <= axp);
		}

		// Token: 0x060063E0 RID: 25568 RVA: 0x000C7200 File Offset: 0x000C5400
		public static AxieLevelInfo GetByLevel(long level)
		{
			AxieLevelInfos axieLevelInfos = Locator<DataSystem>.Instance.Get<AxieLevelInfos>(null);
			return axieLevelInfos.Get(level.ToString()) ?? axieLevelInfos.First<AxieLevelInfo>();
		}
	}
}
