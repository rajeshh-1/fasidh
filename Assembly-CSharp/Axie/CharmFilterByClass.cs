using System;

namespace Axie
{
	// Token: 0x02000B8E RID: 2958
	public class CharmFilterByClass : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C4D RID: 27725 RVA: 0x000E473B File Offset: 0x000E293B
		public override bool IsMatch(CharmInfo info)
		{
			return this.isAll || this.@class == info.@class;
		}

		// Token: 0x04002BA9 RID: 11177
		public bool isAll = true;

		// Token: 0x04002BAA RID: 11178
		public AxieClass @class;
	}
}
