using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x02001344 RID: 4932
	public class FighterSecret
	{
		// Token: 0x04004560 RID: 17760
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? fighter_index;

		// Token: 0x04004561 RID: 17761
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> cards_in_hand;

		// Token: 0x04004562 RID: 17762
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? shield;

		// Token: 0x04004563 RID: 17763
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? shield_preserved;

		// Token: 0x04004564 RID: 17764
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? shield_amount_preserved;
	}
}
