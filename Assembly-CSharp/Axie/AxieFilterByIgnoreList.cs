using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000AFE RID: 2814
	public class AxieFilterByIgnoreList : DataFilterRule<AxieData>
	{
		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x060068E9 RID: 26857 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override int Priority
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060068EA RID: 26858 RVA: 0x000D98A2 File Offset: 0x000D7AA2
		public override bool IsMatch(AxieData item)
		{
			return !this.ignoreIds.Contains(item.id);
		}

		// Token: 0x040029C9 RID: 10697
		public HashSet<long> ignoreIds = new HashSet<long>();
	}
}
