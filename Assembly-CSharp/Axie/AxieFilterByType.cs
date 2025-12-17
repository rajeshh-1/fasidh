using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B04 RID: 2820
	public class AxieFilterByType : DataFilterRule<AxieData>
	{
		// Token: 0x060068F8 RID: 26872 RVA: 0x000D9A39 File Offset: 0x000D7C39
		public override bool IsMatch(AxieData item)
		{
			return this.axieTypes.Count == 0 || this.axieTypes.Contains(item.axieType);
		}

		// Token: 0x040029D2 RID: 10706
		public HashSet<AxieType> axieTypes = new HashSet<AxieType>
		{
			AxieType.ronin,
			AxieType.starter
		};
	}
}
