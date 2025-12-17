using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000F01 RID: 3841
	public class BattleHistories : ResponseData
	{
		// Token: 0x040036BE RID: 14014
		public string _etag;

		// Token: 0x040036BF RID: 14015
		public List<BattleHistories.HistoryInfo> _items;

		// Token: 0x040036C0 RID: 14016
		public BattleHistories.Metadata _metadata;

		// Token: 0x02000F02 RID: 3842
		public class HistoryInfo
		{
			// Token: 0x040036C1 RID: 14017
			public BattleHistories.GameData gameData;

			// Token: 0x040036C2 RID: 14018
			public BattleHistories.RewardMeta rewardMeta;

			// Token: 0x040036C3 RID: 14019
			public string _etag;
		}

		// Token: 0x02000F03 RID: 3843
		public class Metadata
		{
			// Token: 0x040036C4 RID: 14020
			public int limit;

			// Token: 0x040036C5 RID: 14021
			public int offset;

			// Token: 0x040036C6 RID: 14022
			public int total;

			// Token: 0x040036C7 RID: 14023
			public bool hasNext;
		}

		// Token: 0x02000F04 RID: 3844
		public class GameData
		{
			// Token: 0x170015BD RID: 5565
			// (get) Token: 0x06007BEE RID: 31726 RVA: 0x00114DAA File Offset: 0x00112FAA
			public bool HasPlayer
			{
				get
				{
					return !this.players.IsNullOrEmpty<BattleHistories.Player>();
				}
			}

			// Token: 0x040036C8 RID: 14024
			public string uuid;

			// Token: 0x040036C9 RID: 14025
			public BattleHistories.GameMode gameMode;

			// Token: 0x040036CA RID: 14026
			public BattleHistories.OpponentType opponentType;

			// Token: 0x040036CB RID: 14027
			public List<BattleHistories.Player> players;

			// Token: 0x040036CC RID: 14028
			public BattleHistories.PveInfo pveInfo;

			// Token: 0x040036CD RID: 14029
			public long startedAt;

			// Token: 0x040036CE RID: 14030
			public long endedAt;

			// Token: 0x040036CF RID: 14031
			public int winner;

			// Token: 0x040036D0 RID: 14032
			public BattleHistories.EndReason battleEndReason;

			// Token: 0x040036D1 RID: 14033
			public int turnEndAt;
		}

		// Token: 0x02000F05 RID: 3845
		public enum GameMode
		{
			// Token: 0x040036D3 RID: 14035
			Practice,
			// Token: 0x040036D4 RID: 14036
			Ranked,
			// Token: 0x040036D5 RID: 14037
			Challenge,
			// Token: 0x040036D6 RID: 14038
			Sandbox,
			// Token: 0x040036D7 RID: 14039
			Gauntlet,
			// Token: 0x040036D8 RID: 14040
			Blitz,
			// Token: 0x040036D9 RID: 14041
			PVE,
			// Token: 0x040036DA RID: 14042
			Haunted
		}

		// Token: 0x02000F06 RID: 3846
		public enum OpponentType
		{
			// Token: 0x040036DC RID: 14044
			Bot,
			// Token: 0x040036DD RID: 14045
			Human,
			// Token: 0x040036DE RID: 14046
			Chimera
		}

		// Token: 0x02000F07 RID: 3847
		public enum EndReason
		{
			// Token: 0x040036E0 RID: 14048
			Normal,
			// Token: 0x040036E1 RID: 14049
			Surrender,
			// Token: 0x040036E2 RID: 14050
			Afk
		}

		// Token: 0x02000F08 RID: 3848
		public class Player
		{
			// Token: 0x040036E3 RID: 14051
			public string userID;

			// Token: 0x040036E4 RID: 14052
			public string rank;

			// Token: 0x040036E5 RID: 14053
			public int tier;

			// Token: 0x040036E6 RID: 14054
			public int elo;

			// Token: 0x040036E7 RID: 14055
			public int vstar;

			// Token: 0x040036E8 RID: 14056
			public BattleHistories.Team team;

			// Token: 0x040036E9 RID: 14057
			public int topRank;

			// Token: 0x040036EA RID: 14058
			public int totalCardPlayed;
		}

		// Token: 0x02000F09 RID: 3849
		public class PveInfo
		{
			// Token: 0x040036EB RID: 14059
			public int nodeID;

			// Token: 0x040036EC RID: 14060
			public int chimeraTeamID;
		}

		// Token: 0x02000F0A RID: 3850
		public class Team
		{
			// Token: 0x040036ED RID: 14061
			public int id;

			// Token: 0x040036EE RID: 14062
			public string name;

			// Token: 0x040036EF RID: 14063
			public List<BattleHistories.Fighter> fighters;

			// Token: 0x040036F0 RID: 14064
			public double remainPercentTotalHp;
		}

		// Token: 0x02000F0B RID: 3851
		public class Fighter
		{
			// Token: 0x170015BE RID: 5566
			// (get) Token: 0x06007BF3 RID: 31731 RVA: 0x00114DBA File Offset: 0x00112FBA
			// (set) Token: 0x06007BF4 RID: 31732 RVA: 0x00114DC2 File Offset: 0x00112FC2
			public string PackedId { get; set; }

			// Token: 0x040036F1 RID: 14065
			public int axieID;

			// Token: 0x040036F2 RID: 14066
			public string axieType;

			// Token: 0x040036F3 RID: 14067
			public string name;

			// Token: 0x040036F4 RID: 14068
			public string genes;

			// Token: 0x040036F5 RID: 14069
			public int position;

			// Token: 0x040036F6 RID: 14070
			public BattleHistories.Charms charms;

			// Token: 0x040036F7 RID: 14071
			public object runes;
		}

		// Token: 0x02000F0C RID: 3852
		public class Charms
		{
			// Token: 0x040036F9 RID: 14073
			public string eyes;

			// Token: 0x040036FA RID: 14074
			public string mouth;

			// Token: 0x040036FB RID: 14075
			public string ears;

			// Token: 0x040036FC RID: 14076
			public string horn;

			// Token: 0x040036FD RID: 14077
			public string back;

			// Token: 0x040036FE RID: 14078
			public string tail;
		}

		// Token: 0x02000F0D RID: 3853
		public class RewardMeta
		{
			// Token: 0x040036FF RID: 14079
			public List<BattleHistories.Reward> rewards;

			// Token: 0x04003700 RID: 14080
			public List<BattleHistories.Reward> deltaRewards;
		}

		// Token: 0x02000F0E RID: 3854
		public class Reward
		{
			// Token: 0x04003701 RID: 14081
			public string userId;

			// Token: 0x04003702 RID: 14082
			public int oldVstar;

			// Token: 0x04003703 RID: 14083
			public int newVstar;

			// Token: 0x04003704 RID: 14084
			public int oldElo;

			// Token: 0x04003705 RID: 14085
			public int newElo;

			// Token: 0x04003706 RID: 14086
			public string result;

			// Token: 0x04003707 RID: 14087
			public List<ItemInfo> items;
		}
	}
}
