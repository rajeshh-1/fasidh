using System;

namespace Axie
{
	// Token: 0x02000BA0 RID: 2976
	public class CharmFilterByAvailable : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C7F RID: 27775 RVA: 0x000E4CBF File Offset: 0x000E2EBF
		public override bool IsMatch(CharmInfo item)
		{
			return item.GetQuantities().Item2 > 0;
		}
	}
}
