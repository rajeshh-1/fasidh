using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x02001341 RID: 4929
	public class Status
	{
		// Token: 0x04004531 RID: 17713
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? status_id;

		// Token: 0x04004532 RID: 17714
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public StatusInfo info;

		// Token: 0x04004533 RID: 17715
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<int> affected_player_indices;

		// Token: 0x04004534 RID: 17716
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<int> affected_fighter_indices;

		// Token: 0x04004535 RID: 17717
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public Duration countdown;

		// Token: 0x04004536 RID: 17718
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public Duration duration;

		// Token: 0x04004537 RID: 17719
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? stacks;

		// Token: 0x04004538 RID: 17720
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? max_stacks;
	}
}
