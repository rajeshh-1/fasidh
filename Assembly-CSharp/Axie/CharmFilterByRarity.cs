using System;

namespace Axie
{
	// Token: 0x02000B92 RID: 2962
	public class CharmFilterByRarity : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C59 RID: 27737 RVA: 0x000E491C File Offset: 0x000E2B1C
		public override bool IsMatch(CharmInfo info)
		{
			return info.Item().rarity == this.rarity;
		}

		// Token: 0x04002BB0 RID: 11184
		public Rarity rarity;
	}
}
