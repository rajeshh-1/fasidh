using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DFF RID: 3583
	public class CollectibleRewardInfo
	{
		// Token: 0x040033BC RID: 13244
		[JsonProperty("from")]
		public int fromRank;

		// Token: 0x040033BD RID: 13245
		[JsonProperty("to")]
		public int toRank;

		// Token: 0x040033BE RID: 13246
		public List<CollectibleRewardInfo.Item> items;

		// Token: 0x02000E00 RID: 3584
		public class Item
		{
			// Token: 0x040033BF RID: 13247
			public string itemID;

			// Token: 0x040033C0 RID: 13248
			public int quantity;
		}
	}
}
