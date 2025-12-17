using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001068 RID: 4200
	public class PlayerStats : ResponseData
	{
		// Token: 0x04003B62 RID: 15202
		public long lastClaimedAfk;

		// Token: 0x04003B63 RID: 15203
		public PlayerStats.Stamina stamina = new PlayerStats.Stamina();

		// Token: 0x04003B64 RID: 15204
		[JsonProperty("gauntletBattleStats")]
		public PlayerStats.GauntletData gauntletData;

		// Token: 0x04003B65 RID: 15205
		public PlayerStats.PveBattleStats pveBattleStats;

		// Token: 0x04003B66 RID: 15206
		public PlayerStats.HauntedBattleStats hauntedBattleStats;

		// Token: 0x02001069 RID: 4201
		public class Stamina
		{
			// Token: 0x04003B67 RID: 15207
			public int total;

			// Token: 0x04003B68 RID: 15208
			public int remaining;

			// Token: 0x04003B69 RID: 15209
			public long updated_at;
		}

		// Token: 0x0200106A RID: 4202
		public class GauntletData
		{
			// Token: 0x04003B6A RID: 15210
			[JsonProperty("sessionID")]
			public string sessionId;

			// Token: 0x04003B6B RID: 15211
			[JsonProperty("gaunletID")]
			public int gaunletId;

			// Token: 0x04003B6C RID: 15212
			public string state;

			// Token: 0x04003B6D RID: 15213
			public int totalBattle;

			// Token: 0x04003B6E RID: 15214
			public int totalWin;

			// Token: 0x04003B6F RID: 15215
			public int totalLose;

			// Token: 0x04003B70 RID: 15216
			public int totalDraw;

			// Token: 0x04003B71 RID: 15217
			public int currentWinStreak;

			// Token: 0x04003B72 RID: 15218
			public int maxWinStreak;

			// Token: 0x04003B73 RID: 15219
			public long startTime;
		}

		// Token: 0x0200106B RID: 4203
		public class PveBattleStats
		{
			// Token: 0x04003B74 RID: 15220
			public int pveStage;

			// Token: 0x04003B75 RID: 15221
			public int level;

			// Token: 0x04003B76 RID: 15222
			public PlayerStats.JoinedTeam joinedTeam;

			// Token: 0x04003B77 RID: 15223
			public List<PlayerStats.Buff> buffs;

			// Token: 0x04003B78 RID: 15224
			public List<int> facedChimeraTeams;
		}

		// Token: 0x0200106C RID: 4204
		public class HauntedBattleStats
		{
			// Token: 0x04003B79 RID: 15225
			public int totalBattle;

			// Token: 0x04003B7A RID: 15226
			public int remainingBonusBattle;

			// Token: 0x04003B7B RID: 15227
			public long nextResetTime;
		}

		// Token: 0x0200106D RID: 4205
		public class Buff
		{
			// Token: 0x04003B7C RID: 15228
			public string status_code;

			// Token: 0x04003B7D RID: 15229
			public int duration;

			// Token: 0x04003B7E RID: 15230
			public int weight;

			// Token: 0x04003B7F RID: 15231
			public bool apply_on_fighter;

			// Token: 0x04003B80 RID: 15232
			public int axie_id;

			// Token: 0x04003B81 RID: 15233
			public string axie_type;

			// Token: 0x04003B82 RID: 15234
			public List<string> pools;

			// Token: 0x04003B83 RID: 15235
			public bool repeatable;
		}

		// Token: 0x0200106E RID: 4206
		public class JoinedTeam
		{
			// Token: 0x17001694 RID: 5780
			// (get) Token: 0x060081E0 RID: 33248 RVA: 0x00128851 File Offset: 0x00126A51
			// (set) Token: 0x060081E1 RID: 33249 RVA: 0x00128859 File Offset: 0x00126A59
			public List<PlayerStats.Fighter> fighters { get; set; }
		}

		// Token: 0x0200106F RID: 4207
		public class Fighter
		{
			// Token: 0x04003B85 RID: 15237
			public int axie_id;

			// Token: 0x04003B86 RID: 15238
			public string axie_type;

			// Token: 0x04003B87 RID: 15239
			public string name;

			// Token: 0x04003B88 RID: 15240
			public string genes;

			// Token: 0x04003B89 RID: 15241
			public int position;

			// Token: 0x04003B8A RID: 15242
			public Stats stats;

			// Token: 0x04003B8B RID: 15243
			public int hp;
		}
	}
}
