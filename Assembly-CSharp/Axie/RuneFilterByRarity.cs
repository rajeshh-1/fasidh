using System;

namespace Axie
{
	// Token: 0x02000C58 RID: 3160
	public class RuneFilterByRarity : DataFilterRule<RuneInfo>
	{
		// Token: 0x06007024 RID: 28708 RVA: 0x000F22B4 File Offset: 0x000F04B4
		public override bool IsMatch(RuneInfo info)
		{
			return info.Item().rarity == this.rarity;
		}

		// Token: 0x04002E59 RID: 11865
		public Rarity rarity;
	}
}
