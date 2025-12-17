using System;

namespace Axie
{
	// Token: 0x02000C64 RID: 3172
	public class RuneFilterByAvailable : DataFilterRule<RuneInfo>
	{
		// Token: 0x06007041 RID: 28737 RVA: 0x000F24DE File Offset: 0x000F06DE
		public override bool IsMatch(RuneInfo item)
		{
			return item.GetQuantities().Item2 > 0;
		}
	}
}
