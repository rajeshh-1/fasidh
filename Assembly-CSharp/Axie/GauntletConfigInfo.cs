using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E1F RID: 3615
	public class GauntletConfigInfo
	{
		// Token: 0x04003411 RID: 13329
		public string id;

		// Token: 0x04003412 RID: 13330
		public string gauntletId;

		// Token: 0x04003413 RID: 13331
		public int requiredMinVstar;

		// Token: 0x04003414 RID: 13332
		public int requiredMinStamina;

		// Token: 0x04003415 RID: 13333
		public long sessionLifetime;

		// Token: 0x04003416 RID: 13334
		public long startTime;

		// Token: 0x04003417 RID: 13335
		public long endTime;

		// Token: 0x04003418 RID: 13336
		public int entryFeeQuantity;

		// Token: 0x04003419 RID: 13337
		public string currency;

		// Token: 0x0400341A RID: 13338
		public int entryStaminaCost;

		// Token: 0x0400341B RID: 13339
		public int consumeStaminaPerMatch;

		// Token: 0x0400341C RID: 13340
		public int losePoint;

		// Token: 0x0400341D RID: 13341
		public int winPoint;

		// Token: 0x0400341E RID: 13342
		public int winPointPerWinMatch;

		// Token: 0x0400341F RID: 13343
		public float losePointPerDrawMatch;

		// Token: 0x04003420 RID: 13344
		public float losePointPerLoseMatch;

		// Token: 0x04003421 RID: 13345
		public long preopenTime;

		// Token: 0x04003422 RID: 13346
		[CSVIgnore]
		public List<string> buffPools = new List<string>();
	}
}
