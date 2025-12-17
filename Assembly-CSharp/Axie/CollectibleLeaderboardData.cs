using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010E4 RID: 4324
	public class CollectibleLeaderboardData
	{
		// Token: 0x04003DA6 RID: 15782
		[JsonProperty("stats")]
		public List<CollectibleLeaderboardData.Entry> entries;

		// Token: 0x020010E5 RID: 4325
		public class Entry
		{
			// Token: 0x04003DA7 RID: 15783
			[JsonProperty("user_id")]
			public string userId;

			// Token: 0x04003DA8 RID: 15784
			public string name;

			// Token: 0x04003DA9 RID: 15785
			public int score;
		}
	}
}
