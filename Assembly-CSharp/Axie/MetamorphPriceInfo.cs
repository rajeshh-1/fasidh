using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E3D RID: 3645
	public class MetamorphPriceInfo
	{
		// Token: 0x04003489 RID: 13449
		public int collectionId;

		// Token: 0x0400348A RID: 13450
		public int nextMagicCardAmount;

		// Token: 0x0400348B RID: 13451
		public int requiredMaterialBaseCardClass;

		// Token: 0x0400348C RID: 13452
		public int requiredMaterialMagicCardClass;

		// Token: 0x0400348D RID: 13453
		public string requiredItemPack;

		// Token: 0x0400348E RID: 13454
		public int successRate;

		// Token: 0x0400348F RID: 13455
		public string assuranceItemPack;

		// Token: 0x04003490 RID: 13456
		public int maxAssuranceRate;

		// Token: 0x04003491 RID: 13457
		public int materialFailureRefundRate;

		// Token: 0x04003492 RID: 13458
		public int itemFailureRefundRate;

		// Token: 0x04003493 RID: 13459
		public string revertFeeItemPack;

		// Token: 0x04003494 RID: 13460
		public int revertSuccessRate;

		// Token: 0x04003495 RID: 13461
		public List<string> morphTickets = new List<string>();
	}
}
