using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Axie.Toast.Core;
using Axie.Toast.Origin;
using AxieCore.Singleton;
using EasyButtons;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Origin.State;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000689 RID: 1673
	public class LiveBattleProcessor : BattleProcessor
	{
		// Token: 0x0600549C RID: 21660 RVA: 0x0008B788 File Offset: 0x00089988
		protected virtual void Update()
		{
			while (BattleConnector.instance.messageQueue.Count > 0)
			{
				BinaryMessage binaryMessage = BattleConnector.instance.messageQueue.Dequeue().binaryMessage;
				if (binaryMessage.TheActionMessageVariant != null)
				{
					ActionMessage message = binaryMessage.TheActionMessageVariant.Message;
					foreach (Origin.State.Action item in message.GetActions())
					{
						this.pendingActions.Enqueue(item);
					}
					this.rawMessages.Add(message.Index, message);
					UnityAction<ActionMessage> onNewRawMessage = this.OnNewRawMessage;
					if (onNewRawMessage != null)
					{
						onNewRawMessage(message);
					}
					if (this.waitForReadyView != null)
					{
						this.waitForReadyView.Hide();
						this.waitForReadyView = null;
					}
					if (this.waitForReadyCoroutine != null)
					{
						base.StopCoroutine(this.waitForReadyCoroutine);
						this.waitForReadyCoroutine = null;
					}
				}
			}
		}

		// Token: 0x0600549D RID: 21661 RVA: 0x0008B888 File Offset: 0x00089A88
		protected virtual void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonMessage));
		}

		// Token: 0x0600549E RID: 21662 RVA: 0x0008B8AC File Offset: 0x00089AAC
		public override void InitConnection()
		{
			this.sentRequests.Clear();
			this.battleState = this.controller.battleState;
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonMessage));
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonMessage));
			this.RegisterCardBattleListener(CardBattleEventID.SendDirectMessage, delegate(object obj)
			{
				this.SendDirectMessage(obj.ToString());
			});
		}

		// Token: 0x0600549F RID: 21663 RVA: 0x0008B918 File Offset: 0x00089B18
		[Button]
		public void SendDirectMessage(string message = "hello")
		{
			RequestJson message2 = RequestJsons.DirectMessage(message, this.battleState.TurnNumber);
			BattleConnector.instance.SendRequest(message2);
		}

		// Token: 0x060054A0 RID: 21664 RVA: 0x0008B944 File Offset: 0x00089B44
		protected virtual void OnJsonMessage(IResponseJson responseJson)
		{
			RequestJson requestJson = null;
			if (this.sentRequests.ContainsKey(responseJson.requestId))
			{
				requestJson = this.sentRequests[responseJson.requestId];
			}
			int messageType = responseJson.messageType;
			if (messageType <= 26)
			{
				if (messageType != 14)
				{
					switch (messageType)
					{
					case 18:
						UnitySingleton<UIManager>.instance.Hide("Battle/ChooseRoguelikeBuff", LayerType.Panel, ViewTransitionType.None, 0f);
						break;
					case 19:
					case 20:
					case 23:
					case 25:
						break;
					case 21:
						if (responseJson.success)
						{
							this.waitForReadyCoroutine = base.StartCoroutine(this.ShowWaitForReadyAsync());
							return;
						}
						break;
					case 22:
						if (!responseJson.success)
						{
							if (requestJson != null)
							{
								int @int = JsonHelper.GetInt(requestJson.data, "card_id", 0);
								this.controller.OnInvalidMove(@int);
								return;
							}
						}
						else if (requestJson != null)
						{
							int int2 = JsonHelper.GetInt(requestJson.data, "card_id", 0);
							this.controller.OnCastedCard(int2);
							return;
						}
						break;
					case 24:
						if (responseJson.success && requestJson != null)
						{
							int int3 = JsonHelper.GetInt(requestJson.data, "card_id", 0);
							this.controller.OnCanceledCard(int3);
							return;
						}
						break;
					case 26:
						if (!responseJson.success)
						{
							this.PostCardBattleEvent(CardBattleEventID.BattleNotification, "Invalid mode");
							return;
						}
						if (requestJson != null)
						{
							JToken jtoken = requestJson.data["card_ids"];
							if (jtoken != null)
							{
								IEnumerable<uint> cardIds = jtoken.Values<uint>();
								this.controller.SaveKeptCards(cardIds);
								return;
							}
						}
						break;
					default:
						return;
					}
				}
				else if (!responseJson.success)
				{
					this.controller.QuitToHome(2f, true);
					return;
				}
			}
			else if (messageType != 29)
			{
				switch (messageType)
				{
				case 136:
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.game_canceled, true, null, true);
					this.controller.QuitToHome(2f, true);
					return;
				case 137:
					if (BattleData.instance.liveMode == LiveMode.Live)
					{
						EndBattleData data = JsonConvert.DeserializeObject<EndBattleData>(responseJson.json);
						this.ProcessResult(data);
						return;
					}
					break;
				case 138:
					break;
				case 139:
				{
					string a = responseJson.jData.SafeGetString("sender", "");
					string message = responseJson.jData.SafeGetString("data", "");
					this.PostCardBattleEvent(CardBattleEventID.ReceiveDirectMessage, new DirectMessageData
					{
						isLeft = (a == this.battleState.Players[this.battleState.myIndex].Info.UserId),
						message = message
					});
					return;
				}
				case 140:
					this.ShowNoticeLiveViewJoinOrLeft(responseJson.jData, true);
					return;
				case 141:
					this.ShowNoticeLiveViewJoinOrLeft(responseJson.jData, false);
					return;
				case 142:
					if (this.battleState.BattleInfo.BattleType == "pve")
					{
						GauntletChooseBuffData chooseBuffData = responseJson.jData.ToObject<GauntletChooseBuffData>();
						BattleStage stageAs = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
						if (stageAs != null)
						{
							PvEBattleStage pvEBattleStage = stageAs as PvEBattleStage;
							if (pvEBattleStage != null)
							{
								pvEBattleStage.ChooseBuffData = chooseBuffData;
								return;
							}
						}
					}
					break;
				default:
					return;
				}
			}
			else if (responseJson.success)
			{
				this.controller.OnYourTurnEnd();
				return;
			}
		}

		// Token: 0x060054A1 RID: 21665 RVA: 0x0008BC54 File Offset: 0x00089E54
		private void ShowNoticeLiveViewJoinOrLeft(JObject jData, bool isJoined)
		{
			if (!HttpConstants.Current.battle.enableShowNoticeLiveView)
			{
				return;
			}
			string viewerId = jData.SafeGetString("id", "");
			string viewerType = jData.SafeGetString("kind", "");
			AddressBookStateCache.GetProfile(viewerId, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = viewerId,
						name = viewerId
					};
				}
				string text = string.Empty;
				if (viewerType == "admin")
				{
					text = (isJoined ? I2L.noti_live_view_admin_join : I2L.noti_live_view_admin_leave);
				}
				else
				{
					text = (isJoined ? I2L.noti_live_view_player_join : I2L.noti_live_view_player_leave);
				}
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				ToastManager.Queue(new NotificationToast(text.Replace("{Name}", profile.name), 4f));
			});
		}

		// Token: 0x060054A2 RID: 21666 RVA: 0x0008BCC3 File Offset: 0x00089EC3
		private IEnumerator ShowWaitForReadyAsync()
		{
			if (!HttpConstants.Current.battle.showWaitReady)
			{
				yield break;
			}
			if (BattleType.isVsMachine(this.controller.gameInfo.battleType))
			{
				yield break;
			}
			int delay = HttpConstants.Current.battle.waitReadyDelay;
			yield return new WaitForSeconds((float)delay);
			if (this.rawMessages.Count > 0)
			{
				yield break;
			}
			UnitySingleton<UIManager>.instance.Show("Battle/WaitForReady", LayerType.Toast, ViewTransitionType.Active, delegate(BaseUIView v)
			{
				this.waitForReadyView = v;
			}, new WaitForReadyView.ViewData
			{
				timeout = HttpConstants.Current.battle.waitReadyTimeout - delay,
				onTimeout = delegate()
				{
					base.StartCoroutine(this.<ShowWaitForReadyAsync>g__WaitALittleBit|10_1());
				}
			}, LayerQueueType.Normal, "", 0f, false, null);
			yield break;
		}

		// Token: 0x060054A3 RID: 21667 RVA: 0x0008BCD2 File Offset: 0x00089ED2
		private void ProcessResult(EndBattleData data)
		{
			if (data == null)
			{
				return;
			}
			this.battleReward = data.data;
			if (data.data.ranked_data != null)
			{
				ProfileService.SetVstar(data.data.ranked_data.new_vstar);
			}
		}

		// Token: 0x060054A4 RID: 21668 RVA: 0x0008BD08 File Offset: 0x00089F08
		public override void Request(RequestJson request)
		{
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(request);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, request);
			}
		}

		// Token: 0x060054A5 RID: 21669 RVA: 0x0008BD38 File Offset: 0x00089F38
		public virtual void RequestBreakAfk()
		{
			if (Time.realtimeSinceStartup - this.lastSendBreakAkf < 1f)
			{
				return;
			}
			this.lastSendBreakAkf = Time.realtimeSinceStartup;
			RequestJson requestJson = RequestJsons.BreakAfk(this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054A6 RID: 21670 RVA: 0x0008BD98 File Offset: 0x00089F98
		public override void RequestSurrender()
		{
			RequestJson requestJson = RequestJsons.Surrender(this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054A7 RID: 21671 RVA: 0x0008BDD8 File Offset: 0x00089FD8
		public override void RequestGameReady()
		{
			RequestJson requestJson = RequestJsons.Ready();
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054A8 RID: 21672 RVA: 0x0008BE0C File Offset: 0x0008A00C
		public override void RequestCastCard(int cardUniqueId, int[] fighters, int[] positions)
		{
			RequestJson requestJson = RequestJsons.CastCard(cardUniqueId, this.battleState.TurnNumber, fighters, positions);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054A9 RID: 21673 RVA: 0x0008BE50 File Offset: 0x0008A050
		public override void RequestSelectCardTarget(uint cardId, uint[] cards)
		{
			RequestJson requestJson = RequestJsons.SelectCardTarget(cardId, cards, this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054AA RID: 21674 RVA: 0x0008BE94 File Offset: 0x0008A094
		public override void RequestCancelPlayCard(uint cardId)
		{
			RequestJson requestJson = RequestJsons.CancelPlayCard(cardId, this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054AB RID: 21675 RVA: 0x0008BED4 File Offset: 0x0008A0D4
		public override void RequestAnimateDone()
		{
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return;
			}
			RequestJson requestJson = RequestJsons.AnimateDone(this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054AC RID: 21676 RVA: 0x0008BF20 File Offset: 0x0008A120
		public override void RequestLunarTribute(uint[] cards)
		{
			RequestJson requestJson = RequestJsons.LunarTribute(cards, this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054AD RID: 21677 RVA: 0x0008BF60 File Offset: 0x0008A160
		public override void RequestEndTurn()
		{
			RequestJson requestJson = RequestJsons.EndTurn(this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}

		// Token: 0x060054B2 RID: 21682 RVA: 0x0008BFD8 File Offset: 0x0008A1D8
		[CompilerGenerated]
		private IEnumerator <ShowWaitForReadyAsync>g__WaitALittleBit|10_1()
		{
			yield return new WaitForSeconds(1f);
			if (this.waitForReadyView != null)
			{
				this.controller.QuitToHome(0f, false);
			}
			yield break;
		}

		// Token: 0x040017B5 RID: 6069
		protected float lastSendBreakAkf;

		// Token: 0x040017B6 RID: 6070
		protected Dictionary<long, RequestJson> sentRequests = new Dictionary<long, RequestJson>();

		// Token: 0x040017B7 RID: 6071
		protected BaseUIView waitForReadyView;

		// Token: 0x040017B8 RID: 6072
		protected Coroutine waitForReadyCoroutine;
	}
}
