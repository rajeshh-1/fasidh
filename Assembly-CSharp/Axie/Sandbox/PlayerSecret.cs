using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x02001346 RID: 4934
	public class PlayerSecret
	{
		// Token: 0x0400456F RID: 17775
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? player_index;

		// Token: 0x04004570 RID: 17776
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<FighterSecret> fighter_secrets;

		// Token: 0x04004571 RID: 17777
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> draw_pile;

		// Token: 0x04004572 RID: 17778
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> cards_in_hand;

		// Token: 0x04004573 RID: 17779
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> discard_pile;

		// Token: 0x04004574 RID: 17780
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> banish_pile;

		// Token: 0x04004575 RID: 17781
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> removal_pile;

		// Token: 0x04004576 RID: 17782
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<Status> statuses;
	}
}
