using System;

namespace Axie
{
	// Token: 0x02000AF9 RID: 2809
	public class AxieFilterByCollectible : DataFilterRule<AxieData>
	{
		// Token: 0x060068D5 RID: 26837 RVA: 0x000D95A8 File Offset: 0x000D77A8
		public override bool IsMatch(AxieData item)
		{
			return item.IsCollectible();
		}
	}
}
