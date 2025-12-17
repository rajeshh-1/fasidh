using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000AF7 RID: 2807
	public class AxieFilterByClass : DataFilterRule<AxieData>
	{
		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x060068CE RID: 26830 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override int Priority
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060068CF RID: 26831 RVA: 0x000D938F File Offset: 0x000D758F
		public override bool IsMatch(AxieData item)
		{
			return this.classes.Contains(AxieClass.None) || this.classes.Contains(item.@class);
		}

		// Token: 0x040029BC RID: 10684
		public HashSet<AxieClass> classes = new HashSet<AxieClass>
		{
			AxieClass.None
		};
	}
}
