using System;
using Newtonsoft.Json;
using Origin.State;

namespace Axie.Sandbox
{
	// Token: 0x02001343 RID: 4931
	public class Fighter
	{
		// Token: 0x06008F7A RID: 36730 RVA: 0x00006F54 File Offset: 0x00005154
		public Fighter()
		{
		}

		// Token: 0x06008F7B RID: 36731 RVA: 0x001567E8 File Offset: 0x001549E8
		public Fighter(FighterState state)
		{
			this.fighter_code = state.Info.FighterCode;
			this.character_class = state.Info.CharacterClass.ToString();
			this.genes = state.Info.Genes;
			this.fighter_index = new int?(state.FighterIndex);
			this.player_index = new uint?(state.PlayerIndex);
			this.position = new int?((int)state.Position);
			this.max_hp = new uint?(state.MaxHp);
			this.hp = new uint?(state.Hp);
			this.disabled = new uint?(state.Disabled);
			this.attack_disabled = new uint?(state.AttackDisabled);
			this.skill_disabled = new uint?(state.SkillDisabled);
			this.shield_disabled = new uint?(state.ShieldDisabled);
			this.power_disabled = new uint?(state.PowerDisabled);
			this.is_alive = new bool?(state.IsAlive);
			this.shield = new uint?(state.Shield);
			this.meditate = new uint?(state.Meditate);
			this.stun = new uint?(state.Stun);
			this.sleep = new uint?(state.Sleep);
		}

		// Token: 0x0400454E RID: 17742
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string fighter_code;

		// Token: 0x0400454F RID: 17743
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string character_class;

		// Token: 0x04004550 RID: 17744
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string genes;

		// Token: 0x04004551 RID: 17745
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? fighter_index;

		// Token: 0x04004552 RID: 17746
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? player_index;

		// Token: 0x04004553 RID: 17747
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? position;

		// Token: 0x04004554 RID: 17748
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? max_hp;

		// Token: 0x04004555 RID: 17749
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? hp;

		// Token: 0x04004556 RID: 17750
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? disabled;

		// Token: 0x04004557 RID: 17751
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? attack_disabled;

		// Token: 0x04004558 RID: 17752
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? skill_disabled;

		// Token: 0x04004559 RID: 17753
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? shield_disabled;

		// Token: 0x0400455A RID: 17754
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? power_disabled;

		// Token: 0x0400455B RID: 17755
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public bool? is_alive;

		// Token: 0x0400455C RID: 17756
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? shield;

		// Token: 0x0400455D RID: 17757
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? meditate;

		// Token: 0x0400455E RID: 17758
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? stun;

		// Token: 0x0400455F RID: 17759
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public uint? sleep;
	}
}
