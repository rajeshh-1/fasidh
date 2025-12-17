using System;

namespace Axie
{
	// Token: 0x02000C63 RID: 3171
	public class RuneFilterByEquipping : DataFilterRule<RuneInfo>
	{
		// Token: 0x0600703F RID: 28735 RVA: 0x000F24CE File Offset: 0x000F06CE
		public override bool IsMatch(RuneInfo item)
		{
			return item.GetQuantities().Item3 > 0;
		}
	}
}
