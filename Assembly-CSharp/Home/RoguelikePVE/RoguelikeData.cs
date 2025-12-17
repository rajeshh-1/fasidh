using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Axie;

namespace Home.RoguelikePVE
{
	// Token: 0x0200011D RID: 285
	public class RoguelikeData
	{
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x000164FD File Offset: 0x000146FD
		public static int RoguelikeTeamId
		{
			get
			{
				return ClientData.CommonData.roguelikeTeamId;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00016509 File Offset: 0x00014709
		public static TeamData RoguelikeTeamData
		{
			get
			{
				return GameServerAPI.TeamsState.Find(RoguelikeData.RoguelikeTeamId);
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0001651A File Offset: 0x0001471A
		public static int LastPlayedUniqueId
		{
			get
			{
				return ClientData.CommonData.roguelikeLastPlayedUniqueId;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00016526 File Offset: 0x00014726
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0001652E File Offset: 0x0001472E
		public int UnlockedLevel { get; set; } = 1;

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00016537 File Offset: 0x00014737
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0001653F File Offset: 0x0001473F
		public List<int> Levels { get; private set; } = new List<int>();

		// Token: 0x06000826 RID: 2086 RVA: 0x00016548 File Offset: 0x00014748
		public static void SetLastPlayedUniqueId(int uniqueId)
		{
			ClientData.CommonData.roguelikeLastPlayedUniqueId = uniqueId;
			ClientData.Save(null);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001655C File Offset: 0x0001475C
		public static bool IsValidBattleStats(PlayerStats.PveBattleStats battleStats)
		{
			if (battleStats == null || battleStats.joinedTeam == null || battleStats.joinedTeam.fighters.IsNullOrEmpty<PlayerStats.Fighter>())
			{
				return false;
			}
			ReadOnlyCollection<AxieData> items = GameServerAPI.AxiesData.Items;
			using (List<PlayerStats.Fighter>.Enumerator enumerator = battleStats.joinedTeam.fighters.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PlayerStats.Fighter fighter = enumerator.Current;
					if (items.FirstOrDefault((AxieData e) => e.id == (long)fighter.axie_id) == null)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00016600 File Offset: 0x00014800
		public void Set(int level, List<ChimeraNodeInfo> nodes)
		{
			this._nodeInfosByLevel[level] = new ChimeraMapData(level, nodes);
			if (!this.Levels.Contains(level))
			{
				this.Levels.Add(level);
			}
			this.Levels.SortAscBy((int e) => e);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00016668 File Offset: 0x00014868
		public ChimeraMapData GetMapData(int level)
		{
			if (this._nodeInfosByLevel == null)
			{
				return null;
			}
			ChimeraMapData result;
			this._nodeInfosByLevel.TryGetValue(level, out result);
			return result;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001668F File Offset: 0x0001488F
		public bool TryGetMapData(int level, out ChimeraMapData mapData)
		{
			if (this._nodeInfosByLevel == null)
			{
				mapData = null;
				return false;
			}
			return this._nodeInfosByLevel.TryGetValue(level, out mapData);
		}

		// Token: 0x040004A5 RID: 1189
		public static readonly string NOTIFICATION_TYPE = "roguelike_data";

		// Token: 0x040004A6 RID: 1190
		public static readonly string NOTIFICATION_UNLOCKED_LEVEL = "unlock_map_level";

		// Token: 0x040004A7 RID: 1191
		public static readonly int UNVALID_NODE_ID = -1;

		// Token: 0x040004AA RID: 1194
		private Dictionary<int, ChimeraMapData> _nodeInfosByLevel = new Dictionary<int, ChimeraMapData>();
	}
}
