using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x02001347 RID: 4935
	public class UpdateBattleState
	{
		// Token: 0x04004577 RID: 17783
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? skip_bot_action;

		// Token: 0x04004578 RID: 17784
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? turn_number;

		// Token: 0x04004579 RID: 17785
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? turn_player_index;

		// Token: 0x0400457A RID: 17786
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? chimera_wave_number;

		// Token: 0x0400457B RID: 17787
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<Player> players;

		// Token: 0x0400457C RID: 17788
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<PlayerSecret> player_secrets;

		// Token: 0x0400457D RID: 17789
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<Fighter> fighters;

		// Token: 0x0400457E RID: 17790
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<Status> statuses;

		// Token: 0x0400457F RID: 17791
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> draw_orders;

		// Token: 0x04004580 RID: 17792
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<Card> cards;
	}
}
