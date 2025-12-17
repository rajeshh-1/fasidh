using System;
using System.Collections.Generic;
using System.Linq;
using Axie;

namespace Home.RoguelikePVE
{
	// Token: 0x0200012B RID: 299
	public static class RoguelikeUtils
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x00017114 File Offset: 0x00015314
		public static bool GetAxieHp(this PlayerStats.PveBattleStats battleStats, int axieId, out int hp, out int maxHp)
		{
			if (battleStats != null)
			{
				PlayerStats.Fighter fighter = battleStats.GetFighters().Find((PlayerStats.Fighter e) => e.axie_id == axieId);
				if (fighter != null)
				{
					hp = fighter.hp;
					Stats stats = fighter.stats;
					maxHp = ((stats != null) ? stats.hp : -1);
					return true;
				}
			}
			hp = -1;
			maxHp = -1;
			return false;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00017174 File Offset: 0x00015374
		public static List<string> GetBuffIds(this PlayerStats.PveBattleStats battleStats, int axieId)
		{
			if (battleStats == null || battleStats.buffs == null)
			{
				return new List<string>();
			}
			return (from e in battleStats.buffs.FindAll((PlayerStats.Buff e) => e.axie_id == axieId)
			select e.status_code).ToList<string>();
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x000171DF File Offset: 0x000153DF
		public static List<PlayerStats.Fighter> GetFighters(this PlayerStats.PveBattleStats battleStats)
		{
			if (battleStats != null && battleStats.joinedTeam != null && battleStats.joinedTeam.fighters != null)
			{
				return battleStats.joinedTeam.fighters;
			}
			return new List<PlayerStats.Fighter>();
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001720A File Offset: 0x0001540A
		public static List<PlayerStats.Buff> GetBuffs(this PlayerStats.PveBattleStats battleStats)
		{
			if (battleStats != null && battleStats.buffs != null)
			{
				return battleStats.buffs;
			}
			return new List<PlayerStats.Buff>();
		}
	}
}
