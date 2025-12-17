using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using Core;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000C0D RID: 3085
	public class BattleReplayController : MonoBehaviour
	{
		// Token: 0x06006EAE RID: 28334 RVA: 0x000EC238 File Offset: 0x000EA438
		public static void RequestReplayPvP(BattleHistoryInfo info, Action<bool, string> onComplete)
		{
			BattleReplayController.<RequestReplayPvP>d__0 <RequestReplayPvP>d__;
			<RequestReplayPvP>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RequestReplayPvP>d__.info = info;
			<RequestReplayPvP>d__.onComplete = onComplete;
			<RequestReplayPvP>d__.<>1__state = -1;
			<RequestReplayPvP>d__.<>t__builder.Start<BattleReplayController.<RequestReplayPvP>d__0>(ref <RequestReplayPvP>d__);
		}

		// Token: 0x06006EAF RID: 28335 RVA: 0x000EC277 File Offset: 0x000EA477
		public static void RequestReplay(string battleUuid, string userId, Action<bool, string> onComplete)
		{
			BattleReplayController.<>c__DisplayClass1_0 CS$<>8__locals1 = new BattleReplayController.<>c__DisplayClass1_0();
			CS$<>8__locals1.battleUuid = battleUuid;
			CS$<>8__locals1.userId = userId;
			CS$<>8__locals1.onComplete = onComplete;
			CS$<>8__locals1.<RequestReplay>g__fetchPvPExactly|0();
		}

		// Token: 0x06006EB0 RID: 28336 RVA: 0x000EC298 File Offset: 0x000EA498
		private static void FetchBattleData(string uuid, BattleHistoryInfo historyInfo, Action<bool, string> onComplete)
		{
			if (historyInfo == null)
			{
				Action<bool, string> <>9__3;
				BattleReplayController.FetchBattleDataPvP(uuid, null, delegate(bool success1, string error1)
				{
					if (!success1)
					{
						string uuid2 = uuid;
						BattleHistoryInfo historyInfo2 = null;
						Action<bool, string> onComplete2;
						if ((onComplete2 = <>9__3) == null)
						{
							onComplete2 = (<>9__3 = delegate(bool success2, string error2)
							{
								if (!success2)
								{
									Action<bool, string> onComplete3 = onComplete;
									if (onComplete3 == null)
									{
										return;
									}
									onComplete3(false, error2);
								}
							});
						}
						BattleReplayController.FetchBattleDataPvE(uuid2, historyInfo2, onComplete2);
					}
				});
				return;
			}
			if (historyInfo.chimeras.Count > 0)
			{
				BattleReplayController.FetchBattleDataPvE(uuid, historyInfo, delegate(bool success, string error)
				{
					if (!success)
					{
						Action<bool, string> onComplete2 = onComplete;
						if (onComplete2 == null)
						{
							return;
						}
						onComplete2(false, error);
					}
				});
				return;
			}
			BattleReplayController.FetchBattleDataPvP(uuid, historyInfo, delegate(bool success, string error)
			{
				if (!success)
				{
					Action<bool, string> onComplete2 = onComplete;
					if (onComplete2 == null)
					{
						return;
					}
					onComplete2(false, error);
				}
			});
		}

		// Token: 0x06006EB1 RID: 28337 RVA: 0x000EC314 File Offset: 0x000EA514
		private static void FetchBattleDataPvP(string uuid, BattleHistoryInfo historyInfo, Action<bool, string> onComplete)
		{
			if (!HttpConstants.Current.pvpBattleLogUrl.IsOk())
			{
				Action<bool, string> onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2(false, I2L.not_found);
				return;
			}
			else
			{
				if (HttpConstants.Current.home.replayPvPWithZip)
				{
					string url = HttpConstants.Current.pvpBattleLogUrl + "/" + uuid + ".zip";
					FetchZipReplayJob job = new FetchZipReplayJob(url);
					job.OnComplete = delegate(Job _)
					{
						byte[] result = job.Result;
						if (result != null)
						{
							BattleReplayController.PrepareReplay(historyInfo, result);
						}
						Action<bool, string> onComplete3 = onComplete;
						if (onComplete3 == null)
						{
							return;
						}
						onComplete3(result != null, I2L.not_found);
					};
					job.Start();
					return;
				}
				Runner.StartCoroutine(AssetFetcher.CreateFileBinaryRequestWithCache(HttpConstants.Current.pvpBattleLogUrl + "/" + uuid, false, delegate(ErrorMessage errMsg, byte[] bytes)
				{
					if (errMsg == null && bytes != null)
					{
						BattleReplayController.PrepareReplay(historyInfo, bytes);
						Action<bool, string> onComplete3 = onComplete;
						if (onComplete3 == null)
						{
							return;
						}
						onComplete3(true, I2L.not_found);
						return;
					}
					else
					{
						Log.Error((errMsg != null) ? errMsg.errorMessage2L : null, null);
						Action<bool, string> onComplete4 = onComplete;
						if (onComplete4 == null)
						{
							return;
						}
						onComplete4(false, ((errMsg != null) ? errMsg.errorMessage2L : null) ?? I2L.not_found);
						return;
					}
				}), null);
				return;
			}
		}

		// Token: 0x06006EB2 RID: 28338 RVA: 0x000EC3F4 File Offset: 0x000EA5F4
		private static void FetchBattleDataPvE(string uuid, BattleHistoryInfo historyInfo, Action<bool, string> onComplete)
		{
			if (!HttpConstants.Current.pveBattleLogUrl.IsOk())
			{
				Action<bool, string> onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2(false, I2L.not_found);
				return;
			}
			else
			{
				if (HttpConstants.Current.home.replayPvEWithZip)
				{
					string url = HttpConstants.Current.pveBattleLogUrl + "/" + uuid + ".zip";
					FetchZipReplayJob job = new FetchZipReplayJob(url);
					job.OnComplete = delegate(Job _)
					{
						byte[] result = job.Result;
						if (result != null)
						{
							BattleReplayController.PrepareReplay(historyInfo, result);
						}
						Action<bool, string> onComplete3 = onComplete;
						if (onComplete3 == null)
						{
							return;
						}
						onComplete3(result != null, I2L.not_found);
					};
					job.Start();
					return;
				}
				Runner.StartCoroutine(AssetFetcher.CreateFileBinaryRequestWithCache(HttpConstants.Current.pveBattleLogUrl + "/" + uuid, false, delegate(ErrorMessage errMsg, byte[] bytes)
				{
					if (errMsg == null && bytes != null)
					{
						BattleReplayController.PrepareReplay(historyInfo, bytes);
						Action<bool, string> onComplete3 = onComplete;
						if (onComplete3 == null)
						{
							return;
						}
						onComplete3(true, I2L.not_found);
						return;
					}
					else
					{
						Log.Error((errMsg != null) ? errMsg.errorMessage2L : null, null);
						Action<bool, string> onComplete4 = onComplete;
						if (onComplete4 == null)
						{
							return;
						}
						onComplete4(false, ((errMsg != null) ? errMsg.errorMessage2L : null) ?? I2L.not_found);
						return;
					}
				}), null);
				return;
			}
		}

		// Token: 0x06006EB3 RID: 28339 RVA: 0x000EC4D4 File Offset: 0x000EA6D4
		public static void PrepareReplay(BattleHistoryInfo historyInfo, byte[] log)
		{
			BattleLog battleLog = BattleLog.Create(log);
			if (historyInfo == null)
			{
				historyInfo = BattleReplayController.CreateHistoryInfo<BattleHistoryInfo>(battleLog.InitiateLog);
			}
			historyInfo.PreprocessFighters();
			historyInfo.CacheFighterGenes();
			CardBattleReplayStage cardBattleReplayStage = CardBattleReplayStage.Create(battleLog, historyInfo);
			UnitySingleton<StageManager>.instance.ClearAllStage();
			UnitySingleton<StageManager>.instance.PushStage(cardBattleReplayStage);
			BattleData.instance.SetLiveMode(LiveMode.Replay).Save();
			MatchMaker.Replay(cardBattleReplayStage);
		}

		// Token: 0x06006EB4 RID: 28340 RVA: 0x000EC538 File Offset: 0x000EA738
		public static T CreateHistoryInfo<T>(BattleState bs)
		{
			bool flag = !bs.Players[0].Info.UserId.IsNullOrEmpty();
			long created_at;
			long.TryParse(bs.BattleInfo.CreatedAt, out created_at);
			List<string> client_ids = (from x in bs.Players
			select x.Info.UserId).ToList<string>();
			List<int> team_ids = bs.Players.Select(delegate(PlayerState x)
			{
				int result;
				int.TryParse(x.Info.TeamId, out result);
				return result;
			}).ToList<int>();
			List<FighterInHistory> list = (from x in bs.Fighters
			where x.PlayerIndex == 0U
			select x).Select(delegate(FighterState x)
			{
				ValueTuple<AxieType, long, string> valueTuple = x.Info.Id.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				string item3 = valueTuple.Item3;
				return new FighterInHistory
				{
					gene = x.Info.Genes,
					axie_id = item2,
					axie_type = item,
					user_id = item3
				};
			}).ToList<FighterInHistory>();
			List<FighterInHistory> list2 = new List<FighterInHistory>();
			if (bs.PveNodeId.IsSome)
			{
				if (!flag)
				{
					client_ids = new List<string>
					{
						bs.Players[0].Info.Name,
						"chimera"
					};
					team_ids = new List<int>
					{
						2,
						-1
					};
				}
			}
			else
			{
				if (!flag)
				{
					client_ids = (from x in bs.Players
					select x.Info.Name).ToList<string>();
					team_ids = new List<int>
					{
						2,
						1
					};
				}
				list2 = (from x in bs.Fighters
				where x.PlayerIndex == 1U
				select x).Select(delegate(FighterState x)
				{
					ValueTuple<AxieType, long, string> valueTuple = x.Info.Id.UnpackId();
					AxieType item = valueTuple.Item1;
					long item2 = valueTuple.Item2;
					string item3 = valueTuple.Item3;
					return new FighterInHistory
					{
						gene = x.Info.Genes,
						axie_id = item2,
						axie_type = item,
						user_id = item3
					};
				}).ToList<FighterInHistory>();
			}
			list.ForEach(delegate(FighterInHistory e)
			{
				UnitySingleton<GeneStore>.instance.Cache(e.packedId, e.geneBigInt);
			});
			list2.ForEach(delegate(FighterInHistory e)
			{
				UnitySingleton<GeneStore>.instance.Cache(e.packedId, e.geneBigInt);
			});
			T t = Activator.CreateInstance<T>();
			BattleHistoryInfo battleHistoryInfo = t as BattleHistoryInfo;
			if (battleHistoryInfo != null)
			{
				battleHistoryInfo.uuid = bs.BattleInfo.BattleUuid;
				battleHistoryInfo.client_ids = client_ids;
				battleHistoryInfo.team_ids = team_ids;
				battleHistoryInfo.created_at = created_at;
				battleHistoryInfo.winner = 0;
				battleHistoryInfo.battleType = bs.BattleInfo.BattleType;
				battleHistoryInfo.user_fighters = list;
				battleHistoryInfo.first_client_fighters = list;
				battleHistoryInfo.second_client_fighters = list2;
				battleHistoryInfo.PreprocessFighters();
			}
			else
			{
				BattleReplayData battleReplayData = t as BattleReplayData;
				if (battleReplayData != null)
				{
					battleReplayData.Winner = 0;
				}
			}
			return t;
		}

		// Token: 0x06006EB5 RID: 28341 RVA: 0x000EC814 File Offset: 0x000EAA14
		public static void RequestReplay_v2(string battleUuid, Action<bool, string> onComplete)
		{
			BattleReplayController.<RequestReplay_v2>d__7 <RequestReplay_v2>d__;
			<RequestReplay_v2>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RequestReplay_v2>d__.battleUuid = battleUuid;
			<RequestReplay_v2>d__.onComplete = onComplete;
			<RequestReplay_v2>d__.<>1__state = -1;
			<RequestReplay_v2>d__.<>t__builder.Start<BattleReplayController.<RequestReplay_v2>d__7>(ref <RequestReplay_v2>d__);
		}

		// Token: 0x06006EB6 RID: 28342 RVA: 0x000EC854 File Offset: 0x000EAA54
		public static void RequestReplay_PvP_v2(string battleUuid, string userId, Action<bool, string> onComplete)
		{
			BattleReplayController.<RequestReplay_PvP_v2>d__8 <RequestReplay_PvP_v2>d__;
			<RequestReplay_PvP_v2>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RequestReplay_PvP_v2>d__.battleUuid = battleUuid;
			<RequestReplay_PvP_v2>d__.userId = userId;
			<RequestReplay_PvP_v2>d__.onComplete = onComplete;
			<RequestReplay_PvP_v2>d__.<>1__state = -1;
			<RequestReplay_PvP_v2>d__.<>t__builder.Start<BattleReplayController.<RequestReplay_PvP_v2>d__8>(ref <RequestReplay_PvP_v2>d__);
		}

		// Token: 0x06006EB7 RID: 28343 RVA: 0x000EC89C File Offset: 0x000EAA9C
		public static void RequestReplay_PvP_v2(BattleHistories.GameData gameData, Action<bool, string> onComplete)
		{
			BattleReplayController.<RequestReplay_PvP_v2>d__9 <RequestReplay_PvP_v2>d__;
			<RequestReplay_PvP_v2>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RequestReplay_PvP_v2>d__.gameData = gameData;
			<RequestReplay_PvP_v2>d__.onComplete = onComplete;
			<RequestReplay_PvP_v2>d__.<>1__state = -1;
			<RequestReplay_PvP_v2>d__.<>t__builder.Start<BattleReplayController.<RequestReplay_PvP_v2>d__9>(ref <RequestReplay_PvP_v2>d__);
		}

		// Token: 0x06006EB8 RID: 28344 RVA: 0x000EC8DC File Offset: 0x000EAADC
		public static void RequestReplay_PvE_v2(BattleHistories.GameData gameData, Action<bool, string> onComplete)
		{
			BattleReplayController.<RequestReplay_PvE_v2>d__10 <RequestReplay_PvE_v2>d__;
			<RequestReplay_PvE_v2>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RequestReplay_PvE_v2>d__.gameData = gameData;
			<RequestReplay_PvE_v2>d__.onComplete = onComplete;
			<RequestReplay_PvE_v2>d__.<>1__state = -1;
			<RequestReplay_PvE_v2>d__.<>t__builder.Start<BattleReplayController.<RequestReplay_PvE_v2>d__10>(ref <RequestReplay_PvE_v2>d__);
		}

		// Token: 0x06006EB9 RID: 28345 RVA: 0x000EC91C File Offset: 0x000EAB1C
		private static BattleReplayData CreateReplayData(BattleHistories.GameData gameData)
		{
			string userID = GameServerAPI.LoginState.userID;
			int playerIndex = gameData.GetPlayerIndex(userID);
			return new BattleReplayData
			{
				MyIndex = ((playerIndex >= 0) ? playerIndex : 0),
				ViewerId = userID,
				Winner = gameData.winner,
				TopRanks = gameData.GetTopRanks()
			};
		}

		// Token: 0x06006EBA RID: 28346 RVA: 0x000EC970 File Offset: 0x000EAB70
		private static Task<BattleHistories> FetchHistory_PvP_v2(string battleUuid, string userId, int offset, int limit)
		{
			BattleReplayController.<FetchHistory_PvP_v2>d__12 <FetchHistory_PvP_v2>d__;
			<FetchHistory_PvP_v2>d__.<>t__builder = AsyncTaskMethodBuilder<BattleHistories>.Create();
			<FetchHistory_PvP_v2>d__.userId = userId;
			<FetchHistory_PvP_v2>d__.offset = offset;
			<FetchHistory_PvP_v2>d__.limit = limit;
			<FetchHistory_PvP_v2>d__.<>1__state = -1;
			<FetchHistory_PvP_v2>d__.<>t__builder.Start<BattleReplayController.<FetchHistory_PvP_v2>d__12>(ref <FetchHistory_PvP_v2>d__);
			return <FetchHistory_PvP_v2>d__.<>t__builder.Task;
		}

		// Token: 0x06006EBB RID: 28347 RVA: 0x000EC9C4 File Offset: 0x000EABC4
		private static Task<Tuple<BattleLog, string>> FetchBattleData_v2(string uuid, string prefixUrl)
		{
			BattleReplayController.<FetchBattleData_v2>d__13 <FetchBattleData_v2>d__;
			<FetchBattleData_v2>d__.<>t__builder = AsyncTaskMethodBuilder<Tuple<BattleLog, string>>.Create();
			<FetchBattleData_v2>d__.uuid = uuid;
			<FetchBattleData_v2>d__.prefixUrl = prefixUrl;
			<FetchBattleData_v2>d__.<>1__state = -1;
			<FetchBattleData_v2>d__.<>t__builder.Start<BattleReplayController.<FetchBattleData_v2>d__13>(ref <FetchBattleData_v2>d__);
			return <FetchBattleData_v2>d__.<>t__builder.Task;
		}

		// Token: 0x06006EBC RID: 28348 RVA: 0x000ECA10 File Offset: 0x000EAC10
		private static void RunReplay_v2(BattleLog battleLog, BattleReplayData replayData)
		{
			CardBattleReplayStage cardBattleReplayStage = CardBattleReplayStage.Create(battleLog, replayData);
			UnitySingleton<StageManager>.instance.ClearAllStage();
			UnitySingleton<StageManager>.instance.PushStage(cardBattleReplayStage);
			BattleData.instance.SetLiveMode(LiveMode.Replay).Save();
			MatchMaker.Replay(cardBattleReplayStage);
		}
	}
}
