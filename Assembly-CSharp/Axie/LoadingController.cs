using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Analytic;
using Axie.Vfx;
using AxieCore.Singleton;
using Core;
using Home.RoguelikePVE;
using Newtonsoft.Json;
using Origin.State;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000EC3 RID: 3779
	public class LoadingController : MonoBehaviour, UIWebSocketJsonReceiver, WebSocketJsonReceiver
	{
		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x06007A8C RID: 31372 RVA: 0x0009FA8F File Offset: 0x0009DC8F
		public static LogChannel Logger
		{
			get
			{
				return Log.Get("Battle");
			}
		}

		// Token: 0x06007A8D RID: 31373 RVA: 0x0011047C File Offset: 0x0010E67C
		private IEnumerator Start()
		{
			this.ShowLoadingAsync();
			BattleConnector connector = BattleConnector.instance;
			connector.SetOfflineMode(true);
			connector.Disconnect(true);
			yield return new WaitUntil(() => !connector.IsConnecting() && !connector.IsConnected());
			if (LoadingController.queueAction != null)
			{
				GameServerAPI.Dispatch(LoadingController.queueAction, delegate(FluxAction action)
				{
					if (action.error != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, delegate()
						{
							LoadingController.BackToHome();
						}, true);
						return;
					}
					this.StartCoroutine(LoadingController.WatchMyState(0f));
				});
			}
			else if (LoadingController.stateData != null)
			{
				this.ConnectGameServer(LoadingController.stateData);
				if (LoadingController.stateData.playerID == GameServerAPI.LoginState.userID)
				{
					base.StartCoroutine(LoadingController.WatchMyState(0f));
				}
			}
			else if (LoadingController.battleStage != null)
			{
				base.StartCoroutine(this.FinishLoadBattleData());
			}
			else
			{
				LoadingController.Logger.Warning("Invalid loading data", null);
			}
			GameServerAPI.RegisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnActionResponse));
			yield break;
		}

		// Token: 0x06007A8E RID: 31374 RVA: 0x0011048C File Offset: 0x0010E68C
		private void OnActionResponse(FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.GetMyState)
			{
				if (actionType - FluxActions.Type.QueuePvE <= 4)
				{
					if (action.error != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, false, new UnityAction(LoadingController.BackToHome), true);
					}
					if (action.GetActionType() == FluxActions.Type.QueuePvE)
					{
						string value = JsonConvert.SerializeObject(action.data);
						ChimeraNodeInfos source = Locator<DataSystem>.Instance.Get<ChimeraNodeInfos>(null);
						this.pveNode = JsonConvert.DeserializeObject<PvEBattleStage.NodeData>(value);
						if (this.pveNode != null)
						{
							ChimeraNodeInfo chimeraNodeInfo = source.FirstOrDefault((ChimeraNodeInfo e) => e.nodeId == this.pveNode.nodeID);
							if (chimeraNodeInfo != null)
							{
								this.pveNode.background = chimeraNodeInfo.background;
								this.pveNode.music = chimeraNodeInfo.music;
								return;
							}
						}
					}
				}
			}
			else
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, false, new UnityAction(LoadingController.BackToHome), true);
					return;
				}
				LoadingController.stateData = JsonConvert.DeserializeObject<RemoteStateData>(action.response);
				if (LoadingController.stateData == null)
				{
					LoadingController.BackToHome();
					return;
				}
				if (LoadingController.stateData.isInGame() || LoadingController.stateData.isInQueue() || LoadingController.stateData.state == "viewing")
				{
					this.ConnectGameServer(LoadingController.stateData);
					return;
				}
				LoadingController.BackToHome();
			}
		}

		// Token: 0x06007A8F RID: 31375 RVA: 0x001105E9 File Offset: 0x0010E7E9
		private static IEnumerator WatchMyState(float delay)
		{
			if (delay > 0.1f)
			{
				yield return new WaitForSeconds(delay);
			}
			WaitForSeconds wait = new WaitForSeconds((float)HttpConstants.Current.common.loadStateInQueueInterval);
			for (;;)
			{
				GameServerAPI.Dispatch(FluxActions.GetMyState());
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06007A90 RID: 31376 RVA: 0x001105F8 File Offset: 0x0010E7F8
		private void ConnectGameServer(RemoteStateData state)
		{
			LoadingController.<>c__DisplayClass15_0 CS$<>8__locals1 = new LoadingController.<>c__DisplayClass15_0();
			CS$<>8__locals1.state = state;
			CS$<>8__locals1.<>4__this = this;
			if (CS$<>8__locals1.state.state == "viewing" || CS$<>8__locals1.state.playerID != GameServerAPI.LoginState.userID)
			{
				BattleData.instance.SetLiveMode(LiveMode.LiveView);
			}
			else
			{
				BattleData.instance.SetLiveMode(LiveMode.Live);
			}
			CS$<>8__locals1.connector = BattleConnector.instance;
			if (!CS$<>8__locals1.connector.IsConnecting() && !CS$<>8__locals1.connector.IsConnected())
			{
				base.StartCoroutine(CS$<>8__locals1.<ConnectGameServer>g__ConnectAsync|0());
			}
		}

		// Token: 0x06007A91 RID: 31377 RVA: 0x00110698 File Offset: 0x0010E898
		private static void WebSocketOnClose()
		{
			Runner.CallOnMainThread(delegate
			{
				if (!BattleConnector.instance.offlineMode)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.check_your_connection, true, null, true);
				}
			});
		}

		// Token: 0x06007A92 RID: 31378 RVA: 0x001106C0 File Offset: 0x0010E8C0
		public void OnJsonResponseEvent(IResponseJson res)
		{
			int messageType = res.messageType;
			switch (messageType)
			{
			case 3:
			case 4:
			case 5:
			case 7:
			case 8:
				if (res.success)
				{
					this.cancelable = true;
					return;
				}
				LoadingController.BackToHome();
				return;
			case 6:
				this.isTutorialPvp = true;
				this.cancelable = false;
				this.InstallTutorialServer();
				if (!res.success)
				{
					LoadingController.BackToHome();
					return;
				}
				break;
			case 9:
			case 11:
				break;
			case 10:
				if (res.success)
				{
					this.SendRequest(RequestJsons.GetInitialBattleState());
					return;
				}
				LoadingController.BackToHome();
				return;
			case 12:
				if (res.success)
				{
					this.battleGameInfo = BattleGameInfo.FromJObject(res.jData);
					if (this.battleGameInfo.battleType == "pve" && this.pveNode == null)
					{
						int valueOrDefault = (int)this.battleGameInfo.battleState.PveNodeId.ValueOrDefault;
						ChimeraNodeInfo chimeraNodeInfo = Locator<DataSystem>.Instance.Get<ChimeraNodeInfos>(null).Get(valueOrDefault);
						this.pveNode = new PvEBattleStage.NodeData
						{
							nodeID = valueOrDefault,
							level = 1
						};
						if (chimeraNodeInfo != null)
						{
							this.pveNode.background = chimeraNodeInfo.background;
							this.pveNode.music = chimeraNodeInfo.music;
						}
					}
					this.PrepareBattleStage();
					return;
				}
				LoadingController.BackToHome();
				return;
			case 13:
				if (res.success)
				{
					this.battleGameInfo = BattleGameInfo.FromJObject(res.jData);
					if (LoadingController.stateData != null && !string.IsNullOrEmpty(LoadingController.stateData.playerID))
					{
						this.battleGameInfo.viewerId = LoadingController.stateData.playerID;
					}
					this.PrepareBattleStage();
					return;
				}
				LoadingController.BackToHome();
				return;
			default:
				switch (messageType)
				{
				case 131:
				{
					this.rpsData = res.jData.ToObject<RpsStartedData>();
					RpsStartedData rpsStartedData = this.rpsData;
					FluxAction fluxAction = LoadingController.queueAction;
					rpsStartedData.queueMode = (string)((fluxAction != null) ? fluxAction.requestData : null);
					this.rpsTryCount = 0;
					this.SendRequest(RequestJsons.RpsReady());
					return;
				}
				case 132:
					this.rpsTryCount++;
					UnitySingleton<UIManager>.instance.Show("Battle/RpsSelectRps", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView v)
					{
						this.dialogs.AddIfNotExist(v);
						RpsSelectRpsView rpsSelectRpsView = (RpsSelectRpsView)v;
						this.StartCoroutine(rpsSelectRpsView.startClock());
					}, new RpsSelectRpsView.ViewData
					{
						rpsData = this.rpsData,
						requester = new Action<RequestJson>(this.SendRequest),
						isLastDraw = (this.rpsTryCount == 3)
					}, LayerQueueType.Normal, "", 0.8f, false, null);
					return;
				case 133:
					UnitySingleton<UIManager>.instance.Show("Battle/RpsResult", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView v)
					{
						this.dialogs.AddIfNotExist(v);
						RpsResultView rpsResultView = (RpsResultView)v;
						RpsResult rpsResult = res.jData.ToObject<RpsResult>();
						if (rpsResult == null)
						{
							throw new Exception("invalid message format");
						}
						rpsResultView.Show(rpsResult.your_choice, rpsResult.opponent_choice);
						UnitySingleton<AnalyticManager>.instance.AddEvent(EventTypes.track, rpsResult, AnalyticEvents.RpsResult, "lobby_arena");
					}, this.rpsData, LayerQueueType.Normal, "", 0.8f, false, null);
					return;
				case 134:
					this.HideAllDialogs();
					UnitySingleton<UIManager>.instance.Show("Battle/RpsChooseOrder", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView v)
					{
						this.dialogs.AddIfNotExist(v);
						RpsChooseOrderView rpsChooseOrderView = (RpsChooseOrderView)v;
						this.StartCoroutine(rpsChooseOrderView.startClock());
					}, new RpsChooseOrderView.ViewData
					{
						rpsData = this.rpsData,
						requester = new Action<RequestJson>(this.SendRequest)
					}, LayerQueueType.Normal, "", 0f, false, null);
					return;
				case 135:
					if (this.isTutorialPvp)
					{
						return;
					}
					this.HideAllDialogs();
					this.SendRequest(RequestJsons.GetBattleState());
					return;
				case 136:
				case 137:
				case 138:
				case 139:
				case 140:
				case 141:
					break;
				case 142:
				{
					GauntletChooseBuffData buffData = res.jData.ToObject<GauntletChooseBuffData>();
					UnitySingleton<UIManager>.instance.Show("Battle/ChooseGauntletBuff", LayerType.Popup, ViewTransitionType.Active, null, new ChooseGauntletBuffView.ViewData
					{
						buffData = buffData,
						requester = new Action<RequestJson>(this.SendRequest)
					}, LayerQueueType.Normal, "", 0.8f, false, null);
					return;
				}
				case 143:
				{
					GauntletChooseBuffData buffData2 = res.jData.ToObject<GauntletChooseBuffData>();
					ChooseGauntletBuffView chooseGauntletBuffView = UnitySingleton<UIManager>.instance.GetTopView(LayerType.Popup) as ChooseGauntletBuffView;
					if (!(chooseGauntletBuffView == null))
					{
						chooseGauntletBuffView.UpdateRerollBuffs(buffData2);
					}
					break;
				}
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x06007A93 RID: 31379 RVA: 0x00110ABB File Offset: 0x0010ECBB
		public void HideAllDialogs()
		{
			this.dialogs.ForEach(delegate(BaseUIView x)
			{
				if (x.gameObject.activeInHierarchy)
				{
					x.Hide();
				}
			});
		}

		// Token: 0x06007A94 RID: 31380 RVA: 0x00110AE7 File Offset: 0x0010ECE7
		private void Update()
		{
			if (this.loadingView)
			{
				this.loadingView.SetCancelable(this.cancelable);
			}
		}

		// Token: 0x06007A95 RID: 31381 RVA: 0x00110B08 File Offset: 0x0010ED08
		private void PrepareBattleStage()
		{
			if (LoadingController.isPvE())
			{
				LoadingController.battleStage = new PvEBattleStage(this.battleGameInfo, this.pveNode);
				UnitySingleton<StageManager>.instance.ClearAllStage();
				UnitySingleton<StageManager>.instance.PushStage(LoadingController.battleStage);
			}
			else
			{
				LoadingController.battleStage = new PvPBattleStage(this.battleGameInfo);
				UnitySingleton<StageManager>.instance.ClearAllStage();
				UnitySingleton<StageManager>.instance.PushStage(LoadingController.battleStage);
			}
			base.StartCoroutine(this.FinishLoadBattleData());
		}

		// Token: 0x06007A96 RID: 31382 RVA: 0x00110B84 File Offset: 0x0010ED84
		private void ShowLoadingAsync()
		{
			ValueTuple<string, BGData> loadingPrefabName = this.GetLoadingPrefabName();
			string item = loadingPrefabName.Item1;
			BGData item2 = loadingPrefabName.Item2;
			UnitySingleton<UIManager>.instance.Show(item, item2, LayerType.Panel, ViewTransitionType.Active, delegate(BaseUIView view)
			{
				this.loadingView = (BaseLoadingView)view;
				if (UnitySingleton<StageManager>.instance.stage.type == GameStage.StageType.Home)
				{
					int id = LoadingController.isPvE() ? RoguelikeData.RoguelikeTeamId : ClientData.CommonData.GetActiveTeamId();
					TeamData teamData = GameServerAPI.TeamsState.Find(id);
					if (teamData != null)
					{
						List<TeamMemberData> list = teamData.fighters;
						PlayerStats.PveBattleStats pveBattleStats = GameServerAPI.PlayerStats.pveBattleStats;
						List<PlayerStats.Fighter> list2;
						if (pveBattleStats == null)
						{
							list2 = null;
						}
						else
						{
							PlayerStats.JoinedTeam joinedTeam = pveBattleStats.joinedTeam;
							list2 = ((joinedTeam != null) ? joinedTeam.fighters : null);
						}
						List<PlayerStats.Fighter> list3 = list2;
						if (list3 != null && list3.Count > 0)
						{
							string myUserId = GameServerAPI.LoginState.userID;
							list3 = list3.FindAll((PlayerStats.Fighter e) => e.hp > 0);
							List<string> aliveIds = (from e in list3
							select BaseAxieData.ToPackedId(e.axie_type, (long)e.axie_id, myUserId)).ToList<string>();
							list = list.FindAll((TeamMemberData e) => aliveIds.Contains(e.PackedId));
						}
						if (LoadingController.isPvE())
						{
							((PvELoadingView)this.loadingView).SetTeamMembers(list);
						}
						else
						{
							this.loadingView.SetLeftTeam(teamData);
						}
					}
				}
				else
				{
					LoadingController.battleStage = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
					ValueTuple<TeamData, TeamData> valueTuple = this.Get2Teams(LoadingController.battleStage);
					TeamData item3 = valueTuple.Item1;
					TeamData item4 = valueTuple.Item2;
					if (item3 != null)
					{
						this.loadingView.SetLeftTeam(item3);
					}
					if (item4 != null)
					{
						this.loadingView.SetRightTeam(item4);
					}
				}
				this.loadingView.SetTargetProcess(0f).SetProcess(0f);
			}, new BaseLoadingView.ViewData
			{
				onCancel = new System.Action(this.CancelQueue)
			}, LayerQueueType.Normal, 0.5f, false);
		}

		// Token: 0x06007A97 RID: 31383 RVA: 0x00110BDC File Offset: 0x0010EDDC
		private void CancelQueue()
		{
			if (this.cancelable && BattleConnector.instance.IsConnected())
			{
				this.SendRequest(RequestJsons.Dequeue());
			}
		}

		// Token: 0x06007A98 RID: 31384 RVA: 0x00110BFD File Offset: 0x0010EDFD
		public IEnumerator FinishLoadBattleData()
		{
			yield return LoadingController.PreloadBattle();
			AsyncOperation op = Main.PreloadScene("CardBattle");
			op.allowSceneActivation = true;
			yield return new WaitUntil(() => op.isDone);
			if (this.loadingView)
			{
				this.loadingView.enabled = false;
			}
			yield break;
		}

		// Token: 0x06007A99 RID: 31385 RVA: 0x00110C0C File Offset: 0x0010EE0C
		private static void BackToHome()
		{
			BattleConnector.instance.SetOfflineMode(true);
			BattleConnector.instance.Disconnect(true);
			Main.LoadScene("Home", null);
		}

		// Token: 0x06007A9A RID: 31386 RVA: 0x00110C30 File Offset: 0x0010EE30
		[return: TupleElementNames(new string[]
		{
			"leftTeamData",
			"rightTeamData"
		})]
		private ValueTuple<TeamData, TeamData> Get2Teams(BattleStage stage)
		{
			if (((stage != null) ? stage.battleInfo : null) == null)
			{
				return new ValueTuple<TeamData, TeamData>(null, null);
			}
			TeamData teamData = new TeamData
			{
				id = stage.battleInfo.firstTeamId,
				owner = stage.battleInfo.firstClientId,
				name = I2L.team_id.Replace("{id}", stage.battleInfo.firstTeamId.ToString())
			};
			List<IFighterInfo> list = new List<IFighterInfo>();
			list.AddRange(stage.battleInfo.GetFighters());
			List<IFighterInfo> list2 = list.FindAll((IFighterInfo x) => x.teamIndex == 0);
			teamData.fighters = new List<TeamMemberData>();
			foreach (IFighterInfo fighterInfo in list2)
			{
				ValueTuple<AxieType, long, string> valueTuple = fighterInfo.packedId.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				string item3 = valueTuple.Item3;
				TeamMemberData teamMemberData = new TeamMemberData
				{
					id = item2,
					axieType = item,
					userID = item3,
					position = fighterInfo.position
				};
				RustFighterInfo rustFighterInfo = fighterInfo as RustFighterInfo;
				if (rustFighterInfo != null)
				{
					BaseAxieData baseAxieData = teamMemberData;
					FighterState state = rustFighterInfo.state;
					string genes;
					if (state == null)
					{
						genes = null;
					}
					else
					{
						FighterInfo info = state.Info;
						genes = ((info != null) ? info.Genes : null);
					}
					baseAxieData.genes = genes;
				}
				teamData.fighters.Add(teamMemberData);
			}
			TeamData teamData2 = new TeamData
			{
				id = stage.battleInfo.secondTeamId,
				owner = stage.battleInfo.secondClientId,
				name = I2L.team_id.Replace("{id}", stage.battleInfo.secondTeamId.ToString()),
				fighters = new List<TeamMemberData>()
			};
			foreach (IFighterInfo fighterInfo2 in list.FindAll((IFighterInfo x) => x.teamIndex == 1))
			{
				ValueTuple<AxieType, long, string> valueTuple2 = fighterInfo2.packedId.UnpackId();
				AxieType item4 = valueTuple2.Item1;
				long item5 = valueTuple2.Item2;
				string item6 = valueTuple2.Item3;
				TeamMemberData teamMemberData2 = new TeamMemberData
				{
					id = item5,
					axieType = item4,
					userID = item6,
					position = fighterInfo2.position
				};
				RustFighterInfo rustFighterInfo2 = fighterInfo2 as RustFighterInfo;
				if (rustFighterInfo2 != null)
				{
					BaseAxieData baseAxieData2 = teamMemberData2;
					FighterState state2 = rustFighterInfo2.state;
					string genes2;
					if (state2 == null)
					{
						genes2 = null;
					}
					else
					{
						FighterInfo info2 = state2.Info;
						genes2 = ((info2 != null) ? info2.Genes : null);
					}
					baseAxieData2.genes = genes2;
				}
				teamData2.fighters.Add(teamMemberData2);
			}
			if (GameServerAPI.LoginState.userID.Equals(stage.battleInfo.secondClientId))
			{
				return new ValueTuple<TeamData, TeamData>(teamData2, teamData);
			}
			return new ValueTuple<TeamData, TeamData>(teamData, teamData2);
		}

		// Token: 0x06007A9B RID: 31387 RVA: 0x00110F34 File Offset: 0x0010F134
		public static RequestJson GetStartMessage(RemoteStateData state)
		{
			string state2 = state.state;
			GameMode gameMode;
			if ((state2 == "queued" || state2 == "queuing") && HttpConstants.Current.gameModeDictV2.TryGetValue(state.data.mode, out gameMode))
			{
				return RequestJsons.StartMode(gameMode.startMessage);
			}
			return null;
		}

		// Token: 0x06007A9C RID: 31388 RVA: 0x00110F90 File Offset: 0x0010F190
		private ValueTuple<string, BGData> GetLoadingPrefabName()
		{
			if (LoadingController.isPvE())
			{
				return new ValueTuple<string, BGData>("Home/PvELoadingView", new BGData
				{
					Type = BGType.Prefab,
					BGName = "DecoredPopupBG",
					BGViewData = new DecoredPopupBGData
					{
						hexColor = "#8A5339"
					}
				});
			}
			return new ValueTuple<string, BGData>("Home/PvPLoadingView", null);
		}

		// Token: 0x06007A9D RID: 31389 RVA: 0x00110FE7 File Offset: 0x0010F1E7
		private void Awake()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x06007A9E RID: 31390 RVA: 0x00111018 File Offset: 0x0010F218
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnActionResponse));
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
			LoadingController.queueAction = null;
			LoadingController.startBattle = null;
			LoadingController.stateData = null;
			LoadingController.battleStage = null;
			if (BattleConnector.instance.webSocket != null)
			{
				BattleConnector.instance.webSocket.onClose -= LoadingController.WebSocketOnClose;
			}
		}

		// Token: 0x06007A9F RID: 31391 RVA: 0x00111094 File Offset: 0x0010F294
		private static bool isPvE()
		{
			if (LoadingController.queueAction != null)
			{
				return LoadingController.queueAction.GetActionType().ToString().ToLower().Contains("pve");
			}
			if (LoadingController.stateData == null)
			{
				return LoadingController.battleStage != null && LoadingController.battleStage.type == GameStage.StageType.BattlePvE;
			}
			if (LoadingController.stateData.isPvE())
			{
				return true;
			}
			string mode = LoadingController.stateData.data.mode;
			return mode != null && mode.ToLower().Contains("pve");
		}

		// Token: 0x06007AA0 RID: 31392 RVA: 0x00111126 File Offset: 0x0010F326
		public static IEnumerator PreloadBattle()
		{
			if (LoadingController.battleStage != null)
			{
				BattleGameInfo battleGameInfo = (BattleGameInfo)LoadingController.battleStage.battleInfo;
				BattleState battleState = battleGameInfo.battleState;
				yield return LoadingController.PreloadParallax(battleState);
				yield return LoadingController.PreloadSounds(battleState);
				yield return LoadingController.PreloadAccessories(battleState);
				battleState = null;
			}
			else
			{
				Debug.LogError("null battleStage");
			}
			yield break;
		}

		// Token: 0x06007AA1 RID: 31393 RVA: 0x0011112E File Offset: 0x0010F32E
		private static IEnumerator PreloadAccessories(BattleState battleState)
		{
			bool done = false;
			UserAxieAccessoryData accessoryData = Locators.DataSystem.Get<UserAxieAccessoryData>(null);
			List<long> list = (from fighter in battleState.Fighters
			where fighter.Info.IsAxie()
			where fighter.AxieType(battleState) == 1
			select fighter.Info.Id.UnpackId().Item2 into axieId
			where !accessoryData.Has(axieId.ToString())
			select axieId).ToList<long>();
			if (list.Count > 0 && HttpConstants.Current.accessory.enable)
			{
				Locator<GameAPIService>.Instance.GetAxieAccessories(list, delegate
				{
					done = true;
				});
			}
			else
			{
				done = true;
			}
			yield return new WaitUntil(() => done);
			yield break;
		}

		// Token: 0x06007AA2 RID: 31394 RVA: 0x0011113D File Offset: 0x0010F33D
		private static IEnumerator PreloadParallax(BattleState battleState)
		{
			string text = "";
			PvEBattleStage pvEBattleStage = LoadingController.battleStage as PvEBattleStage;
			if (pvEBattleStage != null && pvEBattleStage.Node != null)
			{
				text = pvEBattleStage.Node.background;
			}
			if (text.IsNotOk())
			{
				text = Locators.DataSystem.Get<BattleBGMusicConfig>(null).GetBattleBG(battleState.BattleInfo.BattleType);
			}
			bool done = false;
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(text, delegate(string s, GameObject o)
			{
				done = true;
			}, null);
			yield return new WaitUntil(() => done);
			yield break;
		}

		// Token: 0x06007AA3 RID: 31395 RVA: 0x0011114C File Offset: 0x0010F34C
		private static IEnumerator PreloadSounds(BattleState battleState)
		{
			SkillEffect.asyncLoader = new Action<string, Action<SkillEffect>>(LoadingController.SkillEffectLoader);
			BuffEffect.asyncLoader = new Action<string, Action<BuffEffect>>(LoadingController.BuffEffectLoader);
			UnitySingleton<SkillSoundFx>.instance.getVolumn = (() => UserSettings.SfxVolume);
			UnitySingleton<SkillSoundFx>.instance.asyncLoader = new Action<string[], Action<Dictionary<string, AudioClip>>>(LoadingController.PreloadSkillSounds);
			UnitySingleton<BuffSoundFx>.instance.getVolumn = (() => UserSettings.SfxVolume);
			UnitySingleton<BuffSoundFx>.instance.asyncLoader = new Action<string[], Action<Dictionary<string, AudioClip>>>(LoadingController.PreloadBuffSounds);
			bool isDone = false;
			LoadingController.PreloadAssetsAsync(delegate
			{
				isDone = true;
			});
			yield return new WaitUntil(() => isDone);
			yield break;
		}

		// Token: 0x06007AA4 RID: 31396 RVA: 0x00111154 File Offset: 0x0010F354
		private static void PreloadAssetsAsync(System.Action callback)
		{
			LoadingController.<PreloadAssetsAsync>d__35 <PreloadAssetsAsync>d__;
			<PreloadAssetsAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<PreloadAssetsAsync>d__.callback = callback;
			<PreloadAssetsAsync>d__.<>1__state = -1;
			<PreloadAssetsAsync>d__.<>t__builder.Start<LoadingController.<PreloadAssetsAsync>d__35>(ref <PreloadAssetsAsync>d__);
		}

		// Token: 0x06007AA5 RID: 31397 RVA: 0x0011118C File Offset: 0x0010F38C
		private static void SkillEffectLoader(string address, Action<SkillEffect> callback)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>("battle-vfx/" + address, delegate(string _, GameObject b)
			{
				SkillEffect skillEffect;
				if (b != null && !b.TryGetComponent<SkillEffect>(out skillEffect))
				{
					skillEffect = b.AddComponent<SkillEffect>();
					skillEffect.CopyData();
				}
				Action<SkillEffect> callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2((b == null) ? null : b.GetComponent<SkillEffect>());
			}, null);
		}

		// Token: 0x06007AA6 RID: 31398 RVA: 0x001111C8 File Offset: 0x0010F3C8
		private static void BuffEffectLoader(string address, Action<BuffEffect> callback)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>("battle-vfx/" + address, delegate(string _, GameObject b)
			{
				if (b != null)
				{
					BuffEffect buffEffect;
					if (!b.TryGetComponent<BuffEffect>(out buffEffect))
					{
						buffEffect = b.AddComponent<BuffEffect>();
						buffEffect.CopyData();
					}
					Action<BuffEffect> callback2 = callback;
					if (callback2 != null)
					{
						callback2(buffEffect);
					}
				}
				Action<BuffEffect> callback3 = callback;
				if (callback3 == null)
				{
					return;
				}
				callback3(null);
			}, null);
		}

		// Token: 0x06007AA7 RID: 31399 RVA: 0x00111204 File Offset: 0x0010F404
		private static void PreloadBuffSounds(string[] keys, Action<Dictionary<string, AudioClip>> callback)
		{
			List<AudioClip> list = new List<AudioClip>();
			foreach (string str in keys)
			{
				AudioClip item = UnitySingleton<MasterAssetDB>.instance.Get<AudioClip>("battle-sfx/" + str);
				list.Add(item);
			}
			if (callback != null)
			{
				callback((from x in list
				where x
				select x).Distinct<AudioClip>().ToDictionary((AudioClip x) => x.name, (AudioClip x) => x));
			}
		}

		// Token: 0x06007AA8 RID: 31400 RVA: 0x001112C0 File Offset: 0x0010F4C0
		private static void PreloadSkillSounds(string[] keys, Action<Dictionary<string, AudioClip>> callback)
		{
			List<AudioClip> list = new List<AudioClip>();
			foreach (string str in keys)
			{
				AudioClip item = UnitySingleton<MasterAssetDB>.instance.Get<AudioClip>("battle-sfx/" + str);
				list.Add(item);
			}
			if (callback != null)
			{
				callback((from x in list
				where x
				select x).Distinct<AudioClip>().ToDictionary((AudioClip x) => x.name, (AudioClip x) => x));
			}
		}

		// Token: 0x06007AA9 RID: 31401 RVA: 0x0011137C File Offset: 0x0010F57C
		public void SendRequest(RequestJson message)
		{
			if (this.isTutorialPvp)
			{
				this.tutorialServer.SendRequest(message);
				return;
			}
			BattleConnector.instance.SendRequest(message);
		}

		// Token: 0x06007AAA RID: 31402 RVA: 0x0011139F File Offset: 0x0010F59F
		private void InstallTutorialServer()
		{
			this.tutorialServer = base.gameObject.AddComponent<RpsTutorialServer>();
			this.tutorialServer.jsonReceiver = this;
			this.tutorialServer.StartRun();
		}

		// Token: 0x040035C8 RID: 13768
		public static FluxAction queueAction;

		// Token: 0x040035C9 RID: 13769
		public static RequestJson startBattle;

		// Token: 0x040035CA RID: 13770
		public static RemoteStateData stateData;

		// Token: 0x040035CB RID: 13771
		public static BattleStage battleStage;

		// Token: 0x040035CC RID: 13772
		public bool cancelable;

		// Token: 0x040035CD RID: 13773
		private BaseLoadingView loadingView;

		// Token: 0x040035CE RID: 13774
		private BattleGameInfo battleGameInfo;

		// Token: 0x040035CF RID: 13775
		private PvEBattleStage.NodeData pveNode;

		// Token: 0x040035D0 RID: 13776
		private bool isTutorialPvp;

		// Token: 0x040035D1 RID: 13777
		private List<BaseUIView> dialogs = new List<BaseUIView>();

		// Token: 0x040035D2 RID: 13778
		private RpsStartedData rpsData;

		// Token: 0x040035D3 RID: 13779
		private int rpsTryCount;

		// Token: 0x040035D4 RID: 13780
		private RpsTutorialServer tutorialServer;
	}
}
