using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B00 RID: 2816
	public class AxieFilterByListAxies : DataFilterRule<AxieData>
	{
		// Token: 0x060068F0 RID: 26864 RVA: 0x000D996F File Offset: 0x000D7B6F
		public override bool IsMatch(AxieData item)
		{
			return this.axies != null && this.axies.Contains(item);
		}

		// Token: 0x040029CC RID: 10700
		public List<AxieData> axies;
	}
}
