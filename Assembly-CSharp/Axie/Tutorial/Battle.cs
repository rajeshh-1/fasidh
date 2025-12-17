using System;

namespace Axie.Tutorial
{
	// Token: 0x02001282 RID: 4738
	[Serializable]
	public class Battle
	{
		// Token: 0x04004280 RID: 17024
		public int actionIndex = -1;

		// Token: 0x04004281 RID: 17025
		public string actionName;

		// Token: 0x04004282 RID: 17026
		public int turnNumber = -1;

		// Token: 0x04004283 RID: 17027
		public int turnPlayerIndex = -1;

		// Token: 0x04004284 RID: 17028
		public ActionTiming timing;

		// Token: 0x04004285 RID: 17029
		public bool pause;
	}
}
