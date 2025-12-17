using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000691 RID: 1681
	public class BattleStateData
	{
		// Token: 0x060054DB RID: 21723 RVA: 0x0008C620 File Offset: 0x0008A820
		public void Preprocess()
		{
			if (this.teamIds.Count == 1)
			{
				this.teamIds.Add(-1);
			}
			foreach (KeyValuePair<string, string> keyValuePair in this.genes)
			{
				UnitySingleton<GeneStore>.instance.Cache(keyValuePair.Key, GeneStore.ParseGene(keyValuePair.Value));
			}
		}

		// Token: 0x040017C6 RID: 6086
		[JsonProperty("battle_type")]
		public string battleType;

		// Token: 0x040017C7 RID: 6087
		[JsonProperty("battle_uuid")]
		public string battleUuid;

		// Token: 0x040017C8 RID: 6088
		[JsonProperty("card_play_hints")]
		public List<List<byte>> cardPlayHints = new List<List<byte>>();

		// Token: 0x040017C9 RID: 6089
		[JsonProperty("client_ids")]
		public List<string> clientIds = new List<string>();

		// Token: 0x040017CA RID: 6090
		[JsonProperty("top_ranks")]
		public List<int> topRanks = new List<int>();

		// Token: 0x040017CB RID: 6091
		[JsonProperty("current_index")]
		public int currentIndex;

		// Token: 0x040017CC RID: 6092
		[JsonProperty("data")]
		public byte[] data;

		// Token: 0x040017CD RID: 6093
		[JsonProperty("genes")]
		public Dictionary<string, string> genes = new Dictionary<string, string>();

		// Token: 0x040017CE RID: 6094
		[JsonProperty("player_index")]
		public int playerIndex = -1;

		// Token: 0x040017CF RID: 6095
		[JsonProperty("team_ids")]
		public List<int> teamIds = new List<int>();
	}
}
