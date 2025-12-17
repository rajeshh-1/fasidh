using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Origin.State;

namespace Axie.Sandbox
{
	// Token: 0x02001345 RID: 4933
	public class Player
	{
		// Token: 0x06008F7D RID: 36733 RVA: 0x00006F54 File Offset: 0x00005154
		public Player()
		{
		}

		// Token: 0x06008F7E RID: 36734 RVA: 0x00156934 File Offset: 0x00154B34
		public Player(PlayerState playerState)
		{
			this.player_index = new int?(playerState.PlayerIndex);
			this.energy = new int?((int)playerState.Energy);
			this.energy_per_turn = new int?((int)playerState.EnergyPerTurn);
			this.remnants = new int?((int)playerState.Remnants);
			this.max_remnants = new int?((int)playerState.MaxRemnants);
			this.card_draw_per_turn = new int?((int)playerState.CardDrawPerTurn);
			this.free_lunar_tribute = new uint?(playerState.FreeLunarTribute);
			this.discard_pile = new List<uint>(playerState.NewDiscardPile.Keys);
			this.banish_pile = new List<uint>(playerState.NewBanishPile.Keys);
			this.transform_pile = new List<uint>(playerState.NewTransformPile.Keys);
		}

		// Token: 0x04004565 RID: 17765
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? player_index;

		// Token: 0x04004566 RID: 17766
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? energy;

		// Token: 0x04004567 RID: 17767
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? energy_per_turn;

		// Token: 0x04004568 RID: 17768
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? remnants;

		// Token: 0x04004569 RID: 17769
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? max_remnants;

		// Token: 0x0400456A RID: 17770
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? card_draw_per_turn;

		// Token: 0x0400456B RID: 17771
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? free_lunar_tribute;

		// Token: 0x0400456C RID: 17772
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> discard_pile;

		// Token: 0x0400456D RID: 17773
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> banish_pile;

		// Token: 0x0400456E RID: 17774
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<uint> transform_pile;
	}
}
