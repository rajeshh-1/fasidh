using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Axie.Sandbox;
using Axie.Tutorial;
using Axie.Vfx;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using EasyButtons;
using Home.RoguelikePVE;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Origin.Common;
using Origin.State;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using Steit.Builtins;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000696 RID: 1686
	public class BattleController : MonoBehaviour, IBaseLauncher
	{
		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x060054FC RID: 21756 RVA: 0x0008CCB7 File Offset: 0x0008AEB7
		// (set) Token: 0x060054FD RID: 21757 RVA: 0x0008CCBF File Offset: 0x0008AEBF
		public BattleProcessor connection { get; set; }

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x060054FE RID: 21758 RVA: 0x0008CCC8 File Offset: 0x0008AEC8
		public EndBattleData.Data reward
		{
			get
			{
				return this.connection.battleReward;
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x060054FF RID: 21759 RVA: 0x0008CCD5 File Offset: 0x0008AED5
		private Queue<Origin.State.Action> pendingActions
		{
			get
			{
				if (this.connection != null)
				{
					return this.connection.pendingActions;
				}
				return new Queue<Origin.State.Action>();
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06005500 RID: 21760 RVA: 0x0008CCF6 File Offset: 0x0008AEF6
		private Dictionary<uint, ActionMessage> rawMessages
		{
			get
			{
				if (this.connection != null)
				{
					return this.connection.rawMessages;
				}
				return new Dictionary<uint, ActionMessage>();
			}
		}

		// Token: 0x06005501 RID: 21761 RVA: 0x0008CD17 File Offset: 0x0008AF17
		private IEnumerator InitConnection()
		{
			if (BattleData.instance.liveMode == LiveMode.Replay)
			{
				this.connection = base.gameObject.AddComponent<ReplayBattleProcessor>();
			}
			else if (BattleData.instance.liveMode == LiveMode.LiveView)
			{
				this.connection = base.gameObject.AddComponent<LiveViewBattleProcessor>();
			}
			else if (BattleData.instance.liveMode == LiveMode.Live)
			{
				if (this.gameInfo.battleType == "tutorial_pve" || this.gameInfo.battleType == "tutorial_pvp")
				{
					this.connection = base.gameObject.AddComponent<LiveBattleTutorialProcessor>();
				}
				else if (this.gameInfo.battleType.Contains("tutorial_replay"))
				{
					this.connection = base.gameObject.AddComponent<ReplayTutorialBattleProcessor>();
				}
				else
				{
					this.connection = base.gameObject.AddComponent<LiveBattleProcessor>();
				}
			}
			else
			{
				Log.Error("Not implemented here", null);
			}
			this.connection.controller = this;
			this.connection.battleState = this.battleState;
			BattleProcessor connection = this.connection;
			connection.OnNewRawMessage = (UnityAction<ActionMessage>)Delegate.Combine(connection.OnNewRawMessage, new UnityAction<ActionMessage>(this.OnNewRawMessage));
			BattleProcessor connection2 = this.connection;
			connection2.OnNewRawMessage = (UnityAction<ActionMessage>)Delegate.Combine(connection2.OnNewRawMessage, new UnityAction<ActionMessage>(this.UpdateTimeToEndTurn));
			BattleProcessor connection3 = this.connection;
			connection3.OnNewRawMessage = (UnityAction<ActionMessage>)Delegate.Combine(connection3.OnNewRawMessage, new UnityAction<ActionMessage>(this.PrepareNextActions));
			this.connection.InitConnection();
			if (BattleData.instance.liveMode != LiveMode.LiveView)
			{
				yield break;
			}
			this.liveViewGotLogs = false;
			BattleConnector.instance.SendRequest(RequestJsons.GetActionLogsForViewer(0, 9999));
			WebSocketConnector.binaryResponseEvent.AddListener(new UnityAction<ResponseBinary>(this.OnBinaryResponseForViewer));
			yield return new WaitUntil(() => this.liveViewGotLogs);
			WebSocketConnector.binaryResponseEvent.RemoveListener(new UnityAction<ResponseBinary>(this.OnBinaryResponseForViewer));
			yield break;
		}

		// Token: 0x06005502 RID: 21762 RVA: 0x0008CD28 File Offset: 0x0008AF28
		private void PrepareNextActions(ActionMessage _)
		{
			foreach (Origin.State.Action action in this.pendingActions)
			{
				this.PrepareNextAction(action);
			}
		}

		// Token: 0x06005503 RID: 21763 RVA: 0x0008CD7C File Offset: 0x0008AF7C
		private void UpdateTimeToEndTurn(ActionMessage actionMessage)
		{
			this.battleState.turnRemainTime = (float)actionMessage.GetTimeToTurnEnd();
		}

		// Token: 0x06005504 RID: 21764 RVA: 0x0008CD90 File Offset: 0x0008AF90
		private void OnNewRawMessage(ActionMessage message)
		{
			if (BattleData.instance.liveMode == LiveMode.LiveView)
			{
				return;
			}
			this.ShowClock(message);
			if (BattleData.instance.liveMode == LiveMode.Replay)
			{
				return;
			}
			List<IState> source = (from x in message.Actions.SelectMany((Origin.State.Action x) => x.GetChildrenActions())
			where x != null
			select x).ToList<IState>();
			using (List<Origin.State.Action.ChangeChimeraWave>.Enumerator enumerator = (from x in source
			select x as Origin.State.Action.ChangeChimeraWave into x
			where x != null
			select x).ToList<Origin.State.Action.ChangeChimeraWave>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ChimeraWaveNumber > this.battleState.ChimeraWaveNumber)
					{
						this.changingWave = true;
						break;
					}
				}
			}
			List<Origin.State.Action.EnergyLoss> list = (from x in source
			select x as Origin.State.Action.EnergyLoss into x
			where x != null
			select x).ToList<Origin.State.Action.EnergyLoss>();
			List<Origin.State.Action.EnergyGain> list2 = (from x in source
			select x as Origin.State.Action.EnergyGain into x
			where x != null
			select x).ToList<Origin.State.Action.EnergyGain>();
			List<Origin.State.Action.EnergyTransfer> list3 = (from x in source
			select x as Origin.State.Action.EnergyTransfer into x
			where x != null
			select x).ToList<Origin.State.Action.EnergyTransfer>();
			foreach (Origin.State.Action.EnergyLoss energyLoss in list)
			{
				this.battleState.Players[(int)energyLoss.PlayerIndex].EnergyClient -= (int)energyLoss.EnergyAmount;
			}
			foreach (Origin.State.Action.EnergyGain energyGain in list2)
			{
				this.battleState.Players[(int)energyGain.PlayerIndex].EnergyClient += (int)energyGain.EnergyAmount;
			}
			foreach (Origin.State.Action.EnergyTransfer energyTransfer in list3)
			{
				this.battleState.Players[(int)energyTransfer.FromPlayerIndex].EnergyClient -= (int)energyTransfer.EnergyAmount;
				this.battleState.Players[(int)energyTransfer.ToPlayerIndex].EnergyClient += (int)energyTransfer.EnergyAmount;
			}
			foreach (Origin.State.Action.UpdateKeepableCards updateKeepableCards in (from x in source
			select x as Origin.State.Action.UpdateKeepableCards into x
			where x != null
			select x).ToList<Origin.State.Action.UpdateKeepableCards>())
			{
				this.battleState.Players[(int)updateKeepableCards.PlayerIndex].KeepableCardsClient = (int)updateKeepableCards.Value;
			}
		}

		// Token: 0x06005505 RID: 21765 RVA: 0x0008D19C File Offset: 0x0008B39C
		private void OnBinaryResponseForViewer(IResponseBinary responseBinary)
		{
			ResponseBinary responseBinary2 = responseBinary as ResponseBinary;
			if (((responseBinary2 != null) ? responseBinary2.binaryMessage : null) == null)
			{
				return;
			}
			if (responseBinary2.binaryMessage.TheActionsMessageVariant == null)
			{
				return;
			}
			List<ActionMessage> list = (from x in responseBinary2.binaryMessage.TheActionsMessageVariant.Messages
			orderby x.Index
			select x).ToList<ActionMessage>();
			List<ResponseBinary> list2 = new List<ResponseBinary>();
			foreach (ActionMessage actionMessage in list)
			{
				list2.Add(new ResponseBinary
				{
					messageIndex = (int)actionMessage.Index,
					messageName = "ActionMessage",
					binaryMessage = new BinaryMessage(null)
					{
						Variant = actionMessage
					}
				});
				foreach (Origin.State.Action iState in actionMessage.GetActions())
				{
					ActionProcessor.ReplayAction(this.battleState, iState, 0);
				}
			}
			this.battleState.ApplyDataToFighters(null);
			BattleConnector.instance.messageQueue.Clear();
			BattleConnector.instance.unOrderedMessages.Clear();
			BattleConnector.instance.orderedMessages = list2;
			this.liveViewGotLogs = true;
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06005506 RID: 21766 RVA: 0x0008D304 File Offset: 0x0008B504
		// (set) Token: 0x06005507 RID: 21767 RVA: 0x0008D30C File Offset: 0x0008B50C
		public int mainViewTeam { get; private set; }

		// Token: 0x06005508 RID: 21768 RVA: 0x0008D318 File Offset: 0x0008B518
		protected void Awake()
		{
			foreach (BattlePlayerInfo battlePlayerInfo in this.playerInfosNormal)
			{
				battlePlayerInfo.endturnButton.SafeActive(false);
			}
			this._battleStage = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
			if (this._battleStage == null)
			{
				return;
			}
			PvEBattleStage pvEBattleStage = this._battleStage as PvEBattleStage;
			if (pvEBattleStage != null)
			{
				this.pveNode = pvEBattleStage.Node;
			}
			this.gameInfo = (this._battleStage.battleInfo as BattleGameInfo);
			if (this.gameInfo == null)
			{
				return;
			}
			this.battleState = this.gameInfo.battleState;
			this.mainViewTeam = this.battleState.myIndex;
			SandboxDefine.isOn = delegate()
			{
				if (!CheatConfig.instance.sandboxUI)
				{
					return false;
				}
				BattleState battleState = this.battleState;
				string key = ((battleState != null) ? battleState.BattleInfo.BattleType : null) ?? string.Empty;
				GameMode gameMode;
				return HttpConstants.Current.gameModeDictV2.TryGetValue(key, out gameMode) && gameMode.sandboxUI;
			};
			ActionProcessor.ClearAllListeners();
			DelayRunner.Clear();
			this.ClearStateListeners();
			this.tutorialTipView.Hide();
			this.InitParallax();
			bool uicustom = this.gameInfo.battleType == "pve";
			foreach (BattlePlayerInfo battlePlayerInfo2 in this.playerInfosNormal)
			{
				battlePlayerInfo2.SetUICustom(uicustom);
			}
			MorphVfxRenderHandler handler = Locator<SpineRenderSystem>.Instance.GetHandler<MorphVfxRenderHandler>();
			if (handler != null)
			{
				handler.Enable = (this.gameInfo.battleType != "haunted");
			}
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x0008D494 File Offset: 0x0008B694
		private IEnumerator Start()
		{
			yield return this.InitConnection();
			this.InitStateListeners();
			this.InitData();
			this.InitEventListeners();
			yield return base.StartCoroutine(this.InitView());
			this.InitDataAfterView();
			if (this.battleState.startMessageIndex == -1)
			{
				this.connection.RequestGameReady();
			}
			yield return new WaitForSeconds(0.3f);
			yield return this.ShowTurnOrder();
			this.StartBattle();
			this.initialized = true;
			PvPLoadingView.isJustCancel = false;
			SignalHub.Emit<MatchStartSignal>(new MatchStartSignal
			{
				battleInfo = this.gameInfo
			});
			yield break;
		}

		// Token: 0x0600550A RID: 21770 RVA: 0x0008D4A3 File Offset: 0x0008B6A3
		private IEnumerator ShowTurnOrder()
		{
			bool hidden = false;
			UnitySingleton<UIManager>.instance.Show("Battle/BattleTurn", LayerType.Popup, ViewTransitionType.Active, null, new BattleTurnView.ViewData
			{
				yourTurn = ((long)this.mainViewTeam == (long)((ulong)this.battleState.TurnPlayerIndex)),
				userID = this.battleState.Players[this.mainViewTeam].Info.UserId,
				onHidden = delegate()
				{
					hidden = true;
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
			yield return new WaitUntil(() => hidden);
			yield break;
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x0008D4B4 File Offset: 0x0008B6B4
		private void StartBattle()
		{
			GameMode gameMode = this.battleState.gameMode;
			GameModeVisual gameModeVisual;
			if (gameMode != null && HttpConstants.Current.gameModeVisualDictV2.TryGetValue(gameMode.stateMode, out gameModeVisual))
			{
				Time.timeScale = gameModeVisual.timeScale;
			}
			else
			{
				Time.timeScale = 1f;
			}
			this.DestroyMainChildren();
			this.battleState.ApplyDataToFighters(null);
			this.ApplyCardPlayHints(this.battleState.cardPlayHints);
			this.autoEndturnController.OnReady(this);
			if (this.battleState.Winner.IsSome)
			{
				if (BattleData.instance.liveMode == LiveMode.LiveView)
				{
					BattleConnector.instance.SendRequest(RequestJsons.CancelLiveView());
				}
				this.OnGameOver();
				return;
			}
			this.ShowMorphEffect();
		}

		// Token: 0x0600550C RID: 21772 RVA: 0x0008D56C File Offset: 0x0008B76C
		private void ShowMorphEffect()
		{
			string battleType = this.battleState.BattleInfo.BattleType;
			foreach (FighterState fighterState in this.battleState.Fighters)
			{
				if (fighterState.IsAlive && fighterState.Info.IsMorphed())
				{
					FighterFigure fighterView = this.GetFighterView(fighterState.FighterId);
					if (battleType == "haunted")
					{
						fighterView.StartHauntedMorph(fighterState);
					}
					else
					{
						fighterView.StartMorphing(fighterState);
					}
				}
			}
		}

		// Token: 0x0600550D RID: 21773 RVA: 0x0008D610 File Offset: 0x0008B810
		private void InitData()
		{
			this.battleState.SetPlayerNFighterToCards();
			foreach (PlayerState playerState in this.battleState.Players)
			{
				playerState.castedCards.Clear();
			}
			foreach (CardState cardState in this.battleState.AllCards())
			{
				this.GetOrCreateCardInfo(cardState);
			}
			foreach (CardState cardState2 in this.battleState.AllCards())
			{
				this.GetOrCreateCardInfo(cardState2);
			}
		}

		// Token: 0x0600550E RID: 21774 RVA: 0x0008D708 File Offset: 0x0008B908
		private void InitDataAfterView()
		{
			foreach (PlayerState playerState in this.battleState.Players)
			{
				playerState.ResetEnergyClient((int)playerState.Energy);
				playerState.ResetKeepableCardsClient((int)playerState.KeepableCardsNumber);
			}
		}

		// Token: 0x0600550F RID: 21775 RVA: 0x0008D770 File Offset: 0x0008B970
		private void DestroyMainChildren()
		{
			foreach (object obj in UnitySingleton<Main>.instance.transform)
			{
				UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}

		// Token: 0x06005510 RID: 21776 RVA: 0x0008D7D0 File Offset: 0x0008B9D0
		private void InitEventListeners()
		{
			this.RegisterCardBattleListener(CardBattleEventID.OnPickCard, delegate(object param)
			{
				this.OnPickCardEvent((PickCardParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSurrenderBattle, delegate(object param)
			{
				this.connection.RequestSurrender();
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSelectFighter, delegate(object param)
			{
				FighterFigure figure = param as FighterFigure;
				if (figure != null)
				{
					FighterState fighterState = this.battleState.Fighters.First((FighterState x) => x.FighterId == figure.fighterId);
					UnitySingleton<UIManager>.instance.Show("Battle/InGameFighterInfo", LayerType.Popup, ViewTransitionType.Active, null, fighterState, LayerQueueType.Normal, "", 0.8f, true, null);
					FighterState fighterState2 = this.battleState.Fighters.FirstOrDefault((FighterState x) => x.FighterId == figure.fighterId);
					if (fighterState2 != null && (ulong)fighterState2.PlayerIndex != (ulong)((long)this.mainViewTeam))
					{
						SignalHub.Emit<OpponentInfoSignal>(new OpponentInfoSignal
						{
							isPVE = this.battleState.PveNodeId.IsSome,
							fighterName = ((fighterState != null) ? fighterState.Info.Name : null)
						});
					}
				}
			});
			this.RegisterCardBattleListener(CardBattleEventID.ReceiveDirectMessage, new Action<object>(this.OnDirectMessage));
			this.RegisterCardBattleListener(CardBattleEventID.OnNonFighterStatuses, new Action<object>(this.OnSetFighterStatuses));
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x0008D840 File Offset: 0x0008BA40
		private void OnDirectMessage(object p)
		{
			DirectMessage directMessage = JsonConvert.DeserializeObject<DirectMessage>(((DirectMessageData)p).message.FromBase64());
			if (directMessage == null)
			{
				return;
			}
			if (directMessage.ft == "chat" && HttpConstants.Current.battle.chatEnable)
			{
				UnitySingleton<UIManager>.instance.Show("Battle/InGameChat", LayerType.Popup, ViewTransitionType.Active, null, directMessage.dt, LayerQueueType.Normal, "", 0f, false, null);
			}
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x0008D8B0 File Offset: 0x0008BAB0
		private void OnApplicationQuit()
		{
			if (this.gameInfo == null || this.battleState == null)
			{
				return;
			}
			if ((this.gameInfo.battleType == "tutorial_pve" || this.gameInfo.battleType == "tutorial_pvp") && !this.battleState.Winner.IsSome && BattleData.instance.liveMode == LiveMode.Live)
			{
				this.connection.RequestSurrender();
			}
		}

		// Token: 0x06005513 RID: 21779 RVA: 0x0008D925 File Offset: 0x0008BB25
		private void FixedUpdate()
		{
			this.battleState.turnRemainTime -= Time.unscaledDeltaTime;
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x0008D93E File Offset: 0x0008BB3E
		private void Update()
		{
			if (!this.initialized)
			{
				return;
			}
			this.UpdateShortcutKeys();
			this.CheckBreakAfk();
			DelayRunner.Update();
			if (this.isGameOver)
			{
				return;
			}
			this.UpdateActionProcessor();
			this.UpdatePlayerInputs();
			this.UpdateCardVisuals();
			this.SortFighterViews();
		}

		// Token: 0x06005515 RID: 21781 RVA: 0x0008D97C File Offset: 0x0008BB7C
		private void UpdateActionProcessor()
		{
			if ((this.actionProcessor == null || this.actionProcessor.completed) && this.waitingCount <= 0)
			{
				if (this.pendingActions.Count > 0)
				{
					this.ProcessNextAction();
					return;
				}
				if (this.battleState.Winner.IsSome)
				{
					this.OnGameOver();
				}
			}
		}

		// Token: 0x06005516 RID: 21782 RVA: 0x0008D9DC File Offset: 0x0008BBDC
		private void ProcessNextAction()
		{
			Origin.State.Action action = this.pendingActions.Peek();
			if (!this.actionSlower.ShouldPlayAction(this, action))
			{
				return;
			}
			if (!ActionProcessor.ShouldProcessAction(action))
			{
				return;
			}
			action = this.pendingActions.Dequeue();
			this.PrepareNextAction(action);
			if (this.pendingActions.Count > 0)
			{
				Origin.State.Action action2 = this.pendingActions.Peek();
				this.PrepareNextAction(action2);
			}
			this.ApplyCardPlayHints(action.MessageIndex);
			this.actionProcessor = this.CreateMono<ActionProcessor>();
			this.actionProcessor.Setup(this, null);
			this.actionSlower.BeginPlayAction(action);
			this.actionProcessor.Process(action, delegate(Origin.State.Action act)
			{
				this.actionSlower.EndPlayAction(act);
				this.ApplyCardPlayHints(act.MessageIndex);
				if (this.pendingActions.Count == 0)
				{
					this.funnyController.OnEmptyPendingActions();
				}
			});
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x0008DA8B File Offset: 0x0008BC8B
		public void ApplyCardPlayHints()
		{
			if (this.actionProcessor != null)
			{
				this.ApplyCardPlayHints(this.actionProcessor.state.MessageIndex);
			}
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x0008DAB4 File Offset: 0x0008BCB4
		private void ApplyCardPlayHints(uint messageIndex)
		{
			if (this.rawMessages.ContainsKey(messageIndex))
			{
				this.battleState.cardPlayHints = this.rawMessages[messageIndex].CardPlayHints.ToList<CardPlayHint>();
				this.ApplyCardPlayHints(this.rawMessages[messageIndex].CardPlayHints);
			}
		}

		// Token: 0x06005519 RID: 21785 RVA: 0x0008DB08 File Offset: 0x0008BD08
		private void ApplyCardPlayHints(IList<CardPlayHint> cardPlayHints)
		{
			using (List<CardState>.Enumerator enumerator = this.battleState.AllCards().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CardState cardState = enumerator.Current;
					CardPlayHint hint = cardPlayHints.FirstOrDefault((CardPlayHint h) => h.CardId == cardState.uniqueId);
					cardState.SetHint(hint);
					this.PostCardBattleEvent(CardBattleEventID.OnCardChangeHint, cardState);
				}
			}
		}

		// Token: 0x0600551A RID: 21786 RVA: 0x0008DB90 File Offset: 0x0008BD90
		public void OnGameOver()
		{
			Time.timeScale = 1f;
			this.isGameOver = true;
			this.PostCardBattleEvent(CardBattleEventID.OnShowingGameOver);
			this.tutorialTipView.Hide();
			this.clockView.Restart(0, int.MinValue);
			BattleStage stageAs = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
			BattleResultType type;
			if ((ulong)this.battleState.Winner.ValueOrDefault == (ulong)((long)this.mainViewTeam))
			{
				type = BattleResultType.Win;
				stageAs.result = BattleResultType.Win;
			}
			else if ((ulong)this.battleState.Winner.ValueOrDefault == (ulong)((long)(1 - this.mainViewTeam)))
			{
				type = BattleResultType.Lose;
				stageAs.result = BattleResultType.Lose;
			}
			else
			{
				type = BattleResultType.Draw;
				stageAs.result = BattleResultType.Draw;
			}
			string winnerId = string.Empty;
			int valueOrDefault = (int)this.battleState.Winner.ValueOrDefault;
			if (valueOrDefault >= 0 && valueOrDefault < this.battleState.Players.Count)
			{
				winnerId = this.battleState.Players[valueOrDefault].Info.UserId;
			}
			BattleResult battleResult = new BattleResult
			{
				type = type,
				winnerId = winnerId,
				isLiveView = (BattleData.instance.liveMode == LiveMode.LiveView)
			};
			bool flag = BattleData.instance.liveMode == LiveMode.Replay || BattleData.instance.liveMode == LiveMode.LiveView;
			float faderAlpha = BattleType.isTutorial(this.battleState.BattleInfo.BattleType) ? 0.001f : 0.8f;
			if (!flag)
			{
				SignalHub.Emit<MatchEndedSignal>(new MatchEndedSignal
				{
					battleInfo = this.gameInfo
				});
			}
			this.hideUI();
			this.CheckRankUp();
			if (this.gameInfo.battleType == "tutorial_pve")
			{
				this.QuitToHome(0f, false);
				return;
			}
			if (this.gameInfo.battleType == "pve")
			{
				this.GameOverPvE(battleResult);
				return;
			}
			UnitySingleton<UIManager>.instance.Show("GameOver", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView view)
			{
				((GameOver)view).onConfirmed = delegate()
				{
					this.QuitToHome(0f, false);
				};
			}, new GameOver.ViewData
			{
				battleResult = battleResult,
				controller = this
			}, LayerQueueType.Normal, "", faderAlpha, false, null);
		}

		// Token: 0x0600551B RID: 21787 RVA: 0x0008DD8C File Offset: 0x0008BF8C
		private void hideUI()
		{
			this.centerCardSlot.SafeActive(false);
			this.castingCardSlot.SafeActive(false);
			this.navigationBar.DOAnchorPosY(180f, 0.6f, false);
			foreach (BattlePlayerInfo battlePlayerInfo in this.playerInfos)
			{
				battlePlayerInfo.endturnButton.SafeActive(false);
			}
			this.optionButton.SafeActive(false);
			this.chatButtons.ForEach(delegate(Button x)
			{
				x.SafeActive(false);
			});
			this.historyButtons.ForEach(delegate(Button x)
			{
				x.SafeActive(false);
			});
			this.lunarTributeButton.SafeActive(false);
			foreach (BattlePlayerInfo battlePlayerInfo2 in this.playerInfos)
			{
				battlePlayerInfo2.energyView.SafeActive(false);
				battlePlayerInfo2.discardPileView.SafeActive(false);
				battlePlayerInfo2.drawPileView.SafeActive(false);
				battlePlayerInfo2.banishPileView.SafeActive(false);
				battlePlayerInfo2.handController.SafeActive(false);
			}
			foreach (FighterFigure fighterFigure in from view in this.fighterViews
			where view != null
			select view)
			{
				fighterFigure.hpBar.SafeActive(false);
			}
			foreach (CommonCard commonCard in this.castingCardSlot.GetComponentsInChildren<CommonCard>())
			{
				this.DropCastingCard(commonCard.uniqueId, PileType.Discard, null);
			}
		}

		// Token: 0x0600551C RID: 21788 RVA: 0x0008DF88 File Offset: 0x0008C188
		private void CheckRankUp()
		{
			BattleController.<CheckRankUp>d__49 <CheckRankUp>d__;
			<CheckRankUp>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CheckRankUp>d__.<>1__state = -1;
			<CheckRankUp>d__.<>t__builder.Start<BattleController.<CheckRankUp>d__49>(ref <CheckRankUp>d__);
		}

		// Token: 0x0600551D RID: 21789 RVA: 0x0008DFB8 File Offset: 0x0008C1B8
		public List<UserItem> GetRewards()
		{
			EndBattleData.Data reward = this.reward;
			List<UserItem> list = ((reward != null) ? reward.items : null) ?? new List<UserItem>();
			if (!HttpConstants.Current.common.enableNewRewardLogic)
			{
				UserItemsData userItems = GameServerAPI.UserItems;
				list = (from x in list.Select(delegate(UserItem x)
				{
					UserItem userItem = userItems.Find(x.itemID);
					int quantity = x.quantity - ((userItem != null) ? userItem.quantity : 0);
					return new UserItem
					{
						itemID = x.itemID,
						quantity = quantity
					};
				})
				where x.quantity != 0
				select x).ToList<UserItem>();
				list = (from x in list
				where x.quantity > 0
				select x).ToList<UserItem>();
			}
			return list;
		}

		// Token: 0x0600551E RID: 21790 RVA: 0x0008E06C File Offset: 0x0008C26C
		private void AddBattleStateListeners()
		{
			BattleState.OnTurnNumberUpdate += delegate(object _, FieldUpdateEventArgs<uint, BattleState> e)
			{
				if (e.NewValue != e.OldValue)
				{
					DelayRunner.RunNextFrame(new System.Action(this.BattleState_OnTurnUpdate));
				}
			};
			BattleState.OnTurnPlayerIndexUpdate += delegate(object _, FieldUpdateEventArgs<uint, BattleState> e)
			{
				if (e.NewValue != e.OldValue)
				{
					DelayRunner.RunNextFrame(delegate
					{
						this.BattleState_OnTurnPlayerIndexUpdate(e.NewValue, e.OldValue, e.Container);
					});
				}
			};
			BattleState.OnChimeraWaveNumberUpdate += delegate(object _, FieldUpdateEventArgs<uint, BattleState> e)
			{
				if (e.NewValue != e.OldValue && e.NewValue > 0U)
				{
					if (this.actionProcessor != null && this.actionProcessor.isActiveAndEnabled)
					{
						this.actionProcessor.delayFinish = 4.5f;
					}
					DelayRunner.RunNextFrame(delegate
					{
						this.BattleState_OnChimeraWaveNumberUpdate(e.NewValue, e.OldValue, e.Container);
					});
				}
			};
			this.battleState.CardDict.OnInsert += delegate(object _, MapInsertEventArgs<CardState, StateMap<CardState>> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.BattleState_Cards_OnPush));
			};
			this.battleState.Fighters.OnPop += delegate(object _, ListPopEventArgs<FighterState, StateList<FighterState>> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.Fighters_OnPop(e.Item);
				});
			};
			this.battleState.Statuses.OnPush += delegate(object sender, ListPushEventArgs<StatusState, StateList<StatusState>> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			this.battleState.Statuses.OnPop += delegate(object _, ListPopEventArgs<StatusState, StateList<StatusState>> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			this.battleState.Statuses.OnUpdate += delegate(object _, FieldUpdateEventArgs<StatusState, StateList<StatusState>> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			using (List<PlayerState>.Enumerator enumerator = this.battleState.Players.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PlayerState playerState = enumerator.Current;
					playerState.OnUpdateEnergyClient += delegate(int oldValue, int newValue, PlayerState sender)
					{
						DelayRunner.RunNextFrame(delegate
						{
							this.PlayerState_OnUpdateEnergyClient(oldValue, newValue, sender);
						});
					};
					playerState.OnUpdateKeepableCardsClient += delegate(int oldValue, int newValue, PlayerState sender)
					{
						DelayRunner.RunNextFrame(delegate
						{
							this.PlayerState_OnUpdateKeepableCardsClient(oldValue, newValue, sender);
						});
					};
					System.Action <>9__19;
					playerState.NewDiscardPile.OnInsert += delegate(object _, MapInsertEventArgs<bool, StateMap<bool>> e)
					{
						System.Action action;
						if ((action = <>9__19) == null)
						{
							action = (<>9__19 = delegate()
							{
								this.PlayerState_DiscardPile_OnPop(playerState);
							});
						}
						DelayRunner.RunNextFrame(action);
					};
					System.Action <>9__20;
					playerState.NewDiscardPile.OnRemove += delegate(object _, MapRemoveEventArgs<bool, StateMap<bool>> e)
					{
						System.Action action;
						if ((action = <>9__20) == null)
						{
							action = (<>9__20 = delegate()
							{
								this.PlayerState_DiscardPile_OnPush(playerState);
							});
						}
						DelayRunner.RunNextFrame(action);
					};
					System.Action <>9__21;
					playerState.NewBanishPile.OnInsert += delegate(object _, MapInsertEventArgs<bool, StateMap<bool>> e)
					{
						System.Action action;
						if ((action = <>9__21) == null)
						{
							action = (<>9__21 = delegate()
							{
								this.PlayerState_BanishPile_OnPush(playerState);
							});
						}
						DelayRunner.RunNextFrame(action);
					};
					System.Action <>9__22;
					playerState.NewBanishPile.OnRemove += delegate(object _, MapRemoveEventArgs<bool, StateMap<bool>> e)
					{
						System.Action action;
						if ((action = <>9__22) == null)
						{
							action = (<>9__22 = delegate()
							{
								this.PlayerState_BanishPile_OnPop(playerState);
							});
						}
						DelayRunner.RunNextFrame(action);
					};
				}
			}
			foreach (PlayerSecretState playerSecretState in this.battleState.PlayerSecrets)
			{
				playerSecretState.Statuses.OnPush += delegate(object _, ListPushEventArgs<StatusState, StateList<StatusState>> e)
				{
					DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
				};
				playerSecretState.Statuses.OnPop += delegate(object _, ListPopEventArgs<StatusState, StateList<StatusState>> e)
				{
					DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
				};
				playerSecretState.Statuses.OnUpdate += delegate(object _, FieldUpdateEventArgs<StatusState, StateList<StatusState>> e)
				{
					DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
				};
			}
		}

		// Token: 0x0600551F RID: 21791 RVA: 0x0008E2B8 File Offset: 0x0008C4B8
		private void BattleState_Cards_OnPush()
		{
			this.battleState.SetPlayerNFighterToCards();
		}

		// Token: 0x06005520 RID: 21792 RVA: 0x0008E2C8 File Offset: 0x0008C4C8
		private void Fighters_OnPop(FighterState fighter)
		{
			FighterFigure fighterFigure = this.fighterViews.FirstOrDefault((FighterFigure x) => x.fighterId == fighter.FighterId);
			if (fighterFigure != null)
			{
				UnityEngine.Object.Destroy(fighterFigure.gameObject);
			}
		}

		// Token: 0x06005521 RID: 21793 RVA: 0x0008E310 File Offset: 0x0008C510
		private void BattleState_OnChimeraWaveNumberUpdate(uint currentWave, uint oldWave, BattleState container)
		{
			BattleController.<>c__DisplayClass54_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass54_0();
			CS$<>8__locals1.currentWave = currentWave;
			CS$<>8__locals1.<>4__this = this;
			this.tmpWaveNumber.SafeText(I2L.battle_wave.Replace("{current}", (container.ChimeraWaveNumber + 1U).ToString()).Replace("{total}", container.TotalChimeraWave.ToString()));
			this.tmpWaveNumber.SafeActive(container.PveNodeId.IsSome && container.TotalChimeraWave > 0U);
			List<FighterState> list = (from x in this.battleState.Fighters
			where x.ChimeraInfo.IsSome && x.ChimeraInfo.ValueOrDefault.Wave == CS$<>8__locals1.currentWave
			select x).ToList<FighterState>();
			if (list.Count == 0)
			{
				return;
			}
			CS$<>8__locals1.newFighterViews = new List<FighterFigure>();
			foreach (FighterState fighterState in list)
			{
				FighterState fighterState2 = fighterState;
				Action<FighterFigure> onComplete;
				if ((onComplete = CS$<>8__locals1.<>9__2) == null)
				{
					onComplete = (CS$<>8__locals1.<>9__2 = delegate(FighterFigure f)
					{
						f.SafeActive(false);
						CS$<>8__locals1.newFighterViews.Add(f);
					});
				}
				this.CreateFighterView(fighterState2, onComplete, false);
			}
			this.RunAfterSeconds(1.5f, delegate
			{
				BattleController.<>c__DisplayClass54_1 CS$<>8__locals2 = new BattleController.<>c__DisplayClass54_1();
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				BattleController.<>c__DisplayClass54_1 CS$<>8__locals3 = CS$<>8__locals2;
				IEnumerable<FighterFigure> source = CS$<>8__locals1.<>4__this.fighterViews;
				Func<FighterFigure, bool> predicate;
				if ((predicate = CS$<>8__locals1.<>9__3) == null)
				{
					predicate = (CS$<>8__locals1.<>9__3 = ((FighterFigure x) => x.fighterInfo.teamIndex == CS$<>8__locals1.<>4__this.mainViewTeam));
				}
				CS$<>8__locals3.myFighters = source.Where(predicate).ToList<FighterFigure>();
				CS$<>8__locals2.<BattleState_OnChimeraWaveNumberUpdate>g__SetAnimMyFighters|4("action/run");
				CS$<>8__locals1.newFighterViews.ForEach(delegate(FighterFigure x)
				{
					x.SafeActive(true);
				});
				CS$<>8__locals1.<>4__this.ApplyFighterIntents();
				CS$<>8__locals1.<>4__this.ApplyFighterStatuses();
				CS$<>8__locals1.<>4__this.parallaxV3.MoveToNextWave(8f, 3.1f, delegate
				{
					base.<BattleState_OnChimeraWaveNumberUpdate>g__SetAnimMyFighters|4("action/idle/normal");
					CS$<>8__locals2.CS$<>8__locals1.<>4__this.changingWave = false;
				});
			});
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x0008E44C File Offset: 0x0008C64C
		private void BattleState_OnTurnUpdate()
		{
			this.topTurnIndicator.SetTurnNumber(this.battleState.TurnNumber);
			this.centerTurnIndicator.SetTurnNumber(this.battleState.TurnNumber);
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x0008E47C File Offset: 0x0008C67C
		private void BattleState_OnTurnPlayerIndexUpdate(uint currentPlayerIndex, uint oldPlayerIndex, BattleState container)
		{
			bool flag = (ulong)currentPlayerIndex == (ulong)((long)this.mainViewTeam);
			if (!flag)
			{
				this.lunarTributing = false;
				this.selectFighters = new BattleController.SelectFightersInfo();
				this.selectCards = new BattleController.SelectCardsInfo();
				this.selectPosition = new BattleController.SelectPositionInfo();
				foreach (BaseUIView baseUIView in from view in this.confirmPopups
				where view.gameObject.activeSelf
				select view)
				{
					baseUIView.Hide();
				}
			}
			this.topTurnIndicator.SetCurrentTurn(currentPlayerIndex, flag, null);
			this.centerTurnIndicator.SetCurrentTurn(currentPlayerIndex, flag, new System.Action(this.MoveParallax));
			int num = 0;
			foreach (PlayerState playerState in this.battleState.Players)
			{
				if ((long)num != (long)((ulong)currentPlayerIndex))
				{
					PlayerInput playerInput = this.playerInfos[num].playerInput;
					if (playerInput != null)
					{
						playerInput.EndInputPhase();
					}
					HandController handController = this.playerInfos[num].handController;
					if (handController != null)
					{
						handController.MarkRelayout(0f);
					}
				}
				playerState.castedCards.Clear();
				bool flag2 = BattleData.instance.liveMode == LiveMode.Live;
				this.playerInfos[num].endturnButton.SafeActive(flag2 && (long)num == (long)((ulong)currentPlayerIndex));
				num++;
			}
			this.DropCastingCard(null, PileType.Discard, null);
			this.InitNewRound((int)currentPlayerIndex);
			if (flag)
			{
				this.battleState.Players[this.mainViewTeam].GetCardsInHand().ForEach(delegate(CardState x)
				{
					this.UpdateCardState(x.uniqueId);
				});
			}
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x0008E654 File Offset: 0x0008C854
		private void AddCardStateListeners()
		{
			CardState.OnEnergyCostUpdate += delegate(object _, FieldUpdateEventArgs<EnergyCost, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnEnergyCostUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnBanishUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnBanishUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnRetainUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnRetainUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnEtherealUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnEtherealUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnDisabledUpdate += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnDisabledUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnDamageUpdate += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnDamageUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnHitsUpdate += delegate(object _, FieldUpdateEventArgs<byte, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnHitsUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnShieldUpdate += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnShieldUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnHealingUpdate += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnHealingUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnCustom1Update += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnCustomUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnCustom2Update += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnCustomUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnCustom3Update += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnCustomUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnInnateUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnInnateUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnNoDiscardUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnNoDiscardUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnUnstableUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnUnstableUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnDegradeUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnDegradeUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnLimitUpdate += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnLimitUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnHaltUpdate += delegate(object _, FieldUpdateEventArgs<bool, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnHaltUpdate(e.Container.uniqueId);
				});
			};
			CardState.OnKeepInHandUpdate += delegate(object _, FieldUpdateEventArgs<uint, CardState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.CardState_OnKeepInHandUpdate(e.Container.uniqueId);
				});
			};
		}

		// Token: 0x06005525 RID: 21797 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnEnergyCostUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005526 RID: 21798 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnBanishUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005527 RID: 21799 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnRetainUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005528 RID: 21800 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnHaltUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005529 RID: 21801 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnLimitUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x0600552A RID: 21802 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnDegradeUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x0600552B RID: 21803 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnUnstableUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x0600552C RID: 21804 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnNoDiscardUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x0600552D RID: 21805 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnInnateUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x0600552E RID: 21806 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnHealingUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x0600552F RID: 21807 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnDamageUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005530 RID: 21808 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnHitsUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005531 RID: 21809 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnEtherealUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005532 RID: 21810 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnCustomUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005533 RID: 21811 RVA: 0x0008E7AD File Offset: 0x0008C9AD
		private void CardState_OnDisabledUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
			this.PostCardBattleEvent(CardBattleEventID.ChangeCardVisualState, cardState);
		}

		// Token: 0x06005534 RID: 21812 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnShieldUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005535 RID: 21813 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		private void CardState_OnKeepInHandUpdate(uint cardState)
		{
			this.UpdateCardState(cardState);
		}

		// Token: 0x06005536 RID: 21814 RVA: 0x0008E7C4 File Offset: 0x0008C9C4
		private void UpdateCardState(uint cardId)
		{
			CardState card = this.battleState.GetCard(cardId);
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(card.uniqueId.ToString());
			if (battleCardInfo != null)
			{
				battleCardInfo.SetCard(card);
			}
			foreach (CommonCard commonCard in CardFactory.FindCards(card.uniqueId.ToString()))
			{
				if (commonCard != null && commonCard.battleCardInfo != null)
				{
					BattleCardInfo battleCardInfo2 = commonCard.battleCardInfo;
					battleCardInfo2.SetCard(card);
					commonCard.SetBattleCardInfo(battleCardInfo2);
					if ((ulong)card.PlayerIndex < (ulong)((long)this.playerInfos.Count))
					{
						BattlePlayerInfo battlePlayerInfo = this.playerInfos[(int)card.PlayerIndex];
						if (battlePlayerInfo.handController != null && battlePlayerInfo.handController.HasCard(commonCard))
						{
							commonCard.SetVisualState(card.visualState(), card.vfxAttributes());
						}
					}
				}
			}
		}

		// Token: 0x06005537 RID: 21815 RVA: 0x0008E8D0 File Offset: 0x0008CAD0
		[ContextMenu("Log Battle")]
		[Button]
		public void LogBattleState()
		{
			string contents = JsonConvert.SerializeObject(this.battleState, Formatting.Indented, GameDefines.serializerSettings);
			string text = System.IO.Path.Combine(Application.persistentDataPath, "battle_state.json");
			File.WriteAllText(text, contents);
			Application.OpenURL("file://" + Uri.EscapeUriString(text));
		}

		// Token: 0x06005538 RID: 21816 RVA: 0x0008E91B File Offset: 0x0008CB1B
		private void ClearStateListeners()
		{
			BattleState.ClearUpdateHandlers();
			PlayerState.ClearUpdateHandlers();
			FighterState.ClearUpdateHandlers();
			FighterSecretState.ClearUpdateHandlers();
			CardState.ClearUpdateHandlers();
			StatusState.ClearUpdateHandlers();
		}

		// Token: 0x06005539 RID: 21817 RVA: 0x0008E93B File Offset: 0x0008CB3B
		private void InitStateListeners()
		{
			this.AddBattleStateListeners();
			this.AddStatusStateListeners();
			this.AddPlayerStateListeners();
			this.AddFighterStateListeners();
			this.AddCardStateListeners();
			this.AddEnergyBurstListeners();
		}

		// Token: 0x0600553A RID: 21818 RVA: 0x0008E964 File Offset: 0x0008CB64
		[Button]
		private void ApplyFighterIntents()
		{
			foreach (FighterState fighterState in this.battleState.Fighters)
			{
				CardBattleEventID eventID = CardBattleEventID.OnSetFighterIntents;
				SetAllIntentsParam setAllIntentsParam = new SetAllIntentsParam();
				setAllIntentsParam.fighterId = fighterState.FighterId;
				setAllIntentsParam.intents = (from x in fighterState.Intents
				select x.type).ToList<string>();
				this.PostCardBattleEvent(eventID, setAllIntentsParam);
			}
		}

		// Token: 0x0600553B RID: 21819 RVA: 0x0008EA04 File Offset: 0x0008CC04
		[Button]
		public void ApplyFighterStatuses()
		{
			Dictionary<uint, HashSet<StatusState>> dictionary = new Dictionary<uint, HashSet<StatusState>>();
			List<StatusState> list = new List<StatusState>();
			IEnumerable<StatusState> enumerable = from x in this.battleState.Statuses
			where x != null
			select x;
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.battleState.Fighters.Count))
			{
				dictionary.Add(num, new HashSet<StatusState>());
				num += 1U;
			}
			foreach (StatusState statusState in enumerable)
			{
				foreach (uint key in statusState.AffectedFighterIndices)
				{
					dictionary[key].Add(statusState);
				}
				if (statusState.AffectedFighterIndices.Count == 0)
				{
					list.Add(statusState);
				}
			}
			foreach (PlayerSecretState playerSecretState in this.battleState.PlayerSecrets)
			{
				if (BattleData.instance.liveMode != LiveMode.Live || playerSecretState.playerState.PlayerIndex == this.mainViewTeam)
				{
					foreach (StatusState statusState2 in playerSecretState.Statuses)
					{
						foreach (uint key2 in statusState2.AffectedFighterIndices)
						{
							dictionary[key2].Add(statusState2);
						}
					}
				}
			}
			foreach (KeyValuePair<uint, HashSet<StatusState>> keyValuePair in dictionary)
			{
				FighterState fighterState = this.battleState.Fighters[(int)keyValuePair.Key];
				List<StatusState> list2 = new List<StatusState>();
				if (HttpConstants.Current.battle.showRuneAsStatus)
				{
					list2.AddRange(fighterState.GetRuneStatuses());
				}
				foreach (StatusState statusState3 in keyValuePair.Value)
				{
					if (statusState3.ShouldShowStacks || statusState3.ShouldShowTurns)
					{
						list2.Add(statusState3);
					}
				}
				this.PostCardBattleEvent(CardBattleEventID.OnSetFighterStatuses, new SetAllBuffsParam
				{
					fighterId = fighterState.FighterId,
					statuses = list2
				});
			}
			if (list.Count > 0)
			{
				this.PostCardBattleEvent(CardBattleEventID.OnNonFighterStatuses, list);
			}
		}

		// Token: 0x0600553C RID: 21820 RVA: 0x0008ED14 File Offset: 0x0008CF14
		private void OnEnergyUpdate(int newValue, PlayerState playerState)
		{
			CenterTurnIndicator centerTurnIndicator = this.centerTurnIndicator as CenterTurnIndicator;
			if (centerTurnIndicator != null)
			{
				centerTurnIndicator.CheckEnergyBonus((uint)playerState.PlayerIndex, (int)playerState.EnergyPerTurn);
			}
			this.playerInfos[playerState.PlayerIndex].SetEnergy(newValue, (int)playerState.EnergyPerTurn);
			PlayerInput playerInput = this.playerInfos[playerState.PlayerIndex].playerInput;
			if (playerInput != null)
			{
				playerInput.SetEnergy(newValue);
			}
			HandController handController = this.playerInfos[playerState.PlayerIndex].handController;
			if (handController != null)
			{
				handController.SetEnergy(newValue);
			}
			this.PostCardBattleEvent(CardBattleEventID.OnUpdateEnergy, new UpdateEnergyParam(playerState.PlayerIndex, newValue));
			foreach (CardState param in playerState.GetAllCards())
			{
				this.PostCardBattleEvent(CardBattleEventID.ChangeCardVisualState, param);
			}
		}

		// Token: 0x0600553D RID: 21821 RVA: 0x0008EE00 File Offset: 0x0008D000
		private void AddEnergyBurstListeners()
		{
			PlayerState.OnRemnantsUpdate += delegate(object _, FieldUpdateEventArgs<byte, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnRemnantsUpdate((int)e.NewValue, (int)e.OldValue, e.Container);
				});
			};
			PlayerState.OnMaxRemnantsUpdate += delegate(object _, FieldUpdateEventArgs<byte, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnMaxRemnantsUpdate((int)e.NewValue, (int)e.OldValue, e.Container);
				});
			};
			PlayerState.OnEnergyBurstNumberUpdate += delegate(object _, FieldUpdateEventArgs<byte, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnEnergyBurstNumberUpdate((int)e.NewValue, (int)e.OldValue, e.Container);
				});
			};
			PlayerState.OnEnergyPerTurnUpdate += delegate(object _, FieldUpdateEventArgs<byte, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnEnergyPerTurnUpdate((int)e.NewValue, (int)e.OldValue, e.Container);
				});
			};
			PlayerState.OnCardDrawPerTurnUpdate += delegate(object _, FieldUpdateEventArgs<byte, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_CardDrawPerTurn((int)e.NewValue, (int)e.OldValue, e.Container);
				});
			};
		}

		// Token: 0x0600553E RID: 21822 RVA: 0x0008EE64 File Offset: 0x0008D064
		private void ApplyFighterEnergyBursts()
		{
			foreach (FighterState fighterState in this.battleState.Fighters)
			{
				this.UpdateEnergyBurstView(0, 0, fighterState.playerState);
			}
		}

		// Token: 0x0600553F RID: 21823 RVA: 0x0008EEC4 File Offset: 0x0008D0C4
		private void PlayerState_CardDrawPerTurn(int newValue, int oldValue, PlayerState playerState)
		{
			CenterTurnIndicator centerTurnIndicator = this.centerTurnIndicator as CenterTurnIndicator;
			if (centerTurnIndicator == null)
			{
				return;
			}
			centerTurnIndicator.CheckCardBonus((uint)playerState.PlayerIndex, (int)playerState.CardDrawPerTurn);
		}

		// Token: 0x06005540 RID: 21824 RVA: 0x0008EEE7 File Offset: 0x0008D0E7
		private void PlayerState_OnRemnantsUpdate(int newValue, int oldValue, PlayerState playerState)
		{
			this.UpdateEnergyBurstView(newValue, oldValue, playerState);
		}

		// Token: 0x06005541 RID: 21825 RVA: 0x0008EEE7 File Offset: 0x0008D0E7
		private void PlayerState_OnMaxRemnantsUpdate(int newValue, int oldValue, PlayerState playerState)
		{
			this.UpdateEnergyBurstView(newValue, oldValue, playerState);
		}

		// Token: 0x06005542 RID: 21826 RVA: 0x0008EEE7 File Offset: 0x0008D0E7
		private void PlayerState_OnEnergyBurstNumberUpdate(int newValue, int oldValue, PlayerState playerState)
		{
			this.UpdateEnergyBurstView(newValue, oldValue, playerState);
		}

		// Token: 0x06005543 RID: 21827 RVA: 0x0008EEE7 File Offset: 0x0008D0E7
		private void PlayerState_OnEnergyPerTurnUpdate(int newValue, int oldValue, PlayerState playerState)
		{
			this.UpdateEnergyBurstView(newValue, oldValue, playerState);
		}

		// Token: 0x06005544 RID: 21828 RVA: 0x0008EEF2 File Offset: 0x0008D0F2
		private void UpdateEnergyBurstView(int _, int __, PlayerState playerState)
		{
			EnergyBurstView energyBurstView = this.playerInfos[playerState.PlayerIndex].energyBurstView;
			if (energyBurstView == null)
			{
				return;
			}
			energyBurstView.UpdateBurst((int)playerState.Remnants, (int)playerState.MaxRemnants, (int)playerState.EnergyBurstNumber);
		}

		// Token: 0x06005545 RID: 21829 RVA: 0x0008EF28 File Offset: 0x0008D128
		private void AddFighterStateListeners()
		{
			FighterState.OnHpUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnHpUpdate(e.Container);
				});
			};
			FighterState.OnMaxHpUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnMaxHpUpdate(e.NewValue, e.OldValue, e.Container);
				});
			};
			FighterState.OnDisabledUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnDisabledUpdate(e.Container);
				});
			};
			FighterState.OnAttackDisabledUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnAttackDisabledUpdate(e.Container);
				});
			};
			FighterState.OnSkillDisabledUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnSkillDisabledUpdate(e.Container);
				});
			};
			FighterState.OnPowerDisabledUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnPowerDisabledUpdate(e.Container);
				});
			};
			FighterState.OnStunUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnDisabledUpdate(e.Container);
				});
			};
			FighterState.OnSleepUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnDisabledUpdate(e.Container);
				});
			};
			FighterState.OnMeditateUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnDisabledUpdate(e.Container);
				});
			};
			FighterState.OnIntentsUpdate += delegate(object _, FieldUpdateEventArgs<StateList<Intent>, FighterState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterIntents));
			};
			FighterSecretState.OnShieldUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterSecretState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnShieldUpdate(e.Container.fighterState);
				});
			};
			FighterState.OnShieldUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnShieldUpdate(e.Container);
				});
			};
		}

		// Token: 0x06005546 RID: 21830 RVA: 0x0008F004 File Offset: 0x0008D204
		private void FighterState_OnDisabledUpdate(FighterState fighter)
		{
			foreach (CardState cardState in this.battleState.AllCards())
			{
				if (cardState.FighterIndex.IsSome && (ulong)cardState.FighterIndex.ValueOrDefault == (ulong)((long)fighter.FighterIndex))
				{
					this.PostCardBattleEvent(CardBattleEventID.ChangeCardVisualState, cardState);
				}
			}
		}

		// Token: 0x06005547 RID: 21831 RVA: 0x0008F080 File Offset: 0x0008D280
		private void FighterState_OnAttackDisabledUpdate(FighterState fighter)
		{
			this.FighterState_OnDisabledUpdate(fighter);
		}

		// Token: 0x06005548 RID: 21832 RVA: 0x0008F080 File Offset: 0x0008D280
		private void FighterState_OnSkillDisabledUpdate(FighterState fighter)
		{
			this.FighterState_OnDisabledUpdate(fighter);
		}

		// Token: 0x06005549 RID: 21833 RVA: 0x0008F080 File Offset: 0x0008D280
		private void FighterState_OnPowerDisabledUpdate(FighterState fighter)
		{
			this.FighterState_OnDisabledUpdate(fighter);
		}

		// Token: 0x0600554A RID: 21834 RVA: 0x0008F08C File Offset: 0x0008D28C
		private void FighterState_OnMaxHpUpdate(uint newValue, uint oldValue, FighterState fighterState)
		{
			FighterFigure fighterView = this.GetFighterView(fighterState.FighterId);
			if (fighterView != null && newValue < oldValue)
			{
				Vector3 v = fighterView.transform.position + new Vector3(0f, 0.5f, 0f);
				UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/LightningStrikeSharpRed", v, 0, 1f, 1f, 0f);
			}
			this.PostCardBattleEvent(CardBattleEventID.OnSetFighterHP, new SetAxieHPParam(fighterState.FighterId, (int)fighterState.Hp, (int)fighterState.MaxHp));
			this.UpdateTeamHpBar(fighterState);
		}

		// Token: 0x0600554B RID: 21835 RVA: 0x0008F122 File Offset: 0x0008D322
		private void FighterState_OnHpUpdate(FighterState fighterState)
		{
			this.PostCardBattleEvent(CardBattleEventID.OnSetFighterHP, new SetAxieHPParam(fighterState.FighterId, (int)fighterState.Hp, (int)fighterState.MaxHp));
			this.UpdateTeamHpBar(fighterState);
		}

		// Token: 0x0600554C RID: 21836 RVA: 0x0008F149 File Offset: 0x0008D349
		private void FighterState_OnShieldUpdate(FighterState fighterState)
		{
			this.PostCardBattleEvent(CardBattleEventID.OnSetFighterShield, new SetCharacterShieldParam(fighterState.FighterId, (int)fighterState.ShieldPublic));
		}

		// Token: 0x0600554D RID: 21837 RVA: 0x0008F164 File Offset: 0x0008D364
		private void UpdateTeamHpBar(FighterState fighterState)
		{
			int playerIndex = (int)fighterState.PlayerIndex;
			FighterHpBar hpBar = this.playerInfos[playerIndex].hpBar;
			if (hpBar != null)
			{
				long num = (from x in this.battleState.Fighters
				where (ulong)x.PlayerIndex == (ulong)((long)playerIndex) && !x.IsSummon()
				select x).Sum((FighterState x) => (long)((ulong)x.MaxHp));
				long num2 = (from x in this.battleState.Fighters
				where (ulong)x.PlayerIndex == (ulong)((long)playerIndex) && !x.IsSummon()
				select x).Sum((FighterState x) => (long)((ulong)x.Hp));
				hpBar.UpdateHP((int)num2, (int)num);
			}
		}

		// Token: 0x0600554E RID: 21838 RVA: 0x0008F234 File Offset: 0x0008D434
		private void AddPlayerStateListeners()
		{
			PlayerState.OnFreeLunarTributeUpdate += delegate(object _, FieldUpdateEventArgs<uint, PlayerState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.RefreshLunartributeButton));
			};
			PlayerState.OnLunarTributeDisabledUpdate += delegate(object _, FieldUpdateEventArgs<uint, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnUpdateLunarTributeDisabled(e.Container);
				});
			};
			PlayerState.OnSurrenderedUpdate += delegate(object _, FieldUpdateEventArgs<bool, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnUpdateSurrendered(e.Container);
				});
			};
			PlayerState.OnCardsInHandSizeUpdate += delegate(object _, FieldUpdateEventArgs<uint, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnCardsInHandSizeUpdate(e.NewValue, e.Container);
				});
			};
			PlayerState.OnDrawPileSizeUpdate += delegate(object _, FieldUpdateEventArgs<uint, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnDrawPileSizeUpdate(e.NewValue, e.Container);
				});
			};
			PlayerState.OnSecretDiscardPileSizeUpdate += delegate(object _, FieldUpdateEventArgs<uint, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnSecretDiscardPileSizeUpdate(e.Container);
				});
			};
			PlayerState.OnSecretBanishPileSizeUpdate += delegate(object _, FieldUpdateEventArgs<uint, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnSecretDiscardPileSizeUpdate(e.Container);
				});
			};
			PlayerState.OnEnergyUpdate += delegate(object _, FieldUpdateEventArgs<byte, PlayerState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnEnergyUpdate(e.NewValue, e.OldValue, e.Container);
				});
			};
			BattleState.OnTurnPlayerIndexUpdate += delegate(object _, FieldUpdateEventArgs<uint, BattleState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.PlayerState_OnTurnPlayerIndexUpdate(e.NewValue, e.OldValue, e.Container);
				});
			};
		}

		// Token: 0x0600554F RID: 21839 RVA: 0x0008F2DC File Offset: 0x0008D4DC
		private void PlayerState_OnCardsInHandSizeUpdate(uint newValue, PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			TextMeshProUGUI handText = this.playerInfos[index].handText;
			if (handText == null)
			{
				return;
			}
			handText.SetPunchableText((int)newValue);
		}

		// Token: 0x06005550 RID: 21840 RVA: 0x0008F318 File Offset: 0x0008D518
		private void PlayerState_OnDrawPileSizeUpdate(uint newValue, PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			if (this.playerInfos[index].drawPileView == null)
			{
				TextMeshProUGUI drawText = this.playerInfos[index].drawText;
				if (drawText != null)
				{
					drawText.SetPunchableText((int)newValue);
				}
			}
			DrawPileView drawPileView = this.playerInfos[index].drawPileView;
			if (drawPileView == null)
			{
				return;
			}
			drawPileView.SetTotalCard((int)newValue);
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x0008F38C File Offset: 0x0008D58C
		private void PlayerState_OnSecretDiscardPileSizeUpdate(PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			DelayCounterText banishText = this.playerInfos[index].banishText;
			if (banishText != null)
			{
				banishText.SetText(playerState.BanishPileSize, this.isInCardPlayAction());
			}
			if (this.playerInfos[index].discardPileView != null)
			{
				DiscardPileView discardPileView = this.playerInfos[index].discardPileView;
				if (discardPileView == null)
				{
					return;
				}
				discardPileView.SetTotalCard(playerState.DiscardPileSize, this.isInCardPlayAction());
				return;
			}
			else
			{
				TextMeshProUGUI discardText = this.playerInfos[index].discardText;
				if (discardText == null)
				{
					return;
				}
				discardText.SetPunchableText(playerState.DiscardPileSize);
				return;
			}
		}

		// Token: 0x06005552 RID: 21842 RVA: 0x0008F438 File Offset: 0x0008D638
		private void PlayerState_DiscardPile_OnPop(PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			if (this.playerInfos[index].discardPileView != null)
			{
				DiscardPileView discardPileView = this.playerInfos[index].discardPileView;
				if (discardPileView == null)
				{
					return;
				}
				discardPileView.SetTotalCard(playerState.DiscardPileSize, this.isInCardPlayAction());
				return;
			}
			else
			{
				TextMeshProUGUI discardText = this.playerInfos[index].discardText;
				if (discardText == null)
				{
					return;
				}
				discardText.SetPunchableText(playerState.DiscardPileSize);
				return;
			}
		}

		// Token: 0x06005553 RID: 21843 RVA: 0x0008F4BC File Offset: 0x0008D6BC
		private void PlayerState_DiscardPile_OnPush(PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			if (this.playerInfos[index].discardPileView != null)
			{
				DiscardPileView discardPileView = this.playerInfos[index].discardPileView;
				if (discardPileView == null)
				{
					return;
				}
				discardPileView.SetTotalCard(playerState.DiscardPileSize, this.isInCardPlayAction());
				return;
			}
			else
			{
				TextMeshProUGUI discardText = this.playerInfos[index].discardText;
				if (discardText == null)
				{
					return;
				}
				discardText.SetPunchableText(playerState.DiscardPileSize);
				return;
			}
		}

		// Token: 0x06005554 RID: 21844 RVA: 0x0008F540 File Offset: 0x0008D740
		private void PlayerState_BanishPile_OnPop(PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			DelayCounterText banishText = this.playerInfos[index].banishText;
			if (banishText == null)
			{
				return;
			}
			banishText.SetText(playerState.BanishPileSize, this.isInCardPlayAction());
		}

		// Token: 0x06005555 RID: 21845 RVA: 0x0008F588 File Offset: 0x0008D788
		private void PlayerState_BanishPile_OnPush(PlayerState playerState)
		{
			int index = this.battleState.Players.IndexOf(playerState);
			DelayCounterText banishText = this.playerInfos[index].banishText;
			if (banishText == null)
			{
				return;
			}
			banishText.SetText(playerState.BanishPileSize, this.isInCardPlayAction());
		}

		// Token: 0x06005556 RID: 21846 RVA: 0x0008F5CE File Offset: 0x0008D7CE
		private void PlayerState_OnEnergyUpdate(byte newValue, byte oldValue, PlayerState playerState)
		{
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				this.OnEnergyUpdate((int)newValue, playerState);
			}
		}

		// Token: 0x06005557 RID: 21847 RVA: 0x0008F5E4 File Offset: 0x0008D7E4
		private void PlayerState_OnUpdateEnergyClient(int newValue, int oldValue, PlayerState playerState)
		{
			if (BattleData.instance.liveMode == LiveMode.Live)
			{
				this.OnEnergyUpdate(newValue, playerState);
			}
			if (playerState.PlayerIndex == this.mainViewTeam)
			{
				this.lunarTributeButton.SafeInteractable(playerState.LunarTributable);
			}
		}

		// Token: 0x06005558 RID: 21848 RVA: 0x0008F619 File Offset: 0x0008D819
		private void PlayerState_OnUpdateKeepableCardsClient(int newValue, int oldValue, PlayerState playerState)
		{
			if (playerState.PlayerIndex == this.mainViewTeam)
			{
				this.lunarTributeButton.SafeInteractable(playerState.LunarTributable);
			}
		}

		// Token: 0x06005559 RID: 21849 RVA: 0x0008F63A File Offset: 0x0008D83A
		private void PlayerState_OnUpdateLunarTributeDisabled(PlayerState player)
		{
			if (player.PlayerIndex == this.mainViewTeam)
			{
				this.lunarTributeButton.SafeInteractable(player.LunarTributable);
			}
		}

		// Token: 0x0600555A RID: 21850 RVA: 0x0008F65B File Offset: 0x0008D85B
		private void PlayerState_OnUpdateSurrendered(PlayerState eContainer)
		{
			if (eContainer.PlayerIndex != this.mainViewTeam)
			{
				this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.opponent_surrendered);
				return;
			}
			this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.you_surrendered);
		}

		// Token: 0x0600555B RID: 21851 RVA: 0x0008F688 File Offset: 0x0008D888
		private void PlayerState_OnTurnPlayerIndexUpdate(uint eNewValue, uint eOldValue, BattleState eContainer)
		{
			foreach (PlayerState playerState in this.battleState.Players)
			{
				if (playerState.PlayerIndex == this.mainViewTeam)
				{
					this.lunarTributeButton.SafeInteractable(playerState.LunarTributable);
				}
			}
		}

		// Token: 0x0600555C RID: 21852 RVA: 0x0008F6F8 File Offset: 0x0008D8F8
		private bool isInCardPlayAction()
		{
			return ActionProcessor.stackBottom != null && ActionProcessor.stackBottom.state.CardPlayVariant != null;
		}

		// Token: 0x0600555D RID: 21853 RVA: 0x0008F71C File Offset: 0x0008D91C
		private void AddStatusStateListeners()
		{
			StatusState.OnAffectedFighterIndicesUpdate += delegate(object _, FieldUpdateEventArgs<StateList<uint>, StatusState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			StatusState.OnStacksUpdate += delegate(object _, FieldUpdateEventArgs<uint, StatusState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			StatusState.OnInfoUpdate += delegate(object _, FieldUpdateEventArgs<Origin.State.StatusInfo, StatusState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			StatusState.OnDurationUpdate += delegate(object _, FieldUpdateEventArgs<Origin.State.Duration, StatusState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			StatusState.OnCountdownUpdate += delegate(object _, FieldUpdateEventArgs<Maybe<Origin.State.Duration>, StatusState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			StatusState.OnDeactivatedUpdate += delegate(object _, FieldUpdateEventArgs<uint, StatusState> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
			Origin.State.Duration.Turns.OnNumTurnUpdate += delegate(object _, FieldUpdateEventArgs<ushort, Origin.State.Duration.Turns> e)
			{
				DelayRunner.RunNextFrame(new System.Action(this.ApplyFighterStatuses));
			};
		}

		// Token: 0x0600555E RID: 21854 RVA: 0x0008F7A0 File Offset: 0x0008D9A0
		public void SaveKeptCards(IEnumerable<uint> cardIds)
		{
			if (cardIds == null)
			{
				return;
			}
			if (!this.battleState.keptCardsInTurns.ContainsKey(this.battleState.TurnNumber))
			{
				this.battleState.keptCardsInTurns.Add(this.battleState.TurnNumber, new List<uint>());
			}
			this.battleState.keptCardsInTurns[this.battleState.TurnNumber].AddRange(cardIds);
		}

		// Token: 0x0600555F RID: 21855 RVA: 0x0008F80F File Offset: 0x0008DA0F
		private void RefreshLunartributeButton()
		{
			this.freeLunartribute.SafeActive(this.battleState.Players[this.mainViewTeam].FreeLunarTribute > 0U);
		}

		// Token: 0x06005560 RID: 21856 RVA: 0x0008F83C File Offset: 0x0008DA3C
		public void LunarTributeClick()
		{
			BattleController.<>c__DisplayClass119_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass119_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.playerState = this.battleState.Players[this.mainViewTeam];
			if (!CS$<>8__locals1.playerState.LunarTributable)
			{
				return;
			}
			List<CardState> cardsInHand = this.battleState.PlayerSecrets[this.mainViewTeam].GetCardsInHand();
			cardsInHand.RemoveAll((CardState x) => x.Retain);
			cardsInHand.RemoveAll((CardState x) => CS$<>8__locals1.playerState.castedCards.Any((uint y) => y == x.uniqueId) || (CS$<>8__locals1.<>4__this.battleState.keptCardsInTurns.ContainsKey(CS$<>8__locals1.<>4__this.battleState.TurnNumber) && CS$<>8__locals1.<>4__this.battleState.keptCardsInTurns[CS$<>8__locals1.<>4__this.battleState.TurnNumber].Contains(x.Info.Id)));
			cardsInHand.RemoveAll((CardState x) => x == null);
			HandController item = this.playerInfos[this.mainViewTeam].handAndInput().Item1;
			if (item != null && HttpConstants.Current.battle.enableSortKeepCardsFollowHand)
			{
				List<CommonCard> cards = item.cards;
				cardsInHand.Sort(delegate(CardState x, CardState y)
				{
					int num = cards.FindIndex((CommonCard card) => card.cardInfo.abilityId == x.abilityId);
					int value = cards.FindIndex((CommonCard card) => card.cardInfo.abilityId == y.abilityId);
					return num.CompareTo(value);
				});
			}
			List<BattleCardInfo> list = (from x in cardsInHand.Select(new Func<CardState, BattleCardInfo>(this.GetOrCreateCardInfo))
			where x != null
			select x).ToList<BattleCardInfo>();
			if (list.Count == 0)
			{
				this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.no_card_to_keep);
				return;
			}
			this.lunarTributing = true;
			string text = I2L.lunar_tribute_desc;
			if (CS$<>8__locals1.playerState.FreeLunarTribute > 0U)
			{
				text += I2L.lunar_tribute_free_desc;
			}
			UnitySingleton<UIManager>.instance.Show("Battle/InGameSelectCards", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView v)
			{
				CS$<>8__locals1.<>4__this.confirmPopups.Add(v);
			}, new InGameSelectCardsPopup.ViewData
			{
				title = I2L.lunar_tribute_title,
				description = text,
				needSubmit = true,
				cancelable = true,
				cardInfos = list,
				minNumber = 1,
				type = InGameSelectCardsPopup.PopupType.Keep,
				maxNumber = CS$<>8__locals1.playerState.KeepableCardsClient,
				checker = new Func<List<BattleCardInfo>, bool>(CS$<>8__locals1.<LunarTributeClick>g__CardsChecker|5),
				onSubmit = new Action<List<uint>>(CS$<>8__locals1.<LunarTributeClick>g__OnSubmit|6),
				onCancel = new System.Action(CS$<>8__locals1.<LunarTributeClick>g__OnCancel|7)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06005561 RID: 21857 RVA: 0x0008FA80 File Offset: 0x0008DC80
		private void OnPickCardEvent(PickCardParam pickCardParam)
		{
			this.targetingFighter = (this.targetPointer.focusedObject as FighterFigure);
			BattleCardInfo cardInfo = pickCardParam.cardInfo;
			CardState card = this.battleState.GetCard(uint.Parse(cardInfo.uniqueId));
			this.Step1_SelectCards(card, cardInfo);
			this.CastCard(pickCardParam.cardInfo.uniqueId, this.mainViewTeam);
		}

		// Token: 0x06005562 RID: 21858 RVA: 0x0008FAE4 File Offset: 0x0008DCE4
		private void Step1_SelectCards(CardState cardState, BattleCardInfo cardInfo)
		{
			this.selectFighters = new BattleController.SelectFightersInfo
			{
				selecting = false,
				cardInfo = cardInfo,
				card = cardState
			};
			this.selectPosition = new BattleController.SelectPositionInfo
			{
				selecting = false,
				cardInfo = cardInfo,
				card = cardState
			};
			this.Step2_SelectFighters(this.selectFighters.card, this.selectFighters.cardInfo);
		}

		// Token: 0x06005563 RID: 21859 RVA: 0x0008FB50 File Offset: 0x0008DD50
		private void Step2_SelectFighters(CardState cardState, BattleCardInfo cardInfo)
		{
			this.selectFighters = new BattleController.SelectFightersInfo();
			this.selectFighters.cardInfo = cardInfo;
			this.selectFighters.card = cardState;
			if (cardState != null && cardState.hint != null && cardState.hint.NumOptions.IsSome)
			{
				this.selectFighters.number = cardState.hint.NumOptions.ValueOrDefault;
				if (this.selectFighters.card.hint.TargetCandidates.Count != 1 && this.selectFighters.card.hint.NumOptions.ValueOrDefault > 1U)
				{
					this.selectFighters.selecting = true;
				}
			}
			if (this.selectFighters.selecting)
			{
				UnitySingleton<UIManager>.instance.Show("Battle/InGameSelectFighters", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView view)
				{
					this.selectFightersPopup = (view as InGameSelectFightersPopup);
					this.confirmPopups.Add(view);
				}, new InGameSelectFightersPopup.ViewData
				{
					message = I2L.select_fighters_to_target.Replace("{number}", this.selectFighters.number.ToString()),
					onSelectFighter = new Action<FighterFigure>(this.Step2_SelectFighters_Submit)
				}, LayerQueueType.Normal, "", 0.8f, false, null);
				uint num = 0U;
				while ((ulong)num < (ulong)((long)this.battleState.Fighters.Count))
				{
					FighterState fighter = this.battleState.Fighters[(int)num];
					FighterFigure fighterFigure = this.fighterViews.FirstOrDefault((FighterFigure x) => x.fighterId == fighter.FighterId);
					if (fighterFigure != null)
					{
						if (this.selectFighters.card.CanTarget(num))
						{
							fighterFigure.SetFocusMode(FocusMode.Highlighting);
						}
						else
						{
							fighterFigure.SetFocusMode(FocusMode.None);
						}
					}
					num += 1U;
				}
				return;
			}
			if (this.targetingFighter != null)
			{
				FighterState item = this.battleState.Fighters.FirstOrDefault((FighterState x) => x.FighterId == this.targetingFighter.fighterId);
				this.selectFighters.fighters = new List<FighterState>
				{
					item
				};
				this.targetPointer.ClearFocus();
			}
			this.Step3_SelectPosition(cardState, cardInfo);
		}

		// Token: 0x06005564 RID: 21860 RVA: 0x0008FD48 File Offset: 0x0008DF48
		private void Step2_SelectFighters_Submit(FighterFigure figure)
		{
			FighterState fighterState = this.battleState.Fighters.FirstOrDefault((FighterState x) => x.FighterId == figure.fighterId);
			if (fighterState != null && this.selectFighters.card.CanTarget((uint)fighterState.FighterIndex))
			{
				if (this.selectFighters.fighters.Contains(fighterState))
				{
					figure.SetFocusMode(FocusMode.Highlighting);
					this.selectFighters.fighters.Remove(fighterState);
					return;
				}
				figure.SetFocusMode(FocusMode.Targeting);
				this.selectFighters.fighters.Add(fighterState);
				if ((long)this.selectFighters.fighters.Count >= (long)((ulong)this.selectFighters.number))
				{
					this.selectFighters.selecting = false;
					InGameSelectFightersPopup inGameSelectFightersPopup = this.selectFightersPopup;
					if (inGameSelectFightersPopup != null)
					{
						inGameSelectFightersPopup.Hide();
					}
					this.fighterViews.ForEach(delegate(FighterFigure x)
					{
						x.SetFocusMode(FocusMode.None);
					});
					this.Step3_SelectPosition(this.selectFighters.card, this.selectFighters.cardInfo);
				}
			}
		}

		// Token: 0x06005565 RID: 21861 RVA: 0x0008FE74 File Offset: 0x0008E074
		private void StepFinal_SubmitCard()
		{
			int[] fighters = (from x in this.selectFighters.fighters
			select x.FighterIndex).ToArray<int>();
			int[] positions = this.selectPosition.positions.ToArray();
			this.connection.RequestCastCard(int.Parse(this.selectFighters.cardInfo.uniqueId), fighters, positions);
			System.Action action = this.onRequestCastCard;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005566 RID: 21862 RVA: 0x0008FEF9 File Offset: 0x0008E0F9
		[UsedImplicitly]
		public void RegisterHidePointerOnCastCard()
		{
			this.onRequestCastCard = (System.Action)Delegate.Combine(this.onRequestCastCard, new System.Action(this.HideTutorialPointer));
		}

		// Token: 0x06005567 RID: 21863 RVA: 0x0008FF1D File Offset: 0x0008E11D
		[UsedImplicitly]
		public void UnregisterHidePointerOnCastCard()
		{
			this.onRequestCastCard = (System.Action)Delegate.Remove(this.onRequestCastCard, new System.Action(this.HideTutorialPointer));
		}

		// Token: 0x06005568 RID: 21864 RVA: 0x0008FF41 File Offset: 0x0008E141
		[UsedImplicitly]
		private void HideTutorialPointer()
		{
			base.StartCoroutine(this.WaitEndOfFrame(delegate
			{
				SignalHub.Emit<ToggleTutorialPointerSignal>(new ToggleTutorialPointerSignal
				{
					isOn = false
				});
			}));
		}

		// Token: 0x06005569 RID: 21865 RVA: 0x0008FF6F File Offset: 0x0008E16F
		[UsedImplicitly]
		private IEnumerator WaitEndOfFrame(System.Action action)
		{
			yield return new WaitForEndOfFrame();
			if (action != null)
			{
				action();
			}
			yield break;
		}

		// Token: 0x0600556A RID: 21866 RVA: 0x0008FF7E File Offset: 0x0008E17E
		[UsedImplicitly]
		public void RegisterTogglePointerOnSelectFighter()
		{
			this.RegisterCardBattleListener(CardBattleEventID.ActiveSelectFighter, new Action<object>(this.OnActiveSelectFighter));
		}

		// Token: 0x0600556B RID: 21867 RVA: 0x0008FF94 File Offset: 0x0008E194
		[UsedImplicitly]
		public void UnregisterTogglePointerOnSelectFighter()
		{
			this.RemoveCardBattleListener(CardBattleEventID.ActiveSelectFighter, new Action<object>(this.OnActiveSelectFighter));
		}

		// Token: 0x0600556C RID: 21868 RVA: 0x0008FFAA File Offset: 0x0008E1AA
		[UsedImplicitly]
		private void OnActiveSelectFighter(object isActive)
		{
			SignalHub.Emit<ToggleTutorialPointerSignal>(new ToggleTutorialPointerSignal
			{
				isOn = (bool)isActive
			});
		}

		// Token: 0x0600556D RID: 21869 RVA: 0x0008FFC4 File Offset: 0x0008E1C4
		private void OnDestroy()
		{
			Time.timeScale = 1f;
			MorphVfxRenderHandler handler = Locator<SpineRenderSystem>.Instance.GetHandler<MorphVfxRenderHandler>();
			if (handler != null)
			{
				handler.Enable = true;
			}
			if (Main.quitting)
			{
				return;
			}
			this.onRequestCastCard = null;
		}

		// Token: 0x0600556E RID: 21870 RVA: 0x00090000 File Offset: 0x0008E200
		private void PrepareNextAction(Origin.State.Action action)
		{
			if (this.preparedActions.Contains(action))
			{
				return;
			}
			if (action.CardPlayVariant != null)
			{
				List<Origin.State.Action.Attack> list = (from x in action.CardPlayVariant.AbilityUse
				where x.AttackVariant != null
				select x.AttackVariant).ToList<Origin.State.Action.Attack>();
				if (list.Count <= 0)
				{
					goto IL_1B0;
				}
				using (List<Origin.State.Action.Attack>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Origin.State.Action.Attack attack = enumerator.Current;
						if (BattleController.<PrepareNextAction>g__PreprocessAndCheck|142_0(attack, action))
						{
							for (int i = 0; i < attack.Attacks.Count; i++)
							{
								SingleAttackProcessor.queueOfAttackers.Add(attack);
								SingleAttackProcessor.queueOfAttackers.Sort((Origin.State.Action.Attack x, Origin.State.Action.Attack y) => x.ActionIndex.CompareTo(y.ActionIndex));
							}
						}
					}
					goto IL_1B0;
				}
			}
			if (action.ChimeraActionVariant != null)
			{
				List<Origin.State.Action.Attack> list2 = (from x in action.ChimeraActionVariant.TheChimeraAction
				where x.AttackVariant != null
				select x.AttackVariant).ToList<Origin.State.Action.Attack>();
				if (list2.Count > 0)
				{
					foreach (Origin.State.Action.Attack attack2 in list2)
					{
						if (BattleController.<PrepareNextAction>g__PreprocessAndCheck|142_0(attack2, action))
						{
							SingleAttackProcessor.queueOfAttackers.Add(attack2);
						}
					}
				}
			}
			IL_1B0:
			this.preparedActions.Add(action);
		}

		// Token: 0x0600556F RID: 21871 RVA: 0x000901E8 File Offset: 0x0008E3E8
		private void OnSetFighterStatuses(object obj)
		{
			foreach (StatusState statusState in ((List<StatusState>)obj))
			{
				if (statusState.Info.CodeString.StartsWith(RoguelikeConfig.RiddleStatusCode_Prefix))
				{
					if (this._riddler == null)
					{
						this._riddler = Riddler.CreateInstnace(base.transform);
						this._riddler.BattleState = this.battleState;
						RiddlerFighter riddlerFighter = this.CreateRiddlerFighter();
						this._riddler.SetRiddlerFighter(riddlerFighter);
					}
					this._riddler.AddStatus(statusState);
				}
			}
		}

		// Token: 0x06005570 RID: 21872 RVA: 0x0009029C File Offset: 0x0008E49C
		private RiddlerFighter CreateRiddlerFighter()
		{
			foreach (FighterFigure fighterFigure in this.fighterViews)
			{
				if (RoguelikeConfig.IsRiddlerFighter(fighterFigure.fighterInfo.packedId))
				{
					RiddlerFighter riddlerFighter = RiddlerFighter.CreateInstance(fighterFigure.transform);
					BoneFollowerGraphic component = riddlerFighter.GetComponent<BoneFollowerGraphic>();
					riddlerFighter.BattleState = this.battleState;
					if (component != null)
					{
						component.skeletonGraphic = fighterFigure.figure.spine;
					}
					return riddlerFighter;
				}
			}
			return null;
		}

		// Token: 0x06005571 RID: 21873 RVA: 0x00090338 File Offset: 0x0008E538
		private void GameOverPvE(BattleResult battleResult)
		{
			BattleController.<>c__DisplayClass146_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass146_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.battleResult = battleResult;
			GameOverRoguelike.ShowPopup(CS$<>8__locals1.battleResult, new System.Action(CS$<>8__locals1.<GameOverPvE>g__OnGameOver_Closed|0));
		}

		// Token: 0x06005572 RID: 21874 RVA: 0x00090370 File Offset: 0x0008E570
		private IEnumerator ShowPopupChooseBuff()
		{
			BattleController.<>c__DisplayClass147_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass147_0();
			CS$<>8__locals1.<>4__this = this;
			WaitForSeconds wait = new WaitForSeconds(0.033333335f);
			PvEBattleStage battleStage = (PvEBattleStage)this._battleStage;
			CS$<>8__locals1.myUserId = GameServerAPI.LoginState.userID;
			int myIndex = this.battleState.myIndex;
			PlayerState playerState = this.battleState.Players[myIndex];
			PvEBattleStage.NodeData node = battleStage.Node;
			float startTime = Time.realtimeSinceStartup;
			float TIMEOUT = 15f;
			List<RoguelikeBuffFighter> fighters = (from e in playerState.Fighters
			select new RoguelikeBuffFighter
			{
				fighterId = e.FighterId,
				position = (int)e.Position,
				hp = (int)e.Hp,
				maxHp = (int)e.MaxHp
			}).ToList<RoguelikeBuffFighter>();
			UnitySingleton<UIManager>.instance.ShowLoading("wait_for_buff_data", -1f, null);
			while (battleStage.ChooseBuffData == null && Time.realtimeSinceStartup - startTime < TIMEOUT)
			{
				yield return wait;
			}
			UnitySingleton<UIManager>.instance.HideLoading("wait_for_buff_data");
			List<PlayerStats.Fighter> fighters2 = GameServerAPI.PlayerStats.pveBattleStats.GetFighters();
			if (fighters2 != null)
			{
				using (List<Tuple<string, int>>.Enumerator enumerator = (from e in fighters2
				select new Tuple<string, int>(BaseAxieData.ToPackedId(e.axie_type, (long)e.axie_id, CS$<>8__locals1.myUserId), e.position)).ToList<Tuple<string, int>>().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Tuple<string, int> tuple = enumerator.Current;
						if (!fighters.Any((RoguelikeBuffFighter e) => e.fighterId == tuple.Item1))
						{
							fighters.Add(new RoguelikeBuffFighter
							{
								fighterId = tuple.Item1,
								position = tuple.Item2,
								hp = 0,
								maxHp = 0
							});
						}
					}
				}
			}
			ChooseRoguelikeBuff.ShowPopup(new ChooseRoguelikeBuff.ViewData
			{
				level = node.level,
				nodeId = node.nodeID,
				fighters = fighters,
				buffData = battleStage.ChooseBuffData,
				requester = new Action<RequestJson>(this.connection.Request),
				closeCallback = new System.Action(CS$<>8__locals1.<ShowPopupChooseBuff>g__OnChooseBuffClose|1)
			}, LayerType.Panel);
			yield break;
		}

		// Token: 0x06005573 RID: 21875 RVA: 0x0009037F File Offset: 0x0008E57F
		private IEnumerator WaitForRewards()
		{
			float TIMEOUT = 10f;
			WaitForSeconds wait = new WaitForSeconds(0.1f);
			float time = Time.realtimeSinceStartup;
			UnitySingleton<UIManager>.instance.ShowLoading("wait_for_reward_data", -1f, null);
			while (this.reward == null && Time.realtimeSinceStartup - time < TIMEOUT)
			{
				yield return wait;
			}
			UnitySingleton<UIManager>.instance.HideLoading("wait_for_reward_data");
			yield break;
		}

		// Token: 0x06005574 RID: 21876 RVA: 0x0009038E File Offset: 0x0008E58E
		private IEnumerator CheckReward()
		{
			yield return this.WaitForRewards();
			this.ShowReward(delegate
			{
				this.FetchAllItemAndMonitor();
				this.QuitToHome(0f, false);
			});
			yield break;
		}

		// Token: 0x06005575 RID: 21877 RVA: 0x000903A0 File Offset: 0x0008E5A0
		private void ShowReward(System.Action callback)
		{
			List<UserItem> rewards = this.GetRewards();
			if (rewards.Count > 0)
			{
				UnitySingleton<UIManager>.instance.Show("Home/Rewards", LayerType.Popup, ViewTransitionType.Active, null, new RewardsView.ViewData
				{
					items = rewards,
					onHide = delegate()
					{
						System.Action callback3 = callback;
						if (callback3 == null)
						{
							return;
						}
						callback3();
					}
				}, LayerQueueType.Normal, "", 0.8f, false, null);
				return;
			}
			System.Action callback2 = callback;
			if (callback2 == null)
			{
				return;
			}
			callback2();
		}

		// Token: 0x06005576 RID: 21878 RVA: 0x00090418 File Offset: 0x0008E618
		private void FetchAllItemAndMonitor()
		{
			BattleController.<FetchAllItemAndMonitor>d__151 <FetchAllItemAndMonitor>d__;
			<FetchAllItemAndMonitor>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<FetchAllItemAndMonitor>d__.<>1__state = -1;
			<FetchAllItemAndMonitor>d__.<>t__builder.Start<BattleController.<FetchAllItemAndMonitor>d__151>(ref <FetchAllItemAndMonitor>d__);
		}

		// Token: 0x06005577 RID: 21879 RVA: 0x00090447 File Offset: 0x0008E647
		private IEnumerator PvE_GameOver_Run(bool isVictory, int unlockedLevel)
		{
			yield return this.WaitForRewards();
			bool isShowingPopup = true;
			bool isFetchPlayerStats = true;
			int nextAccensionLevel = this.GetNextAccensionLevel();
			int num = (nextAccensionLevel > unlockedLevel) ? nextAccensionLevel : 0;
			if (num > 0)
			{
				Locators.RoguelikeData.UnlockedLevel = num;
				UserNewItemData userNewItemData = Locators.DataSystem.Get<UserNewItemData>(RoguelikeData.NOTIFICATION_TYPE);
				userNewItemData.itemIds.Add(RoguelikeData.NOTIFICATION_UNLOCKED_LEVEL);
				userNewItemData.MarkDirty();
				SignalHub.Emit<ChimeraMapLevelChanged>(new ChimeraMapLevelChanged());
			}
			base.StartCoroutine(this.WaitForPvEStageChange(delegate
			{
				isFetchPlayerStats = false;
			}));
			RoguelikeEnd.ShowPopup(isVictory, num, delegate
			{
				isShowingPopup = false;
			});
			while (base.gameObject.activeInHierarchy & isShowingPopup & isFetchPlayerStats)
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (!isVictory)
			{
				RoguelikeData.SetLastPlayedUniqueId(RoguelikeData.UNVALID_NODE_ID);
			}
			this.ShowReward(delegate
			{
				this.QuitToHome(0.5f, true);
			});
			yield break;
		}

		// Token: 0x06005578 RID: 21880 RVA: 0x00090464 File Offset: 0x0008E664
		private IEnumerator WaitForPvEStageChange(System.Action callback)
		{
			BattleController.<>c__DisplayClass153_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass153_0();
			CS$<>8__locals1.hasChange = false;
			CS$<>8__locals1.currentStats = GameServerAPI.PlayerStats.pveBattleStats;
			int num;
			for (int i = 0; i < 4; i = num)
			{
				BattleController.<>c__DisplayClass153_1 CS$<>8__locals2 = new BattleController.<>c__DisplayClass153_1();
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				CS$<>8__locals2.requesting = true;
				GameServerAPI.Dispatch(FluxActions.GetPlayerStats(), delegate(FluxAction fluxAction)
				{
					CS$<>8__locals2.requesting = false;
					PlayerStats.PveBattleStats pveBattleStats = GameServerAPI.PlayerStats.pveBattleStats;
					if (pveBattleStats == null || pveBattleStats.level < CS$<>8__locals2.CS$<>8__locals1.currentStats.level)
					{
						CS$<>8__locals2.CS$<>8__locals1.hasChange = true;
					}
				});
				while (CS$<>8__locals2.requesting)
				{
					yield return new WaitForSeconds(0.1f);
				}
				if (CS$<>8__locals2.CS$<>8__locals1.hasChange)
				{
					yield break;
				}
				yield return new WaitForSeconds(1f);
				CS$<>8__locals2 = null;
				num = i + 1;
			}
			if (callback != null)
			{
				callback();
			}
			yield break;
		}

		// Token: 0x06005579 RID: 21881 RVA: 0x00090473 File Offset: 0x0008E673
		private int GetNextAccensionLevel()
		{
			EndBattleData.Data reward = this.reward;
			if (reward == null)
			{
				return 0;
			}
			return reward.acension_level;
		}

		// Token: 0x0600557A RID: 21882 RVA: 0x00090488 File Offset: 0x0008E688
		private void UpdatePlayerInputs()
		{
			string topViewName = UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup);
			bool flag = !string.IsNullOrEmpty(topViewName) && topViewName != "Battle/InGameChat";
			bool isShowingPnl = this.tutorialTipView.IsShowingPnl;
			bool busy = this.battleState.Winner.IsSome || this.lunarTributing || this.selectFighters.selecting || this.selectCards.selecting || this.selectPosition.selecting || flag || isShowingPnl || this.changingWave;
			bool flag2 = this.NeedTargetPointerFighter();
			bool flag3 = this.NeedTargetPointerPosition();
			bool flag4 = flag2 || flag3;
			this.targetPointer.SetVisible(flag4);
			if (flag4)
			{
				this.targetPointer.targetingType = (flag2 ? typeof(FighterFigure) : typeof(SpawnPoint));
			}
			if (!this.lastSingleTargetAxie && flag2)
			{
				this.targetPointer.targetingType = typeof(FighterFigure);
				this.OnBeginSingleTargetFighter(this.playerInfos[this.mainViewTeam].playerInput.draggingCard);
			}
			else if (this.lastSingleTargetAxie && !flag2)
			{
				this.OnEndSingleTargetFighter();
			}
			this.lastSingleTargetAxie = flag2;
			if (!this.lastTargetPosition && flag3)
			{
				this.targetPointer.targetingType = typeof(SpawnPoint);
				this.OnBeginTargetPosition(this.playerInfos[this.mainViewTeam].playerInput.draggingCard);
			}
			else if (this.lastTargetPosition && !flag3)
			{
				this.OnEndTargetPosition();
			}
			this.lastTargetPosition = flag3;
			if (this.playerInfos[this.mainViewTeam].playerInput != null)
			{
				this.playerInfos[this.mainViewTeam].playerInput.SetBusy(busy);
				this.playerInfos[this.mainViewTeam].playerInput.singleTargeting = flag4;
			}
			if (this.playerInfos[1 - this.mainViewTeam].playerInput != null)
			{
				this.playerInfos[1 - this.mainViewTeam].playerInput.SetBusy(false);
			}
		}

		// Token: 0x0600557B RID: 21883 RVA: 0x000906B8 File Offset: 0x0008E8B8
		private void OnBeginTargetInput(CommonCard commonCard)
		{
			bool flag = this.NeedTargetPointerFighter();
			bool flag2 = this.NeedTargetPointerPosition();
			if (flag)
			{
				this.OnBeginSingleTargetFighter(commonCard);
				return;
			}
			if (flag2)
			{
				this.OnBeginTargetPosition(commonCard);
			}
		}

		// Token: 0x0600557C RID: 21884 RVA: 0x000906E6 File Offset: 0x0008E8E6
		private void OnEndTargetInput(CommonCard commonCard)
		{
			this.OnEndSingleTargetFighter();
			this.OnEndTargetPosition();
		}

		// Token: 0x0600557D RID: 21885 RVA: 0x000906F4 File Offset: 0x0008E8F4
		private bool NeedTargetPointerFighter()
		{
			if (this.playerInfos[this.mainViewTeam].playerInput.draggingCard != null)
			{
				BattleCardInfo battleCardInfo = this.playerInfos[this.mainViewTeam].playerInput.draggingCard.battleCardInfo;
				if (battleCardInfo != null)
				{
					CardState card = this.battleState.GetCard(uint.Parse(battleCardInfo.uniqueId));
					if (card != null && card.hint != null && card.hint.NumOptions.IsSome && card.hint.NumOptions.ValueOrDefault == 1U)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600557E RID: 21886 RVA: 0x00090794 File Offset: 0x0008E994
		private void OnPointerFocus(MonoBehaviour focusingFigure)
		{
			foreach (FighterFigure fighterFigure in this.fighterViews)
			{
				if (this.ShouldTargetPointer(fighterFigure))
				{
					fighterFigure.SetFocusMode((fighterFigure == focusingFigure) ? FocusMode.Targeting : FocusMode.Highlighting);
				}
				else
				{
					fighterFigure.SetFocusMode(FocusMode.None);
				}
			}
		}

		// Token: 0x0600557F RID: 21887 RVA: 0x00090808 File Offset: 0x0008EA08
		private bool ShouldTargetPointer(MonoBehaviour figure)
		{
			FighterFigure fighterFigure = figure as FighterFigure;
			if (fighterFigure != null)
			{
				FighterState fighterState = this.battleState.Fighters.FirstOrDefault((FighterState x) => x.FighterId == fighterFigure.fighterId);
				CommonCard draggingCard = this.playerInfos[this.mainViewTeam].playerInput.draggingCard;
				if (draggingCard != null && draggingCard.battleCardInfo != null)
				{
					uint id = uint.Parse(draggingCard.uniqueId);
					CardState card = this.battleState.GetCard(id);
					if (fighterState != null && card != null && card.hint != null)
					{
						uint fighterIndex = (uint)this.battleState.Fighters.IndexOf(fighterState);
						if (card.CanTarget(fighterIndex))
						{
							return true;
						}
					}
				}
				return false;
			}
			SpawnPoint spawnPoint = figure as SpawnPoint;
			if (spawnPoint != null)
			{
				ValueTuple<int, int> indexOfPoint = this.battleSpawnPoints.GetIndexOfPoint(spawnPoint);
				int item = indexOfPoint.Item1;
				int item2 = indexOfPoint.Item2;
				CommonCard draggingCard2 = this.playerInfos[this.mainViewTeam].playerInput.draggingCard;
				if (draggingCard2 != null && draggingCard2.battleCardInfo != null)
				{
					uint id2 = uint.Parse(draggingCard2.uniqueId);
					CardState card2 = this.battleState.GetCard(id2);
					return item == this.mainViewTeam && card2.PositionCandidates.Contains(item2);
				}
			}
			return false;
		}

		// Token: 0x06005580 RID: 21888 RVA: 0x00090968 File Offset: 0x0008EB68
		private void OnBeginSingleTargetFighter(CommonCard commonCard)
		{
			if (commonCard == null || commonCard.battleCardInfo == null)
			{
				return;
			}
			this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.select_target_fighter);
			CardState card = this.battleState.GetCard(uint.Parse(commonCard.uniqueId));
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.battleState.Fighters.Count))
			{
				FighterState fighter = this.battleState.Fighters[(int)num];
				FighterFigure fighterFigure = this.fighterViews.FirstOrDefault((FighterFigure x) => x.fighterId == fighter.FighterId);
				if (fighterFigure != null)
				{
					if (card.CanTarget(num))
					{
						fighterFigure.SetFocusMode(FocusMode.Highlighting);
					}
					else
					{
						fighterFigure.SetFocusMode(FocusMode.None);
					}
				}
				num += 1U;
			}
		}

		// Token: 0x06005581 RID: 21889 RVA: 0x00090A1F File Offset: 0x0008EC1F
		private void OnEndSingleTargetFighter()
		{
			this.fighterViews.ForEach(delegate(FighterFigure x)
			{
				x.SetFocusMode(FocusMode.None);
			});
		}

		// Token: 0x06005582 RID: 21890 RVA: 0x00090A4C File Offset: 0x0008EC4C
		private CastCardCode ShouldCastCard(CommonCard card)
		{
			if (card.battleCardInfo != null)
			{
				uint id = uint.Parse(card.uniqueId);
				CardState card2 = this.battleState.GetCard(id);
				if (card2 != null && card2.FighterIndex.IsSome)
				{
					uint valueOrDefault = card2.FighterIndex.ValueOrDefault;
					if ((long)this.battleState.Fighters.Count > (long)((ulong)valueOrDefault))
					{
						FighterState fighterState = this.battleState.Fighters[(int)valueOrDefault];
						if (!fighterState.CanAttack)
						{
							return CastCardCode.DisabledFighter;
						}
						if (fighterState.AttackDisabled > 0U && card2.Info.AbilityType.AttackVariant != null)
						{
							return CastCardCode.DisabledAttach;
						}
						if (fighterState.SkillDisabled > 0U && card2.Info.AbilityType.SkillVariant != null)
						{
							return CastCardCode.DisabledSkill;
						}
						if (fighterState.PowerDisabled > 0U && card2.Info.AbilityType.PowerVariant != null)
						{
							return CastCardCode.DisabledPower;
						}
					}
				}
				if (card2 != null)
				{
					if (card2.hint == null)
					{
						return CastCardCode.NoCardHint;
					}
					if (card2.hint.NumOptions.IsSome && card2.hint.NumOptions.ValueOrDefault == 1U)
					{
						FighterFigure focusedFigure = this.targetPointer.focusedObject as FighterFigure;
						if (!(focusedFigure != null))
						{
							return CastCardCode.NoTargetSelected;
						}
						FighterState item = this.battleState.Fighters.FirstOrDefault((FighterState x) => x.FighterId == focusedFigure.fighterId);
						uint item2 = (uint)this.battleState.Fighters.IndexOf(item);
						if (card2.hint.TargetCandidates.Contains(item2))
						{
							return CastCardCode.Ok;
						}
						return CastCardCode.NotAllowTarget;
					}
					else if (card2.NeedTargetPosition)
					{
						SpawnPoint spawnPoint = this.targetPointer.focusedObject as SpawnPoint;
						if (!(spawnPoint != null))
						{
							return CastCardCode.NoTargetSelected;
						}
						ValueTuple<int, int> indexOfPoint = this.battleSpawnPoints.GetIndexOfPoint(spawnPoint);
						int item3 = indexOfPoint.Item1;
						int item4 = indexOfPoint.Item2;
						if (item3 == this.mainViewTeam && card2.PositionCandidates.Contains(item4))
						{
							return CastCardCode.Ok;
						}
						return CastCardCode.NotAllowTarget;
					}
				}
			}
			return CastCardCode.Ok;
		}

		// Token: 0x06005583 RID: 21891 RVA: 0x00090C3C File Offset: 0x0008EE3C
		private bool NeedTargetPointerPosition()
		{
			if (this.playerInfos[this.mainViewTeam].playerInput.draggingCard != null)
			{
				BattleCardInfo battleCardInfo = this.playerInfos[this.mainViewTeam].playerInput.draggingCard.battleCardInfo;
				if (battleCardInfo != null)
				{
					CardState card = this.battleState.GetCard(uint.Parse(battleCardInfo.uniqueId));
					if (card != null && card.hint != null)
					{
						return card.NeedTargetPosition;
					}
				}
			}
			return false;
		}

		// Token: 0x06005584 RID: 21892 RVA: 0x00090CBC File Offset: 0x0008EEBC
		private void OnBeginTargetPosition(CommonCard commonCard)
		{
			if (commonCard == null || commonCard.battleCardInfo == null)
			{
				return;
			}
			this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.select_target_position);
			CardState card = this.battleState.GetCard(uint.Parse(commonCard.uniqueId));
			this.battleSpawnPoints.SetTeamVisible(this.mainViewTeam, false);
			foreach (int position in card.PositionCandidates)
			{
				this.battleSpawnPoints.FindSpawnPoint(this.mainViewTeam, position).SetVisible(true);
			}
			foreach (FighterFigure fighterFigure in this.fighterViews)
			{
				fighterFigure.SetInteractable(false);
			}
		}

		// Token: 0x06005585 RID: 21893 RVA: 0x00090DA8 File Offset: 0x0008EFA8
		private void OnEndTargetPosition()
		{
			this.battleSpawnPoints.SetTeamVisible(this.mainViewTeam, false);
			this.battleSpawnPoints.SetTeamVisible(1 - this.mainViewTeam, false);
			foreach (FighterFigure fighterFigure in this.fighterViews)
			{
				fighterFigure.SetInteractable(true);
			}
		}

		// Token: 0x06005586 RID: 21894 RVA: 0x00090E20 File Offset: 0x0008F020
		private void Step3_SelectPosition(CardState cardState, BattleCardInfo cardInfo)
		{
			this.selectPosition.card = cardState;
			this.selectPosition.cardInfo = cardInfo;
			this.selectPosition.selecting = false;
			if (cardState.NeedTargetPosition)
			{
				if (this.targetPointer.focusedObject != null)
				{
					SpawnPoint spawnPoint = this.targetPointer.focusedObject as SpawnPoint;
					if (spawnPoint != null)
					{
						int item = this.battleSpawnPoints.GetIndexOfPoint(spawnPoint).Item2;
						this.selectPosition.positions = new List<int>
						{
							item
						};
						this.targetPointer.ClearFocus();
					}
				}
			}
			else
			{
				this.selectPosition.positions = new List<int>();
			}
			this.StepFinal_SubmitCard();
		}

		// Token: 0x06005587 RID: 21895 RVA: 0x00090ED4 File Offset: 0x0008F0D4
		public void TargetCard_Check()
		{
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return;
			}
			if ((ulong)this.battleState.TurnPlayerIndex != (ulong)((long)this.mainViewTeam))
			{
				return;
			}
			PlayerSecretState playerSecretState = this.battleState.PlayerSecrets[this.mainViewTeam];
			if (playerSecretState.TargetHint.IsNone)
			{
				return;
			}
			this.TargetCard_ShowCards(playerSecretState.TargetHint.ValueOrDefault);
		}

		// Token: 0x06005588 RID: 21896 RVA: 0x00090F3C File Offset: 0x0008F13C
		private void TargetCard_ShowCards(TargetHint hint)
		{
			BattleController.<>c__DisplayClass173_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass173_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.hint = hint;
			CS$<>8__locals1.cardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(CS$<>8__locals1.hint.CardId.ToString());
			if (CS$<>8__locals1.cardInfo == null || CS$<>8__locals1.hint.NumCards.IsNone)
			{
				return;
			}
			if ((ulong)CS$<>8__locals1.cardInfo.cardState.PlayerIndex != (ulong)((long)this.mainViewTeam))
			{
				return;
			}
			this.selectCards = new BattleController.SelectCardsInfo
			{
				selecting = false,
				cardInfo = CS$<>8__locals1.cardInfo,
				card = CS$<>8__locals1.cardInfo.cardState
			};
			List<CardState> source = (from x in CS$<>8__locals1.hint.CardCandidates
			select CS$<>8__locals1.<>4__this.battleState.GetCard(x) into x
			where x != null
			select x).ToList<CardState>();
			CS$<>8__locals1.cardInfos = (from x in source.Select(new Func<CardState, BattleCardInfo>(this.GetOrCreateCardInfo))
			where x != null
			select x).ToList<BattleCardInfo>();
			this.selectCards.maxNumber = CS$<>8__locals1.hint.NumCards.ValueOrDefault;
			this.selectCards.minNumber = (uint)Math.Min((long)((ulong)CS$<>8__locals1.hint.MinNumCards.ValueOrDefault), (long)CS$<>8__locals1.cardInfos.Count);
			if (CS$<>8__locals1.cardInfos.Count > 0)
			{
				this.selectCards.selecting = true;
				CS$<>8__locals1.<TargetCard_ShowCards>g__showSelectCards|3();
				return;
			}
			CardState cardState = CS$<>8__locals1.cardInfo.cardState;
			if (cardState == null || cardState.Cancelable)
			{
				this.selectCards.selecting = true;
				string text = I2L.SafeGet("confirm_play_card_without_draw_" + CS$<>8__locals1.cardInfo.master.abilityId, null, null);
				if (text == null)
				{
					text = I2L.confirm_play_card_without_draw;
				}
				BaseUIView item = UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, text, false, delegate(bool ok)
				{
					CS$<>8__locals1.<>4__this.selectCards.selecting = false;
					if (ok)
					{
						base.<TargetCard_ShowCards>g__OnSubmit|5(CS$<>8__locals1.hint.CardId, new List<uint>());
						return;
					}
					base.<TargetCard_ShowCards>g__OnCancel|4(CS$<>8__locals1.hint.CardId);
				}, true);
				this.confirmPopups.Add(item);
				return;
			}
			CS$<>8__locals1.<TargetCard_ShowCards>g__OnSubmit|5(CS$<>8__locals1.hint.CardId, new List<uint>());
			this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.play_card_without_draw);
			this.selectCards.selecting = false;
		}

		// Token: 0x06005589 RID: 21897 RVA: 0x00091184 File Offset: 0x0008F384
		private string TranformDescWith(string description2L, int[] customs)
		{
			if (description2L.IsNullOrEmpty())
			{
				return "";
			}
			string text = description2L;
			MatchCollection matchCollection = Regex.Matches(text, "\\<(.*?)\\>", RegexOptions.IgnoreCase);
			if (customs == null)
			{
				using (IEnumerator enumerator = matchCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Match match = (Match)obj;
						string[] array = match.Value.Split(':', StringSplitOptions.None);
						if (array.Length == 2)
						{
							string newValue = array[1].Replace(">", "");
							text = text.Replace(match.Value, newValue);
						}
					}
					return text;
				}
			}
			foreach (object obj2 in matchCollection)
			{
				Match match2 = (Match)obj2;
				string[] array2 = match2.Value.Split(':', StringSplitOptions.None);
				int num;
				if (array2.Length == 2 && int.TryParse(array2[0].Replace("<", ""), out num))
				{
					num--;
					if (num >= 0 && num < customs.Length)
					{
						text = text.Replace(match2.Value, "<color=green>" + customs[num].ToString() + "</color>");
					}
				}
			}
			return text;
		}

		// Token: 0x0600558A RID: 21898 RVA: 0x000912E8 File Offset: 0x0008F4E8
		public void DropCastingCard(string cardUniqueId, PileType targetPileType, System.Action onComplete)
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			if (this.isGameOver)
			{
				if (onComplete != null)
				{
					onComplete();
				}
				return;
			}
			float num = 0f;
			CommonCard[] componentsInChildren = this.castingCardSlot.GetComponentsInChildren<CommonCard>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				CommonCard commonCard = componentsInChildren[i];
				if (string.IsNullOrEmpty(cardUniqueId) || commonCard.uniqueId.Equals(cardUniqueId))
				{
					int teamIndex = 0;
					CardState cardState = this.FindAvailableCard(teamIndex, commonCard.uniqueId);
					if (cardState == null)
					{
						int teamIndex2 = teamIndex;
						teamIndex = teamIndex2 + 1;
						cardState = this.FindAvailableCard(teamIndex, commonCard.uniqueId);
					}
					if (cardState != null)
					{
						Log.Warning("Drop Back To Hand: " + commonCard.battleCardInfo.uniqueId, null);
						HandController handController = this.playerInfos[teamIndex].handController;
						if (handController != null)
						{
							handController.AddNewCard(commonCard.battleCardInfo, commonCard, this.castingCardSlot, PileType.None, delegate
							{
								PlayerInput playerInput = this.playerInfos[teamIndex].playerInput;
								if (playerInput == null)
								{
									return;
								}
								HandController handController2 = this.playerInfos[teamIndex].handController;
								playerInput.BeginInputPhase((handController2 != null) ? handController2.cards : null);
							});
						}
					}
					else
					{
						num += 0.5f;
						this.MoveCardToHide(commonCard, targetPileType, 0.8f, null);
						if (!string.IsNullOrEmpty(cardUniqueId))
						{
							List<CommonCard> list = this.castingCardSlot.GetComponentsInChildren<CommonCard>().ToList<CommonCard>();
							list.Sort((CommonCard x, CommonCard y) => x.transform.position.x.CompareTo(y.transform.position.x));
							for (int j = 0; j < list.Count; j++)
							{
								CommonCard commonCard2 = list[j];
								Vector3 pos = this.castingCardSlot.position + new Vector3(1.5f * (float)j, 0f, 0f);
								commonCard2.DOMove(pos, 0.2f);
								commonCard2.DOFade((j == 0) ? 1f : 0.5f, 0.2f);
							}
						}
					}
				}
			}
			this.RunAfterSeconds(num + 0.2f, onComplete);
		}

		// Token: 0x0600558B RID: 21899 RVA: 0x000914FC File Offset: 0x0008F6FC
		public void MoveCardToHide(CommonCard card, PileType pileType, float ts = 0.8f, System.Action onComplete = null)
		{
			if (this == null || base.gameObject == null || card == null)
			{
				return;
			}
			BattleCardInfo battleCardInfo = card.battleCardInfo;
			CardState cardState = (battleCardInfo != null) ? battleCardInfo.cardState : null;
			if (cardState == null)
			{
				cardState = this.battleState.GetCard(uint.Parse(card.uniqueId));
			}
			if (cardState == null)
			{
				System.Action onComplete2 = onComplete;
				if (onComplete2 != null)
				{
					onComplete2();
				}
				Log.Error("Not found CardState: " + card.uniqueId, null);
				return;
			}
			int playerIndex = (int)cardState.PlayerIndex;
			BattlePlayerInfo info = this.playerInfos[playerIndex];
			card.DOKill(true);
			if (this.playerInfos[this.battleState.myIndex].handController != null)
			{
				this.playerInfos[this.battleState.myIndex].handController.RemoveCard(card);
			}
			card.transform.SetParent(base.transform, true);
			Vector3 a;
			if (pileType == PileType.Banish)
			{
				a = info.banishText.transform.parent.position;
				this.RunAfterSeconds(0.5f * ts, delegate
				{
					if (info.banishText != null)
					{
						info.banishText.Show(0f);
					}
				});
			}
			else if (pileType == PileType.Draw)
			{
				a = info.drawText.transform.parent.position;
			}
			else
			{
				if (pileType == PileType.Transform || pileType == PileType.Removal)
				{
					Vector3 position = card.rootTransform.position;
					UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/card-banish-green", position, 0, 1f, 1f, 0f);
					card.DOFade(0f, 0.1f * ts).OnComplete(delegate
					{
						CardFactory.RestockObject(card);
						System.Action onComplete3 = onComplete;
						if (onComplete3 == null)
						{
							return;
						}
						onComplete3();
					});
					return;
				}
				if (pileType == PileType.Hand && info.handText != null)
				{
					a = info.handText.transform.parent.position;
				}
				else
				{
					a = info.discardText.transform.parent.position;
					if (BattleData.instance.liveMode != LiveMode.LiveView && playerIndex == this.mainViewTeam)
					{
						a -= new Vector3(1.1f, -1.3f, 0f);
					}
					this.RunAfterSeconds(0.5f * ts, delegate
					{
						if (info.discardPileView != null)
						{
							info.discardPileView.MoveOneCard();
						}
					});
				}
			}
			Vector3 vector = a - card.transform.position;
			if (BattleData.instance.liveMode != LiveMode.LiveView && playerIndex == this.mainViewTeam)
			{
				vector.y = Mathf.Min(-0.1f, vector.y);
			}
			float overshoot = Mathf.Abs(12.89f / vector.y);
			card.ActiveTrail(true);
			card.transform.DOBlendableMoveBy(new Vector3(vector.x, 0f, 0f), 0.6f * ts, false).SetEase(Ease.InCubic);
			card.DORotate(new Vector3(0f, 0f, 40f), 0.4f * ts, true).SetEase(Ease.InQuint).SetDelay(0.1f * ts);
			card.DOScale(0.2f, 0.3f * ts).SetEase(Ease.InQuint);
			card.DOFade(0f, 0.2f * ts).SetEase(Ease.InQuint).SetDelay(0.4f * ts);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(card.transform.DOBlendableMoveBy(new Vector3(0f, vector.y, 0f), 0.6f * ts, false).SetEase(Ease.InBack, overshoot));
			sequence.AppendInterval(0.2f);
			sequence.OnComplete(delegate
			{
				if (card != null)
				{
					card.ActiveTrail(false);
					CardFactory.RestockObject(card);
				}
				System.Action onComplete3 = onComplete;
				if (onComplete3 == null)
				{
					return;
				}
				onComplete3();
			});
		}

		// Token: 0x0600558C RID: 21900 RVA: 0x00091918 File Offset: 0x0008FB18
		public void DiscardCard(string cardUniqueId, int teamIndex, PileType targetPileType = PileType.Discard, System.Action onComplete = null)
		{
			BattleController.<DiscardCard>d__179 <DiscardCard>d__;
			<DiscardCard>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<DiscardCard>d__.<>4__this = this;
			<DiscardCard>d__.cardUniqueId = cardUniqueId;
			<DiscardCard>d__.teamIndex = teamIndex;
			<DiscardCard>d__.targetPileType = targetPileType;
			<DiscardCard>d__.onComplete = onComplete;
			<DiscardCard>d__.<>1__state = -1;
			<DiscardCard>d__.<>t__builder.Start<BattleController.<DiscardCard>d__179>(ref <DiscardCard>d__);
		}

		// Token: 0x0600558D RID: 21901 RVA: 0x00091970 File Offset: 0x0008FB70
		public void MoveCardToCenter(CommonCard card, System.Action onComplete, float moveTime = 0.3f)
		{
			CommonCard[] componentsInChildren = this.centerCardSlot.GetComponentsInChildren<CommonCard>(true);
			card.transform.SetParent(this.centerCardSlot.transform, true);
			card.transform.SetAsLastSibling();
			Vector2 v = this.centerCardSlot.position + new Vector3(2.3f * (float)componentsInChildren.Length, 0f, 0f);
			card.DOMove(v, moveTime);
			card.DOScale(0.8f, moveTime);
			card.DOFade(1f, moveTime);
			card.SetRotate(0f);
			card.ActiveTrail(true);
			this.RunAfterSeconds(moveTime + 0.2f, delegate
			{
				card.ActiveTrail(false);
				System.Action onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2();
			});
		}

		// Token: 0x0600558E RID: 21902 RVA: 0x00091A68 File Offset: 0x0008FC68
		public bool CastCard(string cardUniqueId, int playerIndex)
		{
			CommonCard[] componentsInChildren = this.castingCardSlot.GetComponentsInChildren<CommonCard>(true);
			if (componentsInChildren.Any((CommonCard c) => string.Equals(c.uniqueId, cardUniqueId)))
			{
				return false;
			}
			HandController handController = this.playerInfos[playerIndex].handController;
			CommonCard commonCard = (handController != null) ? handController.FindCardByUniqueId(cardUniqueId) : null;
			if (commonCard == null)
			{
				BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(cardUniqueId);
				if (playerIndex != this.battleState.myIndex)
				{
					CardState card = this.battleState.GetCard(cardUniqueId);
					if (card != null && (card.Info.AbilityType.IsSecret || card.Shield > 0U))
					{
						battleCardInfo = null;
					}
				}
				BattleCardInfo cardInfo = battleCardInfo;
				TextMeshProUGUI handText = this.playerInfos[playerIndex].handText;
				Transform holder;
				if (handText == null)
				{
					holder = null;
				}
				else
				{
					Transform transform = handText.transform;
					holder = ((transform != null) ? transform.parent : null);
				}
				commonCard = CardFactory.NewNormalCard(cardInfo, holder);
				commonCard.uniqueId = cardUniqueId;
				if (commonCard == null)
				{
					Log.Error(string.Format("Can not create card {0}, from team {1}", cardUniqueId, playerIndex), null);
					return false;
				}
			}
			float duration = 0.25f;
			Vector2 v = this.castingCardSlot.position + new Vector3(1.5f * (float)componentsInChildren.Length, 0f, 0f);
			HandController handController2 = this.playerInfos[playerIndex].handController;
			if (handController2 != null)
			{
				handController2.RemoveCard(commonCard);
			}
			commonCard.transform.SetParent(this.castingCardSlot.transform, true);
			commonCard.transform.position = commonCard.rootTransform.position;
			commonCard.transform.SetAsFirstSibling();
			commonCard.SetScale(GameDefines.CardCastScale);
			commonCard.SetRotate(0f);
			commonCard.ActiveBackglow(true, new Color(0f, 0f, 0f, 0.39215687f));
			commonCard.SetAlphaFloat((componentsInChildren.Length != 0) ? 0.5f : 1f);
			commonCard.DOMove(v, duration);
			commonCard.ActiveTrail(false);
			HandController handController3 = this.playerInfos[playerIndex].handController;
			if (handController3 != null)
			{
				handController3.MarkRelayout(1.75f);
			}
			Func<uint, bool> <>9__4;
			System.Action <>9__3;
			this.RunAfterCheck(() => (!this.selectFighters.selecting || !(this.selectFighters.cardInfo.uniqueId == cardUniqueId)) && (!this.selectPosition.selecting || !(this.selectPosition.cardInfo.uniqueId == cardUniqueId)), delegate
			{
				MonoBehaviour <>4__this = this;
				float seconds = 3f;
				System.Action action;
				if ((action = <>9__3) == null)
				{
					action = (<>9__3 = delegate()
					{
						IEnumerable<uint> castedCards = this.battleState.Players[playerIndex].castedCards;
						Func<uint, bool> predicate;
						if ((predicate = <>9__4) == null)
						{
							predicate = (<>9__4 = ((uint x) => (x.ToString() ?? "") == cardUniqueId));
						}
						if (!castedCards.Any(predicate))
						{
							this.DropCastingCard(cardUniqueId, PileType.Discard, null);
						}
					});
				}
				<>4__this.RunAfterSeconds(seconds, action);
			});
			return true;
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x0600558F RID: 21903 RVA: 0x00091CEA File Offset: 0x0008FEEA
		public List<BattlePlayerInfo> playerInfos
		{
			get
			{
				if (BattleData.instance.liveMode == LiveMode.LiveView)
				{
					return this.playerInfosWatch;
				}
				return this.playerInfosNormal;
			}
		}

		// Token: 0x06005590 RID: 21904 RVA: 0x00091D06 File Offset: 0x0008FF06
		private void CountWaiting()
		{
			this.waitingCount++;
		}

		// Token: 0x06005591 RID: 21905 RVA: 0x00091D16 File Offset: 0x0008FF16
		private void UnCountWaiting(float delay = 0.5f)
		{
			if (BattleData.instance.liveMode == LiveMode.Replay)
			{
				this.RunAfterSeconds(delay, delegate
				{
					this.waitingCount--;
				});
				return;
			}
			this.waitingCount--;
		}

		// Token: 0x06005592 RID: 21906 RVA: 0x00091D48 File Offset: 0x0008FF48
		public void OnYourTurnEnd()
		{
			this.playerInfos[this.mainViewTeam].endturnButton.SafeActive(false);
		}

		// Token: 0x06005593 RID: 21907 RVA: 0x00091D68 File Offset: 0x0008FF68
		public void OnCastedCard(int cardUniqueId)
		{
			CardState card = this.battleState.GetCard((uint)cardUniqueId);
			if (card != null)
			{
				PlayerState playerState = this.battleState.Players[(int)card.PlayerIndex];
				if (playerState.castedCards.All((uint x) => (ulong)x != (ulong)((long)cardUniqueId)))
				{
					playerState.castedCards.Add(card.uniqueId);
				}
				foreach (CardState param in playerState.GetAllCards())
				{
					this.PostCardBattleEvent(CardBattleEventID.ChangeCardVisualState, param);
				}
			}
		}

		// Token: 0x06005594 RID: 21908 RVA: 0x00091E24 File Offset: 0x00090024
		public void OnCanceledCard(int cardUniqueId)
		{
			CardState card = this.battleState.GetCard((uint)cardUniqueId);
			if (card != null)
			{
				this.battleState.Players[(int)card.PlayerIndex].castedCards.Remove(card.uniqueId);
			}
			this.MoveCastedCardToHand(cardUniqueId);
		}

		// Token: 0x06005595 RID: 21909 RVA: 0x00091E6F File Offset: 0x0009006F
		public void OnInvalidMove(int cardUniqueId)
		{
			this.MoveCastedCardToHand(cardUniqueId);
		}

		// Token: 0x06005596 RID: 21910 RVA: 0x00091E78 File Offset: 0x00090078
		private void MoveCastedCardToHand(int cardUniqueId)
		{
			CommonCard commonCard = this.castingCardSlot.GetComponentsInChildren<CommonCard>().FirstOrDefault((CommonCard x) => x.uniqueId == cardUniqueId.ToString());
			if (commonCard == null)
			{
				return;
			}
			if (this.FindAvailableCard(this.mainViewTeam, commonCard.uniqueId) == null)
			{
				return;
			}
			if (this.playerInfos[this.mainViewTeam].handController == null)
			{
				return;
			}
			this.playerInfos[this.mainViewTeam].handController.AddNewCard(commonCard.battleCardInfo, commonCard, null, PileType.None, delegate
			{
				this.playerInfos[this.mainViewTeam].playerInput.BeginInputPhase(this.playerInfos[this.mainViewTeam].handController.cards);
			});
		}

		// Token: 0x06005597 RID: 21911 RVA: 0x00091F24 File Offset: 0x00090124
		public FighterFigure GetFighterView(object fighterId)
		{
			return this.fighterViews.Find((FighterFigure x) => x.fighterId == fighterId.ToString());
		}

		// Token: 0x06005598 RID: 21912 RVA: 0x00091F58 File Offset: 0x00090158
		public Dictionary<string, FighterFigure> FighterViewsMap()
		{
			Dictionary<string, FighterFigure> dictionary = new Dictionary<string, FighterFigure>();
			foreach (FighterFigure fighterFigure in this.fighterViews)
			{
				if (!dictionary.ContainsKey(fighterFigure.fighterId))
				{
					dictionary.Add(fighterFigure.fighterId, fighterFigure);
				}
			}
			return dictionary;
		}

		// Token: 0x06005599 RID: 21913 RVA: 0x00091FC8 File Offset: 0x000901C8
		private CardState FindAvailableCard(int teamIndex, string cardUniqueId)
		{
			foreach (CardState cardState in this.battleState.Players[teamIndex].GetCardsInHand())
			{
				if (cardState != null && cardUniqueId == cardState.uniqueId.ToString())
				{
					return cardState;
				}
			}
			return null;
		}

		// Token: 0x0600559A RID: 21914 RVA: 0x00092044 File Offset: 0x00090244
		public void ActiveSecretCard(CardState cardState, int teamIndex)
		{
			if (cardState.FighterIndex.IsNone)
			{
				return;
			}
			FighterState fighterState = this.battleState.Fighters[(int)cardState.FighterIndex.ValueOrDefault];
			FighterFigure fighterView = this.GetFighterView(fighterState.FighterId);
			if (fighterView != null)
			{
				FighterHpBar componentInChildren = fighterView.GetComponentInChildren<FighterHpBar>(true);
				if (componentInChildren != null)
				{
					Transform transform = fighterView.transform.FindChildByRecursion("secret");
					UnitySingleton<SecretCardManager>.instance.SpawnSecretCard(componentInChildren.transform, (transform == null) ? null : transform.transform, cardState.uniqueId.ToString());
				}
			}
		}

		// Token: 0x0600559B RID: 21915 RVA: 0x000920E4 File Offset: 0x000902E4
		private IEnumerator InitCardViews(List<CardState> cards, int teamIndex, System.Action callback)
		{
			this.CountWaiting();
			List<CardState> list = new List<CardState>(cards);
			PlayerState teamState = this.battleState.Players[teamIndex];
			if (teamState.secretState != null)
			{
				list.Sort(delegate(CardState x, CardState y)
				{
					FighterState fighterStateByCard = teamState.GetFighterStateByCard(x.uniqueId);
					FighterState fighterStateByCard2 = teamState.GetFighterStateByCard(y.uniqueId);
					if (fighterStateByCard == null && fighterStateByCard2 == null)
					{
						return 0;
					}
					if (fighterStateByCard == null)
					{
						return 1;
					}
					if (fighterStateByCard2 == null)
					{
						return -1;
					}
					return fighterStateByCard2.Position.CompareTo(fighterStateByCard.Position);
				});
			}
			WaitForSeconds wait = new WaitForSeconds(0.25f);
			ValueTuple<HandController, PlayerInput> valueTuple = this.playerInfos[teamIndex].handAndInput();
			HandController hand = valueTuple.Item1;
			PlayerInput input = valueTuple.Item2;
			System.Action <>9__1;
			foreach (CardState cardState in list)
			{
				BattleCardInfo orCreateCardInfo = this.GetOrCreateCardInfo(cardState);
				if (hand)
				{
					HandController hand2 = hand;
					BattleCardInfo cardInfo = orCreateCardInfo;
					CommonCard reUseCard = null;
					Transform fromTransform = null;
					PileType fromPile = PileType.Draw;
					System.Action onComplete;
					if ((onComplete = <>9__1) == null)
					{
						onComplete = (<>9__1 = delegate()
						{
							input.refCards = hand.cards;
						});
					}
					hand2.AddNewCard(cardInfo, reUseCard, fromTransform, fromPile, onComplete);
				}
				yield return wait;
			}
			List<CardState>.Enumerator enumerator = default(List<CardState>.Enumerator);
			if (callback != null)
			{
				callback();
			}
			this.UnCountWaiting(0.9f);
			yield break;
			yield break;
		}

		// Token: 0x0600559C RID: 21916 RVA: 0x00092108 File Offset: 0x00090308
		protected void InitNewRound(int teamIndex)
		{
			List<string> idFighters = (from x in this.battleState.Fighters
			where (ulong)x.PlayerIndex == (ulong)((long)teamIndex)
			orderby x.Position descending
			select x.FighterId.ToString()).ToList<string>();
			HandController handController = this.playerInfos[teamIndex].handController;
			if (handController == null)
			{
				return;
			}
			handController.NewRound(idFighters);
		}

		// Token: 0x0600559D RID: 21917 RVA: 0x000921B0 File Offset: 0x000903B0
		public BattleCardInfo GetOrCreateCardInfo(CardState cardState)
		{
			if (cardState == null)
			{
				return null;
			}
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(cardState.Info.Id.ToString());
			return this.PrepareCard(battleCardInfo, cardState);
		}

		// Token: 0x0600559E RID: 21918 RVA: 0x000921E8 File Offset: 0x000903E8
		public BattleCardInfo GetOrCreateCardInfo(ChimeraAbility chimeraAbility, int fighterIndex)
		{
			return this.PrepareCard(chimeraAbility, fighterIndex);
		}

		// Token: 0x0600559F RID: 21919 RVA: 0x000921F4 File Offset: 0x000903F4
		public BattleCardInfo PrepareCard(ChimeraAbility chimeraAbility, int fighterIndex)
		{
			FighterState fighterState = this.battleState.Fighters[fighterIndex];
			return UnitySingleton<BattleCardDictionary>.instance.Add(chimeraAbility, fighterState);
		}

		// Token: 0x060055A0 RID: 21920 RVA: 0x00092220 File Offset: 0x00090420
		protected BattleCardInfo PrepareCard(BattleCardInfo battleCardInfo, CardState cardState)
		{
			FighterState fighterState = null;
			if (cardState != null && cardState.FighterIndex.IsSome)
			{
				fighterState = this.battleState.Fighters[(int)cardState.FighterIndex.ValueOrDefault];
			}
			if (battleCardInfo == null)
			{
				battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Add(cardState, fighterState);
			}
			if (battleCardInfo == null)
			{
				return null;
			}
			battleCardInfo.SetCard(cardState);
			battleCardInfo.SetFighter(fighterState);
			return battleCardInfo;
		}

		// Token: 0x060055A1 RID: 21921 RVA: 0x00092280 File Offset: 0x00090480
		private void InitParallax()
		{
			string text = "";
			string text2 = "";
			if (this.battleState.BattleInfo.BattleType == "pve" && this.pveNode != null)
			{
				text = this.pveNode.background;
				text2 = this.pveNode.music;
			}
			BattleBGMusicConfig battleBGMusicConfig = Locators.DataSystem.Get<BattleBGMusicConfig>(null);
			string battleType = this.battleState.BattleInfo.BattleType;
			if (text.IsNotOk())
			{
				text = battleBGMusicConfig.GetBattleBG(battleType);
			}
			if (text2.IsNotOk())
			{
				text2 = battleBGMusicConfig.GetBattleMusic(battleType);
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Locators.AssetDB.Get<GameObject>(text), Vector3.zero, Quaternion.identity, base.transform);
			gameObject.name = "Parallax";
			this.parallaxV3 = gameObject.GetComponent<ParallaxV3>();
			UnitySingleton<AudioManager>.instance.PlayMusic(text2, false);
		}

		// Token: 0x060055A2 RID: 21922 RVA: 0x00092359 File Offset: 0x00090559
		private IEnumerator InitView()
		{
			SkillEffect.multipleEffect = true;
			BuffEffect.multipleEffect = true;
			this.vfxController = new BattleVfxController(this);
			this.funnyController = new BattleFunnyController(this);
			BattleProcessor connection = this.connection;
			connection.OnNewRawMessage = (UnityAction<ActionMessage>)Delegate.Combine(connection.OnNewRawMessage, new UnityAction<ActionMessage>(this.funnyController.Funny_OnNewRawMessage));
			BattleParticleSystem instance = UnitySingleton<BattleParticleSystem>.instance;
			instance.LoadParticle("GameObject/Particle/SmokeSummon");
			instance.LoadParticle("GameObject/Particle/card-addition");
			instance.LoadParticle("GameObject/Particle/card-banish");
			instance.LoadParticle("GameObject/Particle/card-banish-green");
			this.clockView.SafeActive(!this.battleState.PveNodeId.IsSome);
			this.battleSpawnPoints = this.parallaxV3.GetComponentInChildren<BattleSpawnPoints>();
			this.fightersParents = new List<Canvas>
			{
				this.parallaxV3.leftObject.GetComponent<Canvas>(),
				this.parallaxV3.rightObject.GetComponent<Canvas>()
			};
			LiveMode liveMode = BattleData.instance.liveMode;
			if (liveMode == LiveMode.LiveView)
			{
				this.playerInfosNormal.ForEach(delegate(BattlePlayerInfo x)
				{
					x.ToggleEnableAll(false);
				});
				this.playerInfosWatch.ForEach(delegate(BattlePlayerInfo x)
				{
					x.ToggleEnableAll(true);
				});
				this.watchUI.SafeActive(true);
				this.normalUI.SafeActive(false);
			}
			else
			{
				this.playerInfosWatch.ForEach(delegate(BattlePlayerInfo x)
				{
					x.ToggleEnableAll(false);
				});
				this.playerInfosNormal.ForEach(delegate(BattlePlayerInfo x)
				{
					x.ToggleEnableAll(true);
				});
				this.watchUI.SafeActive(false);
				this.normalUI.SafeActive(true);
			}
			if (HttpConstants.Current.common.hideOpponentPiles)
			{
				TextMeshProUGUI energyText = this.playerInfos[1].energyText;
				if (energyText != null)
				{
					energyText.transform.parent.SafeActive(liveMode > LiveMode.Live);
				}
				TextMeshProUGUI discardText = this.playerInfos[1].discardText;
				if (discardText != null)
				{
					discardText.transform.parent.SafeActive(liveMode > LiveMode.Live);
				}
				DelayCounterText banishText = this.playerInfos[1].banishText;
				if (banishText != null)
				{
					banishText.transform.parent.SafeActive(liveMode > LiveMode.Live);
				}
				TextMeshProUGUI drawText = this.playerInfos[1].drawText;
				if (drawText != null)
				{
					drawText.transform.parent.SafeActive(liveMode > LiveMode.Live);
				}
			}
			if (this.mainViewTeam != 0)
			{
				this.playerInfos.Reverse();
				this.topTurnIndicator.Reverse();
				this.centerTurnIndicator.Reverse();
				this.battleSpawnPoints.Reverse();
				this.fightersParents.Reverse();
			}
			bool flag = liveMode == LiveMode.LiveView && this.battleState.PveNodeId.IsSome;
			if (liveMode == LiveMode.Live || flag)
			{
				this.playerInfos[this.mainViewTeam].handController.SetLayout(true, true);
				if (this.playerInfos[1 - this.mainViewTeam] != null)
				{
					this.playerInfos[1 - this.mainViewTeam].handController.SetVisible(false, 0.8f);
					this.playerInfos[1 - this.mainViewTeam].playerInput = null;
					this.playerInfos[1 - this.mainViewTeam].handController = null;
				}
			}
			else
			{
				this.playerInfos.ForEach(delegate(BattlePlayerInfo x)
				{
					x.handController.SetVisible(true, 0.8f);
				});
				this.playerInfos[this.mainViewTeam].handController.SetLayout(false, true);
				this.playerInfos[1 - this.mainViewTeam].handController.SetLayout(false, false);
			}
			string battleType = this.battleState.BattleInfo.BattleType;
			this.playerInfos[1].energyView.SafeActive(battleType != "tutorial_pve");
			this.targetPointer.OnPointerForcus = new Action<MonoBehaviour>(this.OnPointerFocus);
			this.targetPointer.ShouldTargetFigure = new Func<MonoBehaviour, bool>(this.ShouldTargetPointer);
			this.playerInfos[this.mainViewTeam].playerInput.ShouldCastCard = new Func<CommonCard, CastCardCode>(this.ShouldCastCard);
			this.playerInfos[this.mainViewTeam].playerInput.OnBeginSingleTarget = new Action<CommonCard>(this.OnBeginTargetInput);
			this.playerInfos[this.mainViewTeam].playerInput.OnEndSingleTarget = new Action<CommonCard>(this.OnEndTargetInput);
			foreach (PlayerState playerState in this.battleState.Players)
			{
				int index = this.battleState.Players.IndexOf(playerState);
				string username = playerState.Info.Name;
				int teamId;
				if (battleType == "pve" && playerState.Fighters.Count > 0 && playerState.Fighters[0].ChimeraInfo.IsSome && int.TryParse(playerState.Info.TeamId, out teamId))
				{
					username = Utils.GetChimeraTeamName(teamId);
				}
				BattlePlayerInfo battlePlayerInfo = this.playerInfos[index];
				if (battlePlayerInfo != null)
				{
					battlePlayerInfo.SetPlayer(playerState, username);
				}
			}
			foreach (BattlePlayerInfo battlePlayerInfo2 in this.playerInfos)
			{
				if (!(battlePlayerInfo2.handController == null))
				{
					BattlePlayerInfo info1 = battlePlayerInfo2;
					battlePlayerInfo2.handController.OnAnimationDrawOneCard = delegate(HandController hand, PileType fromPile)
					{
						if (info1.drawPileView != null)
						{
							info1.drawPileView.MoveOneCard();
						}
						if (fromPile == PileType.Discard && info1.discardPileView != null)
						{
							info1.discardPileView.MoveOneCard();
						}
					};
				}
			}
			foreach (PlayerState playerState2 in this.battleState.Players)
			{
				int index2 = this.battleState.Players.IndexOf(playerState2);
				SeasonRank seasonRank;
				Enum.TryParse<SeasonRank>(playerState2.Info.Rank.ValueOrDefault, out seasonRank);
				int tier = (int)(playerState2.Info.Tier.IsSome ? playerState2.Info.Tier.ValueOrDefault : 4);
				RankTier self = new RankTier
				{
					rank = seasonRank,
					tier = tier
				};
				if (seasonRank == SeasonRank.Challenger)
				{
					BattlePlayerInfo battlePlayerInfo3 = this.playerInfos[index2];
					if (battlePlayerInfo3 != null)
					{
						battlePlayerInfo3.eloText.SafeText(string.Format("{0} #{1}", self.rank2L(), playerState2.Info.topRank));
					}
				}
				else
				{
					BattlePlayerInfo battlePlayerInfo4 = this.playerInfos[index2];
					if (battlePlayerInfo4 != null)
					{
						battlePlayerInfo4.eloText.SafeText(self.rankTier2L() ?? "");
					}
				}
			}
			for (int i = 0; i < this.playerInfos.Count; i++)
			{
				PlayerStatusesView playerStatusesView = this.playerInfos[i].playerStatusesView;
				if (playerStatusesView != null)
				{
					playerStatusesView.Setup(this.battleState, (uint)i);
				}
			}
			if (liveMode == LiveMode.Replay)
			{
				this.replayLayer.SafeActive(true);
				this.optionButton.SafeActive(false);
				this.replayLayer.RegisterCardBattleListener(CardBattleEventID.OnShowingGameOver, delegate(object _)
				{
					this.replayLayer.SafeActive(false);
				});
			}
			else
			{
				this.replayLayer.SafeActive(false);
				this.optionButton.SafeActive(true);
			}
			this.chatButtons.ForEach(delegate(Button x)
			{
				x.SafeActive(liveMode == LiveMode.Live);
			});
			this.lunarTributeButton.SafeActive(liveMode == LiveMode.Live && !HttpConstants.Current.featureSetting.IsHidden("lunarTribute"));
			if (liveMode != LiveMode.Live)
			{
				using (List<BattlePlayerInfo>.Enumerator enumerator2 = this.playerInfos.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						BattlePlayerInfo battlePlayerInfo5 = enumerator2.Current;
						battlePlayerInfo5.endturnButton.SafeActive(false);
						battlePlayerInfo5.endturnButton = null;
					}
					goto IL_905;
				}
			}
			for (int j = 0; j < this.playerInfos.Count; j++)
			{
				this.playerInfos[j].endturnButton.SafeActive((ulong)this.battleState.TurnPlayerIndex == (ulong)((long)j));
			}
			IL_905:
			this.tmpWaveNumber.SafeText(I2L.battle_wave.Replace("{current}", (this.battleState.ChimeraWaveNumber + 1U).ToString()).Replace("{total}", this.battleState.TotalChimeraWave.ToString()));
			this.tmpWaveNumber.SafeActive(battleType != "pve" && this.battleState.PveNodeId.IsSome && this.battleState.TotalChimeraWave > 0U);
			this.playerInfos.ForEach(delegate(BattlePlayerInfo x)
			{
				if (x.hpBar == null)
				{
					return;
				}
				Env.Battle battle = HttpConstants.Current.battle;
				bool active = battle.whpEnable && battle.whpLiveModes.Contains(liveMode) && !battle.whpIgnoreBattleTypes.Contains(battleType);
				x.hpBar.SafeActive(active);
				x.hpBar.hpText.SafeActive(battle.whpShowNumber);
			});
			int loadedFighters = 0;
			Action<FighterFigure> <>9__10;
			foreach (FighterState fighterState in this.battleState.Fighters)
			{
				FighterState fighterState2 = fighterState;
				Action<FighterFigure> onComplete;
				if ((onComplete = <>9__10) == null)
				{
					onComplete = (<>9__10 = delegate(FighterFigure figure)
					{
						int loadedFighters = loadedFighters;
						loadedFighters++;
						if (figure != null)
						{
							Vector3 v = figure.transform.position + new Vector3(0f, 0.5f, 0f);
							UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/SmokeSummon", v, 0, 1f, 1f, 0f);
						}
					});
				}
				this.CreateFighterView(fighterState2, onComplete, false);
			}
			yield return new WaitUntil(() => loadedFighters >= this.battleState.Fighters.Count);
			this.ApplyFighterStatuses();
			this.ApplyFighterIntents();
			this.ApplyFighterEnergyBursts();
			this.InitFirstCards();
			yield return base.StartCoroutine(this.AfterInitView());
			yield return null;
			this.topTurnIndicator.SetTurnNumber(this.battleState.TurnNumber);
			this.topTurnIndicator.SetCurrentTurn(this.battleState.TurnPlayerIndex, (ulong)this.battleState.TurnPlayerIndex == (ulong)((long)this.mainViewTeam), null);
			this.MoveParallax();
			yield break;
		}

		// Token: 0x060055A3 RID: 21923 RVA: 0x00092368 File Offset: 0x00090568
		private void MoveParallax()
		{
			if ((long)this.mainViewTeam == (long)((ulong)this.battleState.TurnPlayerIndex))
			{
				this.parallaxV3.MoveLeft();
				return;
			}
			this.parallaxV3.MoveRight();
		}

		// Token: 0x060055A4 RID: 21924 RVA: 0x00092398 File Offset: 0x00090598
		private void UpdateCardVisuals()
		{
			foreach (PlayerState playerState in this.battleState.Players)
			{
				int num = int.MaxValue;
				List<CardState> cardsInHand = playerState.GetCardsInHand();
				if (cardsInHand.Count > 0)
				{
					List<CardState> list = (from x in cardsInHand
					where x.visualState() == CardVisualState.Playable
					select x).ToList<CardState>();
					int num2;
					if (list.Count > 0)
					{
						num2 = (from x in list
						select x.energy).Min();
					}
					else
					{
						num2 = 0;
					}
					num = num2;
				}
				this.playerInfos[playerState.PlayerIndex].HighlightEnergy = ((playerState.EnergyClient < num) ? 0.8f : 1f);
			}
		}

		// Token: 0x060055A5 RID: 21925 RVA: 0x00092498 File Offset: 0x00090698
		private void CheckBreakAfk()
		{
			if (this.battleState.Players[this.mainViewTeam].Afk && !this.battleState.Winner.IsSome && Utils.HasAnyInput())
			{
				LiveBattleProcessor liveBattleProcessor = this.connection as LiveBattleProcessor;
				if (liveBattleProcessor != null)
				{
					liveBattleProcessor.RequestBreakAfk();
				}
			}
		}

		// Token: 0x060055A6 RID: 21926 RVA: 0x000924F0 File Offset: 0x000906F0
		private void UpdateShortcutKeys()
		{
			if (!HttpConstants.Current.battle.shortcutKeys)
			{
				return;
			}
			BattleStage stageAs = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
			IBattleGameInfo battleGameInfo = (stageAs != null) ? stageAs.battleInfo : null;
			if (battleGameInfo == null)
			{
				return;
			}
			if (BattleType.isTutorial(battleGameInfo.battleType))
			{
				return;
			}
			if (Input.GetKeyDown(KeyCode.Return) && HttpConstants.Current.battle.chatEnable && string.IsNullOrEmpty(UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup)))
			{
				UnitySingleton<UIManager>.instance.Show("Battle/InGameChat", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0f, false, null);
			}
			if (Input.GetKeyDown(KeyCode.A))
			{
				this.CheckAndShowPile(PileType.Draw);
			}
			else if (Input.GetKeyDown(KeyCode.S))
			{
				this.CheckAndShowPile(PileType.Discard);
			}
			else if (Input.GetKeyDown(KeyCode.X))
			{
				this.CheckAndShowPile(PileType.Banish);
			}
			else if (Input.GetKeyDown(KeyCode.E))
			{
				if (string.IsNullOrEmpty(UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup)) && (ulong)this.battleState.TurnPlayerIndex == (ulong)((long)this.mainViewTeam))
				{
					this.EndTurnClick();
				}
			}
			else if (Input.GetKeyDown(KeyCode.H))
			{
				if (string.IsNullOrEmpty(UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup)))
				{
					this.PostCardBattleEvent(CardBattleEventID.ShowHistory);
				}
			}
			else if (Input.GetKeyDown(KeyCode.Q))
			{
				this.CheckAndToggleKeep();
			}
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				if (string.IsNullOrEmpty(UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup)))
				{
					this.escapeIsDown = true;
					return;
				}
			}
			else if (Input.GetKeyUp(KeyCode.Escape))
			{
				if (string.IsNullOrEmpty(UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup)) && this.escapeIsDown && BattleData.instance.liveMode != LiveMode.Replay)
				{
					this.OnOptionButtonClick();
				}
				this.escapeIsDown = false;
			}
		}

		// Token: 0x060055A7 RID: 21927 RVA: 0x0009268C File Offset: 0x0009088C
		private void CheckAndToggleKeep()
		{
			BaseUIView topView = UnitySingleton<UIManager>.instance.GetTopView(LayerType.Popup);
			if (topView == null)
			{
				this.LunarTributeClick();
				return;
			}
			if (topView.viewProperty.Name != "Battle/InGameSelectCards")
			{
				return;
			}
			InGameSelectCardsPopup.ViewData viewData = topView.viewProperty.Data as InGameSelectCardsPopup.ViewData;
			if (viewData == null || viewData.type != InGameSelectCardsPopup.PopupType.Keep)
			{
				return;
			}
			this.lunarTributing = false;
			topView.Hide();
		}

		// Token: 0x060055A8 RID: 21928 RVA: 0x000926F8 File Offset: 0x000908F8
		private void CheckAndShowPile(PileType pileType)
		{
			List<PileType> list = new List<PileType>
			{
				PileType.Draw,
				PileType.Discard,
				PileType.Banish
			};
			if (!list.Contains(pileType))
			{
				return;
			}
			BaseUIView topView = UnitySingleton<UIManager>.instance.GetTopView(LayerType.Popup);
			if (topView == null)
			{
				this.ShowPile(pileType);
				return;
			}
			if (topView.viewProperty.Name != "Battle/InGamePlayerCards")
			{
				return;
			}
			InGamePlayerCardsPopup.ViewData viewData = topView.viewProperty.Data as InGamePlayerCardsPopup.ViewData;
			if (viewData == null || !list.Contains(viewData.pileType))
			{
				return;
			}
			topView.Hide();
			if (viewData.pileType != pileType)
			{
				this.ShowPile(pileType);
			}
		}

		// Token: 0x060055A9 RID: 21929 RVA: 0x00092798 File Offset: 0x00090998
		private void ShowPile(PileType pileType)
		{
			switch (pileType)
			{
			case PileType.Draw:
				this.ShowDrawPile(0);
				return;
			case PileType.Discard:
				this.ShowDiscardPile(0);
				return;
			case PileType.Banish:
				this.ShowBanishPile(0);
				return;
			default:
				return;
			}
		}

		// Token: 0x060055AA RID: 21930 RVA: 0x000927C4 File Offset: 0x000909C4
		public void OnOptionButtonClick()
		{
			this.OnShowInGameMenuPopup();
		}

		// Token: 0x060055AB RID: 21931 RVA: 0x000927CC File Offset: 0x000909CC
		private void OnShowInGameMenuPopup()
		{
			UnitySingleton<UIManager>.instance.Show("Battle/InGameMenuPopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060055AC RID: 21932 RVA: 0x000927FC File Offset: 0x000909FC
		public void OnQuitLiveViewConfirm()
		{
			string confirm_quit_live_view = I2L.confirm_quit_live_view;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, confirm_quit_live_view, false, I2L.quit_live_view, delegate(bool isConfirmed)
			{
				if (isConfirmed)
				{
					LiveViewBattleProcessor liveViewBattleProcessor = this.connection as LiveViewBattleProcessor;
					if (liveViewBattleProcessor == null)
					{
						return;
					}
					liveViewBattleProcessor.RequestCancelViewBattle();
				}
			}, true);
		}

		// Token: 0x060055AD RID: 21933 RVA: 0x00092834 File Offset: 0x00090A34
		private void InitFirstCards()
		{
			this.InitNewRound((int)this.battleState.TurnPlayerIndex);
			for (int i = 0; i < this.battleState.PlayerSecrets.Count; i++)
			{
				BattleController.<>c__DisplayClass240_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass240_0();
				CS$<>8__locals1.<>4__this = this;
				List<CardState> cardsInHand = this.battleState.PlayerSecrets[i].GetCardsInHand();
				CS$<>8__locals1.playerIndex = i;
				if (cardsInHand.Count > 0)
				{
					base.StartCoroutine(this.InitCardViews(cardsInHand, CS$<>8__locals1.playerIndex, new System.Action(CS$<>8__locals1.<InitFirstCards>g__beginInput|0)));
				}
				else
				{
					CS$<>8__locals1.<InitFirstCards>g__beginInput|0();
				}
			}
		}

		// Token: 0x060055AE RID: 21934 RVA: 0x000928C9 File Offset: 0x00090AC9
		private IEnumerator AfterInitView()
		{
			yield return new WaitForSeconds(0.2f);
			this.lunarTributeButton.SafeInteractable(this.battleState.Players[this.mainViewTeam].LunarTributable);
			foreach (PlayerState playerState in this.battleState.Players)
			{
				this.PlayerState_OnCardsInHandSizeUpdate(playerState.CardsInHandSize, playerState);
				this.PlayerState_OnDrawPileSizeUpdate(playerState.DrawPileSize, playerState);
				this.PlayerState_OnSecretDiscardPileSizeUpdate(playerState);
				this.PlayerState_DiscardPile_OnPush(playerState);
				this.PlayerState_BanishPile_OnPush(playerState);
				foreach (FighterState fighterState in playerState.Fighters)
				{
					if (fighterState.secretState != null)
					{
						this.FighterState_OnMaxHpUpdate(fighterState.MaxHp, fighterState.MaxHp, fighterState);
						this.FighterState_OnHpUpdate(fighterState);
						this.FighterState_OnShieldUpdate(fighterState);
						this.FighterState_OnDisabledUpdate(fighterState);
					}
				}
			}
			this.RefreshLunartributeButton();
			this.funnyController.OnEmptyPendingActions();
			yield break;
		}

		// Token: 0x060055AF RID: 21935 RVA: 0x000928D8 File Offset: 0x00090AD8
		public void CreateFighterView(FighterState fighterState, Action<FighterFigure> onComplete = null, bool walk = false)
		{
			if (fighterState.ChimeraInfo.IsSome && fighterState.ChimeraInfo.ValueOrDefault.Wave != this.battleState.ChimeraWaveNumber)
			{
				if (onComplete != null)
				{
					onComplete(null);
				}
				return;
			}
			if (!fighterState.IsAlive)
			{
				if (onComplete != null)
				{
					onComplete(null);
				}
				return;
			}
			this.BuildFighter(fighterState, onComplete, walk);
		}

		// Token: 0x060055B0 RID: 21936 RVA: 0x00092938 File Offset: 0x00090B38
		private void BuildFighter(FighterState fighterState0, Action<FighterFigure> onComplete, bool walk = false)
		{
			BattleController.<>c__DisplayClass243_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass243_0();
			CS$<>8__locals1.fighterState0 = fighterState0;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.walk = walk;
			CS$<>8__locals1.onComplete = onComplete;
			CS$<>8__locals1.fighterInfo = new RustFighterInfo(CS$<>8__locals1.fighterState0);
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Battle/Fighter"));
			CS$<>8__locals1.fighterFigure = gameObject.GetComponent<FighterFigure>();
			List<FighterFigure> list = (from x in this.fighterViews
			where x.fighterId != CS$<>8__locals1.fighterState0.FighterId && x.fighterInfo.teamIndex == CS$<>8__locals1.fighterInfo.teamIndex && x.fighterInfo.position == CS$<>8__locals1.fighterInfo.position
			select x).ToList<FighterFigure>();
			if (list.Count > 0)
			{
				if (CS$<>8__locals1.fighterInfo.alive)
				{
					list.ForEach(delegate(FighterFigure x)
					{
						x.SafeActive(false);
					});
				}
				else
				{
					CS$<>8__locals1.fighterFigure.SafeActive(false);
				}
			}
			if (CS$<>8__locals1.fighterState0.Info.IsAxie())
			{
				ValueTuple<AxieType, long, string> valueTuple = CS$<>8__locals1.fighterState0.Info.Id.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				UserAxieAccessoryData userAxieAccessoryData = Locators.DataSystem.Get<UserAxieAccessoryData>(null);
				AxieAccessory axieAccessory = HttpConstants.Current.accessory.showAtBattleGround ? userAxieAccessoryData.Get(item2, item) : null;
				Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(CS$<>8__locals1.fighterFigure.figure.spine, CS$<>8__locals1.fighterInfo.packedId, CS$<>8__locals1.fighterState0.Info.Genes, (axieAccessory != null) ? axieAccessory.Meta : null, delegate(string id, Axie2dBuilderResult asset)
				{
					base.<BuildFighter>g__onRendered|2();
				}, false, "", false);
				return;
			}
			if (CS$<>8__locals1.fighterState0.Info.IsChimera())
			{
				CS$<>8__locals1.fighterFigure.gameObject.AddComponent<ChimeraFigureTag>();
				SafeBoneFollowerGraphic safeBone = CS$<>8__locals1.fighterFigure.GetComponentInChildren<SafeBoneFollowerGraphic>();
				string chimeraId = Chimera2dSpineFetcher.GetChimeraId(CS$<>8__locals1.fighterInfo.packedId);
				ChimeraInfos chimeraInfos = Locators.DataSystem.Get<ChimeraInfos>(null);
				ChimeraInfo info = chimeraInfos.Get(chimeraId);
				SkeletonGraphic spine = CS$<>8__locals1.fighterFigure.figure.spine;
				Chimera2dSpineFetcher.RenderAsync(spine, CS$<>8__locals1.fighterInfo.packedId, delegate(string id, SkeletonAsset asset)
				{
					spine.AnimationState.SetAnimation(0, "action/idle/normal", true);
					if (info != null)
					{
						if (info.scale > 0f)
						{
							Vector3 localScale = spine.transform.localScale;
							spine.transform.localScale = localScale * info.scale;
						}
						if (safeBone != null && info.hpBarOffset.IsOk())
						{
							string[] array = info.hpBarOffset.Split(":", StringSplitOptions.None);
							if (array.Length == 2)
							{
								string boneName = array[0].Trim();
								string text = array[1].Trim();
								if (text.IsOk())
								{
									array = text.Split(",", StringSplitOptions.None);
									if (array.Length >= 2)
									{
										int num = 0;
										int num2 = 0;
										int.TryParse(array[0].Trim(), out num);
										int.TryParse(array[1].Trim(), out num2);
										safeBone.SetBoneOffset(boneName, (float)num, (float)num2);
									}
								}
							}
						}
					}
					CS$<>8__locals1.<BuildFighter>g__onRendered|2();
				});
				return;
			}
			Summoner2dFetcher.RenderAsync(CS$<>8__locals1.fighterFigure.figure.spine, CS$<>8__locals1.fighterState0.Info.FighterCode, delegate(string id, SkeletonAsset asset)
			{
				base.<BuildFighter>g__onRendered|2();
			}, false);
		}

		// Token: 0x060055B1 RID: 21937 RVA: 0x00092BB8 File Offset: 0x00090DB8
		public void SummonFighter(uint fighterIndex, Action<FighterFigure> callback)
		{
			FighterState fighterState = this.battleState.Fighters[(int)fighterIndex];
			this.battleState.ApplyDataToFighters(null);
			bool isPlaying = BattleTutorialManager.isPlaying;
			this.CreateFighterView(fighterState, delegate(FighterFigure figure)
			{
				figure.fighterEffect.PlayBuff("summon_on_cast", null);
				Action<FighterFigure> callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2(figure);
			}, isPlaying);
		}

		// Token: 0x060055B2 RID: 21938 RVA: 0x00092C0C File Offset: 0x00090E0C
		public void SwapFighter(int fighterIndex, int dstPosition)
		{
			FighterState fighterState = this.battleState.Fighters[fighterIndex];
			RustFighterInfo rustFighterInfo = new RustFighterInfo(fighterState);
			int position = rustFighterInfo.position;
			int teamIndex = rustFighterInfo.teamIndex;
			FighterFigure fighterView = this.GetFighterView(fighterState.FighterId);
			FighterFigure fighterFigure = this.fighterViews.FirstOrDefault((FighterFigure e) => e.fighterInfo.teamIndex == teamIndex && e.fighterInfo.position == dstPosition);
			if (fighterFigure != null)
			{
				int fighterIndex2 = fighterFigure.fighterInfo.state.FighterIndex;
				RustFighterInfo initialState = new RustFighterInfo(this.battleState.Fighters[fighterIndex2]);
				SpawnPoint spawnPoint = this.battleSpawnPoints.FindSpawnPoint(teamIndex, position);
				Vector3 position2 = spawnPoint.transform.position;
				fighterFigure.transform.position = new Vector3(position2.x, position2.y, 0f);
				fighterFigure.ConstructFighter(spawnPoint.gameObject, initialState);
			}
			SpawnPoint spawnPoint2 = this.battleSpawnPoints.FindSpawnPoint(teamIndex, dstPosition);
			Vector3 position3 = spawnPoint2.transform.position;
			fighterView.transform.position = new Vector3(position3.x, position3.y, 0f);
			fighterView.ConstructFighter(spawnPoint2.gameObject, rustFighterInfo);
		}

		// Token: 0x060055B3 RID: 21939 RVA: 0x00092D60 File Offset: 0x00090F60
		public SpawnPoint GetSpawnPoint(int fighterIndex, int position)
		{
			RustFighterInfo rustFighterInfo = new RustFighterInfo(this.battleState.Fighters[fighterIndex]);
			return this.battleSpawnPoints.FindSpawnPoint(rustFighterInfo.teamIndex, position);
		}

		// Token: 0x060055B4 RID: 21940 RVA: 0x00092D98 File Offset: 0x00090F98
		private void SortFighterViews()
		{
			BattleStage stageAs = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
			IBattleGameInfo battleGameInfo = (stageAs != null) ? stageAs.battleInfo : null;
			bool flag = battleGameInfo != null && BattleType.isTutorial(battleGameInfo.battleType);
			this.sortedFighterViews.Clear();
			this.sortedFighterViews.AddRange(this.fighterViews);
			this.sortedFighterViews.Sort((FighterFigure f1, FighterFigure f2) => f2.transform.position.y.CompareTo(f1.transform.position.y));
			if (!flag)
			{
				for (int i = 0; i < this.sortedFighterViews.Count; i++)
				{
					this.sortedFighterViews[i].SetSortingOrder(i);
				}
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (FighterFigure fighterFigure in this.sortedFighterViews)
			{
				if (fighterFigure.fighterInfo.teamIndex == this.mainViewTeam)
				{
					fighterFigure.transform.SetSiblingIndex(num++);
				}
				else
				{
					fighterFigure.transform.SetSiblingIndex(num2++);
				}
			}
			Canvas canvas = this.fightersParents[this.mainViewTeam];
			Canvas canvas2 = this.fightersParents[1 - this.mainViewTeam];
			bool flag2 = (ulong)this.battleState.TurnPlayerIndex == (ulong)((long)this.mainViewTeam);
			canvas2.sortingOrder = (flag2 ? 0 : 1);
			canvas.sortingOrder = (flag2 ? 1 : 0);
		}

		// Token: 0x060055B5 RID: 21941 RVA: 0x00092F10 File Offset: 0x00091110
		public void QuitToHome(float delay, bool waitForAllActions)
		{
			BattleController.<>c__DisplayClass249_0 CS$<>8__locals1 = new BattleController.<>c__DisplayClass249_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.delay = delay;
			if (this.quitting)
			{
				return;
			}
			this.quitting = true;
			UnitySingleton<UIManager>.instance.ShowLoading("quiting", -1f, null);
			if (!waitForAllActions)
			{
				this.connection.pendingActions.Clear();
			}
			base.StartCoroutine(CS$<>8__locals1.<QuitToHome>g__wait|2());
		}

		// Token: 0x060055B6 RID: 21942 RVA: 0x00092F78 File Offset: 0x00091178
		[Button]
		public void ShowStickerList()
		{
			UnitySingleton<UIManager>.instance.Show("StickerList", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0f, false, null);
		}

		// Token: 0x060055B7 RID: 21943 RVA: 0x00092FA5 File Offset: 0x000911A5
		public void ShowClock(ActionMessage actionMessage)
		{
			if (!this.battleState.PveNodeId.IsSome)
			{
				this.clockView.Restart(actionMessage.GetTimeToTurnEnd(), this.battleState.gameMode.alertBelow);
			}
		}

		// Token: 0x060055B8 RID: 21944 RVA: 0x00092FDA File Offset: 0x000911DA
		public void ShowClock(Origin.State.Action action)
		{
			if (!this.battleState.PveNodeId.IsSome)
			{
				this.clockView.Restart(action.ActionMessage.GetTimeToTurnEnd(), this.battleState.gameMode.alertBelow);
			}
		}

		// Token: 0x060055B9 RID: 21945 RVA: 0x00093014 File Offset: 0x00091214
		public void EndTurnClick()
		{
			this.connection.RequestEndTurn();
		}

		// Token: 0x060055BA RID: 21946 RVA: 0x00093024 File Offset: 0x00091224
		public void ShowDiscardPile(int viewIndex)
		{
			bool flag = viewIndex == 0;
			if (!flag && BattleData.instance.liveMode == LiveMode.Live)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("Battle/InGamePlayerCards", LayerType.Popup, ViewTransitionType.Active, null, new InGamePlayerCardsPopup.ViewData
			{
				pileType = PileType.Discard,
				battleState = this.battleState,
				isYour = flag
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060055BB RID: 21947 RVA: 0x00093084 File Offset: 0x00091284
		public void ShowBanishPile(int viewIndex)
		{
			bool flag = viewIndex == 0;
			if (!flag && BattleData.instance.liveMode == LiveMode.Live)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("Battle/InGamePlayerCards", LayerType.Popup, ViewTransitionType.Active, null, new InGamePlayerCardsPopup.ViewData
			{
				pileType = PileType.Banish,
				battleState = this.battleState,
				isYour = flag
			}, LayerQueueType.Normal, "", 0.8f, false, null);
			SignalHub.Emit<BanishPileSignal>(new BanishPileSignal
			{
				isPVE = this.battleState.PveNodeId.IsSome
			});
		}

		// Token: 0x060055BC RID: 21948 RVA: 0x00093104 File Offset: 0x00091304
		public void ShowDrawPile(int viewIndex)
		{
			bool flag = viewIndex == 0;
			if (!flag && BattleData.instance.liveMode == LiveMode.Live)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("Battle/InGamePlayerCards", LayerType.Popup, ViewTransitionType.Active, null, new InGamePlayerCardsPopup.ViewData
			{
				pileType = PileType.Draw,
				battleState = this.battleState,
				isYour = flag
			}, LayerQueueType.Normal, "", 0.8f, false, null);
			SignalHub.Emit<DrawPileSignal>(new DrawPileSignal
			{
				isPVE = this.battleState.PveNodeId.IsSome
			});
		}

		// Token: 0x060055BD RID: 21949 RVA: 0x00093184 File Offset: 0x00091384
		public void ShowHandPile(int viewIndex)
		{
			bool flag = viewIndex == 0;
			if (!flag && BattleData.instance.liveMode == LiveMode.Live)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("Battle/InGamePlayerCards", LayerType.Popup, ViewTransitionType.Active, null, new InGamePlayerCardsPopup.ViewData
			{
				pileType = PileType.Hand,
				battleState = this.battleState,
				isYour = flag
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060055BF RID: 21951 RVA: 0x0009324F File Offset: 0x0009144F
		bool IBaseLauncher.get_enabled()
		{
			return base.enabled;
		}

		// Token: 0x060055C0 RID: 21952 RVA: 0x00093257 File Offset: 0x00091457
		void IBaseLauncher.set_enabled(bool value)
		{
			base.enabled = value;
		}

		// Token: 0x060055C1 RID: 21953 RVA: 0x00093260 File Offset: 0x00091460
		string IBaseLauncher.get_name()
		{
			return base.name;
		}

		// Token: 0x0600560E RID: 22030 RVA: 0x00093C54 File Offset: 0x00091E54
		[CompilerGenerated]
		internal static bool <PrepareNextAction>g__PreprocessAndCheck|142_0(Origin.State.Action.Attack attack, Origin.State.Action act)
		{
			attack.ActionIndex = act.ActionIndex;
			attack.MessageIndex = act.MessageIndex;
			attack.ActionMessage = act.ActionMessage;
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(attack.cardUniqueId);
			if (battleCardInfo != null)
			{
				CardInfo master = battleCardInfo.master;
				return master != null && master.abilityType == AbilityType.AttackMelee;
			}
			Debug.LogError("Not found card in dictionary: " + attack.cardUniqueId + "\n\n" + JsonConvert.SerializeObject(attack));
			return false;
		}

		// Token: 0x040017DF RID: 6111
		private bool changingWave;

		// Token: 0x040017E1 RID: 6113
		private bool liveViewGotLogs;

		// Token: 0x040017E3 RID: 6115
		public BattleState battleState;

		// Token: 0x040017E4 RID: 6116
		public BattleGameInfo gameInfo;

		// Token: 0x040017E5 RID: 6117
		public PvEBattleStage.NodeData pveNode;

		// Token: 0x040017E6 RID: 6118
		public ActionProcessor actionProcessor;

		// Token: 0x040017E7 RID: 6119
		public bool initialized;

		// Token: 0x040017E8 RID: 6120
		private bool isGameOver;

		// Token: 0x040017E9 RID: 6121
		private readonly ActionSlower actionSlower = new ActionSlower();

		// Token: 0x040017EA RID: 6122
		private BattleStage _battleStage;

		// Token: 0x040017EB RID: 6123
		public GameObject freeLunartribute;

		// Token: 0x040017EC RID: 6124
		private bool lunarTributing;

		// Token: 0x040017ED RID: 6125
		private BattleController.SelectFightersInfo selectFighters = new BattleController.SelectFightersInfo();

		// Token: 0x040017EE RID: 6126
		private InGameSelectFightersPopup selectFightersPopup;

		// Token: 0x040017EF RID: 6127
		private BattleController.SelectPositionInfo selectPosition = new BattleController.SelectPositionInfo();

		// Token: 0x040017F0 RID: 6128
		private FighterFigure targetingFighter;

		// Token: 0x040017F1 RID: 6129
		private System.Action onRequestCastCard;

		// Token: 0x040017F2 RID: 6130
		private readonly List<Origin.State.Action> preparedActions = new List<Origin.State.Action>();

		// Token: 0x040017F3 RID: 6131
		private Riddler _riddler;

		// Token: 0x040017F4 RID: 6132
		public TargetPointer targetPointer;

		// Token: 0x040017F5 RID: 6133
		private bool lastSingleTargetAxie;

		// Token: 0x040017F6 RID: 6134
		private bool lastTargetPosition;

		// Token: 0x040017F7 RID: 6135
		private BattleController.SelectCardsInfo selectCards = new BattleController.SelectCardsInfo();

		// Token: 0x040017F8 RID: 6136
		public RectTransform castingCardSlot;

		// Token: 0x040017F9 RID: 6137
		public RectTransform centerCardSlot;

		// Token: 0x040017FA RID: 6138
		public List<BattlePlayerInfo> playerInfosNormal;

		// Token: 0x040017FB RID: 6139
		public List<BattlePlayerInfo> playerInfosWatch;

		// Token: 0x040017FC RID: 6140
		public BattleReplayLayer replayLayer;

		// Token: 0x040017FD RID: 6141
		public ITurnIndicator topTurnIndicator;

		// Token: 0x040017FE RID: 6142
		public ITurnIndicator centerTurnIndicator;

		// Token: 0x040017FF RID: 6143
		public ClockView clockView;

		// Token: 0x04001800 RID: 6144
		public Image bgBloodMoon;

		// Token: 0x04001801 RID: 6145
		public TextMeshProUGUI tmpWaveNumber;

		// Token: 0x04001802 RID: 6146
		public RectTransform navigationBar;

		// Token: 0x04001803 RID: 6147
		public Button optionButton;

		// Token: 0x04001804 RID: 6148
		public Button lunarTributeButton;

		// Token: 0x04001805 RID: 6149
		public Button[] chatButtons;

		// Token: 0x04001806 RID: 6150
		public Button[] historyButtons;

		// Token: 0x04001807 RID: 6151
		public TutorialTipView tutorialTipView;

		// Token: 0x04001808 RID: 6152
		public AutoEndturnController autoEndturnController;

		// Token: 0x04001809 RID: 6153
		public List<FighterFigure> fighterViews = new List<FighterFigure>();

		// Token: 0x0400180A RID: 6154
		public GameObject normalUI;

		// Token: 0x0400180B RID: 6155
		public GameObject watchUI;

		// Token: 0x0400180C RID: 6156
		private List<FighterFigure> sortedFighterViews = new List<FighterFigure>();

		// Token: 0x0400180D RID: 6157
		private ParallaxV3 parallaxV3;

		// Token: 0x0400180E RID: 6158
		private BattleSpawnPoints battleSpawnPoints;

		// Token: 0x0400180F RID: 6159
		private List<Canvas> fightersParents;

		// Token: 0x04001810 RID: 6160
		public BattleVfxController vfxController;

		// Token: 0x04001811 RID: 6161
		private BattleFunnyController funnyController;

		// Token: 0x04001812 RID: 6162
		private readonly HashSet<BaseUIView> confirmPopups = new HashSet<BaseUIView>();

		// Token: 0x04001813 RID: 6163
		private bool escapeIsDown;

		// Token: 0x04001814 RID: 6164
		private int waitingCount;

		// Token: 0x04001815 RID: 6165
		private bool quitting;

		// Token: 0x02000697 RID: 1687
		public class SelectFightersInfo
		{
			// Token: 0x06005612 RID: 22034 RVA: 0x00093D0E File Offset: 0x00091F0E
			public SelectFightersInfo()
			{
				this.fighters = new List<FighterState>();
			}

			// Token: 0x04001816 RID: 6166
			public List<FighterState> fighters = new List<FighterState>();

			// Token: 0x04001817 RID: 6167
			public CardState card;

			// Token: 0x04001818 RID: 6168
			public BattleCardInfo cardInfo;

			// Token: 0x04001819 RID: 6169
			public uint number;

			// Token: 0x0400181A RID: 6170
			public bool selecting;
		}

		// Token: 0x02000698 RID: 1688
		public class SelectCardsInfo
		{
			// Token: 0x0400181B RID: 6171
			public CardState card;

			// Token: 0x0400181C RID: 6172
			public BattleCardInfo cardInfo;

			// Token: 0x0400181D RID: 6173
			public List<CardState> cards = new List<CardState>();

			// Token: 0x0400181E RID: 6174
			public uint maxNumber;

			// Token: 0x0400181F RID: 6175
			public uint minNumber;

			// Token: 0x04001820 RID: 6176
			public bool selecting;
		}

		// Token: 0x02000699 RID: 1689
		public class SelectPositionInfo
		{
			// Token: 0x04001821 RID: 6177
			public CardState card;

			// Token: 0x04001822 RID: 6178
			public BattleCardInfo cardInfo;

			// Token: 0x04001823 RID: 6179
			public List<int> positions = new List<int>();

			// Token: 0x04001824 RID: 6180
			public bool selecting;
		}
	}
}
