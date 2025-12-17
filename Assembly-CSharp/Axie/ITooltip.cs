using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200109F RID: 4255
	public interface ITooltip
	{
		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x060082BC RID: 33468
		// (set) Token: 0x060082BD RID: 33469
		string description { get; set; }

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x060082BE RID: 33470
		// (set) Token: 0x060082BF RID: 33471
		string description2L { get; set; }

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x060082C0 RID: 33472
		string description2LRaw { get; }

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x060082C1 RID: 33473
		// (set) Token: 0x060082C2 RID: 33474
		List<string> refCards { get; set; }

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x060082C3 RID: 33475
		// (set) Token: 0x060082C4 RID: 33476
		List<string> refTooltips { get; set; }

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x060082C5 RID: 33477
		// (set) Token: 0x060082C6 RID: 33478
		List<string> refStatuses { get; set; }
	}
}
