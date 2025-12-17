using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B8F RID: 2959
	public class CharmFilterByClasses : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C4F RID: 27727 RVA: 0x000E4764 File Offset: 0x000E2964
		public override bool IsMatch(CharmInfo info)
		{
			return this.classes.Contains(info.@class);
		}

		// Token: 0x04002BAB RID: 11179
		public List<AxieClass> classes = new List<AxieClass>();
	}
}
