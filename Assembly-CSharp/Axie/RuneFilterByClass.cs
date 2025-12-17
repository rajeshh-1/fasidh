using System;

namespace Axie
{
	// Token: 0x02000C54 RID: 3156
	public class RuneFilterByClass : DataFilterRule<RuneInfo>
	{
		// Token: 0x06007018 RID: 28696 RVA: 0x000F20D7 File Offset: 0x000F02D7
		public override bool IsMatch(RuneInfo info)
		{
			return this.isAll || this.@class == info.@class;
		}

		// Token: 0x04002E52 RID: 11858
		public bool isAll = true;

		// Token: 0x04002E53 RID: 11859
		public AxieClass @class;
	}
}
