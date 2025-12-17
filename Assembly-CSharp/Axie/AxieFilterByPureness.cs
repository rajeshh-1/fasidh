using System;

namespace Axie
{
	// Token: 0x02000B02 RID: 2818
	public class AxieFilterByPureness : DataFilterRule<AxieData>
	{
		// Token: 0x060068F4 RID: 26868 RVA: 0x000D998F File Offset: 0x000D7B8F
		public override bool IsMatch(AxieData item)
		{
			return this.value == 0 || item.pureness == this.value;
		}

		// Token: 0x040029CD RID: 10701
		public int value;
	}
}
