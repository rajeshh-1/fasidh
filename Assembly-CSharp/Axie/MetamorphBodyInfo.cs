using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E3E RID: 3646
	public class MetamorphBodyInfo
	{
		// Token: 0x04003496 RID: 13462
		public int collectionId;

		// Token: 0x04003497 RID: 13463
		public List<AxieClass> fromClasses = new List<AxieClass>();

		// Token: 0x04003498 RID: 13464
		public List<AxieClass> toClasses = new List<AxieClass>();

		// Token: 0x04003499 RID: 13465
		public int requireTotalSameParts;

		// Token: 0x0400349A RID: 13466
		public int requiredMaterialBaseClass;

		// Token: 0x0400349B RID: 13467
		public int requiredMaterialMagicClass;

		// Token: 0x0400349C RID: 13468
		public string requiredItemPack;

		// Token: 0x0400349D RID: 13469
		public int successRate;

		// Token: 0x0400349E RID: 13470
		public string assuranceItemPack;

		// Token: 0x0400349F RID: 13471
		public int maxAssuranceRate;

		// Token: 0x040034A0 RID: 13472
		public int materialFailureRefundRate;

		// Token: 0x040034A1 RID: 13473
		public int itemFailureRefundRate;

		// Token: 0x040034A2 RID: 13474
		public string revertFeeItemPack;

		// Token: 0x040034A3 RID: 13475
		public int revertSuccessRate;

		// Token: 0x040034A4 RID: 13476
		public List<string> morphTickets = new List<string>();
	}
}
