using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001104 RID: 4356
	public class RewardItem
	{
		// Token: 0x04003DF5 RID: 15861
		public int quantity;

		// Token: 0x04003DF6 RID: 15862
		[JsonProperty("source_id")]
		public string itemId;
	}
}
