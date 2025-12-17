using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000C55 RID: 3157
	public class RuneFilterByClasses : DataFilterRule<RuneInfo>
	{
		// Token: 0x0600701A RID: 28698 RVA: 0x000F2100 File Offset: 0x000F0300
		public override bool IsMatch(RuneInfo info)
		{
			return this.classes.Contains(info.@class);
		}

		// Token: 0x04002E54 RID: 11860
		public List<AxieClass> classes = new List<AxieClass>();
	}
}
