using System;

namespace Axie
{
	// Token: 0x02000B9F RID: 2975
	public class CharmFilterByEquipping : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C7D RID: 27773 RVA: 0x000E4CAF File Offset: 0x000E2EAF
		public override bool IsMatch(CharmInfo item)
		{
			return item.GetQuantities().Item3 > 0;
		}
	}
}
