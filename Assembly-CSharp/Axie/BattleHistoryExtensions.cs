using System;
using System.Collections.Generic;
using System.Numerics;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;

namespace Axie
{
	// Token: 0x02000F0F RID: 3855
	public static class BattleHistoryExtensions
	{
		// Token: 0x06007BF9 RID: 31737 RVA: 0x00114DCB File Offset: 0x00112FCB
		public static void Preprocess(this BattleHistories histories)
		{
			if (histories != null)
			{
				histories._items.ForEach(delegate(BattleHistories.HistoryInfo e)
				{
					e.Preprocess();
				});
			}
		}

		// Token: 0x06007BFA RID: 31738 RVA: 0x00114DFA File Offset: 0x00112FFA
		public static void Preprocess(this BattleHistories.HistoryInfo info)
		{
			info.gameData.Preprocess();
			info.gameData.CacheFighterGenes();
		}

		// Token: 0x06007BFB RID: 31739 RVA: 0x00114E12 File Offset: 0x00113012
		public static void Preprocess(this BattleHistories.GameData gameData)
		{
			gameData.players.ForEach(delegate(BattleHistories.Player e)
			{
				e.Preprocess();
			});
		}

		// Token: 0x06007BFC RID: 31740 RVA: 0x00114E40 File Offset: 0x00113040
		public static void Preprocess(this BattleHistories.Player player)
		{
			string userID = player.userID;
			foreach (BattleHistories.Fighter fighter in player.GetFighters())
			{
				string packedId = BaseAxieData.ToPackedId(fighter.axieType, (long)fighter.axieID, userID);
				fighter.PackedId = packedId;
			}
		}

		// Token: 0x06007BFD RID: 31741 RVA: 0x00114EB0 File Offset: 0x001130B0
		public static List<BattleHistories.Fighter> GetFighters(this BattleHistories.Player player)
		{
			if (player == null || player.team == null)
			{
				return new List<BattleHistories.Fighter>();
			}
			return player.team.fighters;
		}

		// Token: 0x06007BFE RID: 31742 RVA: 0x00114ED0 File Offset: 0x001130D0
		public static BattleHistories.HistoryInfo Find(this BattleHistories histories, string battleId)
		{
			if (histories != null && histories._items.HasAnyElement<BattleHistories.HistoryInfo>())
			{
				foreach (BattleHistories.HistoryInfo historyInfo in histories._items)
				{
					if (historyInfo.gameData.uuid == battleId)
					{
						return historyInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06007BFF RID: 31743 RVA: 0x00114F48 File Offset: 0x00113148
		public static int GetPlayerIndex(this BattleHistories.GameData gameData, string userId)
		{
			if (gameData != null)
			{
				for (int i = 0; i < gameData.players.Count; i++)
				{
					if (string.Compare(gameData.players[i].userID, userId, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return i;
					}
				}
			}
			return 0;
		}

		// Token: 0x06007C00 RID: 31744 RVA: 0x00114F8C File Offset: 0x0011318C
		public static BattleHistories.Player GetMyPlayer(this BattleHistories.GameData gameData, string myUserId)
		{
			if (gameData != null)
			{
				foreach (BattleHistories.Player player in gameData.players)
				{
					if (string.Compare(player.userID, myUserId, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return player;
					}
				}
			}
			return null;
		}

		// Token: 0x06007C01 RID: 31745 RVA: 0x00114FF4 File Offset: 0x001131F4
		public static BattleHistories.Player GetOpponentPlayer(this BattleHistories.GameData gameData, string myUserId)
		{
			if (gameData != null)
			{
				foreach (BattleHistories.Player player in gameData.players)
				{
					if (string.Compare(player.userID, myUserId, StringComparison.OrdinalIgnoreCase) != 0)
					{
						return player;
					}
				}
			}
			return null;
		}

		// Token: 0x06007C02 RID: 31746 RVA: 0x0011505C File Offset: 0x0011325C
		public static List<int> GetTopRanks(this BattleHistories.GameData gameData)
		{
			List<int> list = new List<int>();
			if (gameData != null)
			{
				foreach (BattleHistories.Player player in gameData.players)
				{
					list.Add(player.topRank);
				}
			}
			return list;
		}

		// Token: 0x06007C03 RID: 31747 RVA: 0x001150C0 File Offset: 0x001132C0
		public static void CacheFighterGenes(this BattleHistories.GameData gameData)
		{
			if (gameData != null)
			{
				foreach (BattleHistories.Player player in gameData.players)
				{
					foreach (BattleHistories.Fighter fighter in player.GetFighters())
					{
						string packedId = fighter.PackedId;
						BigInteger genes = GeneStore.ParseGene(fighter.genes);
						UnitySingleton<GeneStore>.instance.Cache(packedId, genes);
					}
				}
			}
		}
	}
}
