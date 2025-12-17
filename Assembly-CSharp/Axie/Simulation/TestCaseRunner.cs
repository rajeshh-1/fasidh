using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using Origin.Common;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Simulation
{
	// Token: 0x0200123C RID: 4668
	public class TestCaseRunner : MonoBehaviour
	{
		// Token: 0x06008A67 RID: 35431 RVA: 0x00144B5A File Offset: 0x00142D5A
		private void Start()
		{
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x06008A68 RID: 35432 RVA: 0x00144B74 File Offset: 0x00142D74
		public IEnumerator RunCase(List<string> list1, List<string> list2, List<string> list3, bool hasRune, bool hasCharm, Action<HashSet<string>> error, Action<bool, HashSet<string>> complete)
		{
			Debug.Log(string.Concat(new string[]
			{
				"[sim] rune cases: ",
				string.Join(", ", list1),
				"\n",
				string.Join(", ", list2),
				"\n",
				string.Join(", ", list3)
			}));
			this.startTime = Time.realtimeSinceStartup;
			this.onError = error;
			this.onCompleted = complete;
			this.sentRequests.Clear();
			this.playedAbilities.Clear();
			this.success = true;
			base.StopCoroutine("UpdateAsync");
			base.StartCoroutine("UpdateAsync");
			bool done = false;
			TeamData teamData = null;
			System.Action <>9__2;
			TestCaseRunner.createFakeTeam(list1, list2, list3, delegate(TeamData t)
			{
				teamData = t;
				if (hasRune & hasCharm)
				{
					System.Action onComplete;
					if ((onComplete = <>9__2) == null)
					{
						onComplete = (<>9__2 = delegate()
						{
							done = true;
						});
					}
					TestCaseRunner.addRunesCharms(t, onComplete);
					return;
				}
				done = true;
			});
			yield return new WaitUntil(() => done);
			if (teamData == null)
			{
				Debug.Log("[sim] stopped");
				yield break;
			}
			ClientData.CommonData.CurrentTeam = teamData.id;
			yield return TestCaseRunner.QueueBattle();
			yield break;
		}

		// Token: 0x06008A69 RID: 35433 RVA: 0x00144BC3 File Offset: 0x00142DC3
		private static IEnumerator QueueBattle()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			bool waitForIdle = false;
			while (!waitForIdle)
			{
				GameServerAPI.Dispatch(FluxActions.GetMyState(), delegate(FluxAction action)
				{
					if (action.error == null)
					{
						RemoteStateData remoteStateData = JsonConvert.DeserializeObject<RemoteStateData>(action.response);
						if (remoteStateData != null && remoteStateData.state == "idle")
						{
							waitForIdle = true;
						}
					}
				});
				yield return wait;
			}
			RemoteStateData state = null;
			bool waitForQueued = false;
			bool queueSuccess = false;
			while (!waitForQueued)
			{
				while (!queueSuccess)
				{
					GameServerAPI.Dispatch(FluxActions.QueuePvE(1, 1, ClientData.CommonData.CurrentTeam), delegate(FluxAction action1)
					{
						if (action1.error == null)
						{
							queueSuccess = true;
						}
					});
					yield return new WaitForSeconds(2f);
				}
				GameServerAPI.Dispatch(FluxActions.GetMyState(), delegate(FluxAction action2)
				{
					if (action2.error == null)
					{
						state = JsonConvert.DeserializeObject<RemoteStateData>(action2.response);
						if (state != null)
						{
							if (state.state == "queued")
							{
								waitForQueued = true;
								return;
							}
							if (state.state == "idle")
							{
								queueSuccess = false;
							}
						}
					}
				});
				yield return new WaitForSeconds(2f);
			}
			BattleConnector connector = BattleConnector.instance;
			connector.url = state.data.connection;
			connector.SetOfflineMode(false);
			connector.Connect();
			yield return new WaitUntil(() => connector.IsConnected());
			RequestJson message = RequestJsons.StartPvE();
			connector.SendRequest(message);
			yield break;
		}

		// Token: 0x06008A6A RID: 35434 RVA: 0x00144BCC File Offset: 0x00142DCC
		private void OnJsonResponseEvent(IResponseJson res)
		{
			if (this.sentRequests.ContainsKey(res.requestId))
			{
				this.sentRequests[res.requestId].responed = true;
			}
			int messageType = res.messageType;
			if (messageType != 12)
			{
				if (messageType != 22)
				{
					if (messageType == 135)
					{
						BattleConnector.instance.SendRequest(RequestJsons.GetBattleState());
						return;
					}
					if (!res.success)
					{
						Debug.LogError("[sim] Fail to send message: " + res.messageName);
					}
				}
				else if (!res.success)
				{
					this.SendEndTurn();
					return;
				}
				return;
			}
			if (res.success)
			{
				BattleGameInfo battleGameInfo = BattleGameInfo.FromJObject(res.jData);
				this.battleState = battleGameInfo.battleState;
				RequestJson requestJson = RequestJsons.Ready();
				RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
				this.sentRequests.Add(requestingJson.id, new TestCaseRunner.Request
				{
					request = requestJson,
					responed = false
				});
				return;
			}
			Debug.LogError("[sim] Fail to get_battle_state");
		}

		// Token: 0x06008A6B RID: 35435 RVA: 0x00144CC3 File Offset: 0x00142EC3
		private IEnumerator UpdateAsync()
		{
			for (;;)
			{
				yield return null;
				if (this.battleState != null)
				{
					this.SlowUpdate();
					if (this.battleState.Winner.IsSome)
					{
						break;
					}
				}
			}
			float num = Time.realtimeSinceStartup - this.startTime;
			Debug.Log(string.Format("[sim] Game over! in {0}s, played {1} cards, result {2}", num, this.playedAbilities.Count, this.success));
			BattleConnector.instance.Disconnect(true);
			this.battleState = null;
			Action<bool, HashSet<string>> action = this.onCompleted;
			if (action != null)
			{
				action(this.success, this.playedAbilities);
			}
			yield break;
		}

		// Token: 0x06008A6C RID: 35436 RVA: 0x00144CD4 File Offset: 0x00142ED4
		private void SlowUpdate()
		{
			if (this.battleState == null)
			{
				return;
			}
			while (BattleConnector.instance.messageQueue.Count > 0)
			{
				BinaryMessage binaryMessage = BattleConnector.instance.messageQueue.Dequeue().binaryMessage;
				if (binaryMessage.TheActionMessageVariant != null)
				{
					ActionMessage message = binaryMessage.TheActionMessageVariant.Message;
					foreach (Origin.State.Action action in message.GetActions())
					{
						try
						{
							ActionProcessor.ReplayAction(this.battleState, action, 0);
						}
						catch (Exception exception)
						{
							this.success = false;
							Action<HashSet<string>> action2 = this.onError;
							if (action2 != null)
							{
								action2(this.playedAbilities);
							}
							Debug.LogException(exception);
						}
						if (action.CardPlayVariant != null)
						{
							Origin.State.Action.CardPlay cardPlayVariant = action.CardPlayVariant;
							CardState card = this.battleState.GetCard(cardPlayVariant.CardId);
							if (card != null)
							{
								this.playedAbilities.Add(card.abilityId);
							}
							else
							{
								Debug.LogError(string.Format("[sim] null card: {0}", cardPlayVariant.CardId));
							}
						}
					}
					this.ApplyCardPlayHints(message.CardPlayHints);
				}
			}
			if (this.battleState.Winner.IsSome)
			{
				return;
			}
			bool flag = this.sentRequests.Any((KeyValuePair<long, TestCaseRunner.Request> x) => !x.Value.responed);
			if (this.battleState.TurnPlayerIndex == 0U && !flag)
			{
				PlayerState player = this.battleState.Players[0];
				List<CardState> source = (from x in this.battleState.PlayerSecrets[0].GetCardsInHand()
				where x.Info.Source.TheAxiePartVariant != null
				where x.energy <= (int)player.Energy
				select x).ToList<CardState>();
				CardState cardState = source.FirstOrDefault((CardState x) => !this.playedAbilities.Contains(x.abilityId)) ?? source.FirstOrDefault<CardState>();
				if (cardState != null)
				{
					int[] fighters = new int[0];
					int[] positions = new int[0];
					if (cardState.hint != null)
					{
						if (cardState.hint.NumOptions.IsSome && cardState.hint.NumOptions.ValueOrDefault > 0U)
						{
							fighters = new int[]
							{
								(int)cardState.hint.TargetCandidates[0]
							};
						}
						if (cardState.hint.NumPositions.IsSome && cardState.hint.NumPositions.ValueOrDefault > 0U && cardState.hint.PositionCandidates.Count > 0)
						{
							positions = new int[]
							{
								(int)cardState.hint.PositionCandidates[0]
							};
						}
					}
					Debug.LogError("need animate done message");
					RequestJson requestJson = RequestJsons.CastCard((int)cardState.uniqueId, this.battleState.TurnNumber, fighters, positions);
					RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
					this.sentRequests.Add(requestingJson.id, new TestCaseRunner.Request
					{
						request = requestJson,
						responed = false
					});
					return;
				}
				this.SendEndTurn();
			}
		}

		// Token: 0x06008A6D RID: 35437 RVA: 0x00145024 File Offset: 0x00143224
		private void SendEndTurn()
		{
			RequestJson requestJson = RequestJsons.EndTurn(this.battleState.TurnNumber);
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			this.sentRequests.Add(requestingJson.id, new TestCaseRunner.Request
			{
				request = requestJson,
				responed = false
			});
		}

		// Token: 0x06008A6E RID: 35438 RVA: 0x00145074 File Offset: 0x00143274
		private void ApplyCardPlayHints(IList<CardPlayHint> cardPlayHints)
		{
			using (List<CardState>.Enumerator enumerator = this.battleState.AllCards().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CardState cardState = enumerator.Current;
					CardPlayHint hint = cardPlayHints.FirstOrDefault((CardPlayHint h) => h.CardId == cardState.uniqueId);
					cardState.SetHint(hint);
				}
			}
		}

		// Token: 0x06008A6F RID: 35439 RVA: 0x001450F0 File Offset: 0x001432F0
		private static void addRunesCharms(TeamData teamData, System.Action onComplete)
		{
			SeasonInfo season = UnitySingleton<SeasonService>.instance.GetCurrentSeason() ?? UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			RuneInfos collection = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			CharmInfos collection2 = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			List<PartType> ts = new List<PartType>(GameDefines.AxieParts);
			int done = 0;
			using (List<TeamMemberData>.Enumerator enumerator = teamData.fighters.GetEnumerator())
			{
				Action<FluxAction> <>9__2;
				while (enumerator.MoveNext())
				{
					TeamMemberData fighter = enumerator.Current;
					List<RuneInfo> list = new List<RuneInfo>(collection);
					List<CharmInfo> list2 = new List<CharmInfo>(collection2);
					list.RemoveAll((RuneInfo x) => x.seasonId != season.id || (x.@class != AxieClass.None && x.@class != fighter.@class));
					list2.RemoveAll((CharmInfo x) => x.seasonId != season.id || (x.@class != AxieClass.None && x.@class != fighter.@class));
					List<string> list3 = new List<string>();
					if (list.Count > 0)
					{
						list3.Add(list[UnityEngine.Random.Range(0, list.Count)].itemId);
					}
					AxieConfig config = new AxieConfig(fighter)
					{
						userID = GameServerAPI.LoginState.userID,
						axieType = AxieType.starter,
						id = fighter.id,
						runes = list3,
						charmPoints = new Dictionary<PartType, CharmPoint>()
					};
					if (list2.Count > 0)
					{
						ts.Shuffle<PartType>();
					}
					FluxAction action2 = FluxActions.UpsertAxieConfig(fighter.PackedId, config);
					Action<FluxAction> callback;
					if ((callback = <>9__2) == null)
					{
						callback = (<>9__2 = delegate(FluxAction action)
						{
							int done = done;
							done++;
							if (done >= 3)
							{
								System.Action onComplete2 = onComplete;
								if (onComplete2 == null)
								{
									return;
								}
								onComplete2();
							}
						});
					}
					GameServerAPI.Dispatch(action2, callback);
				}
			}
		}

		// Token: 0x06008A70 RID: 35440 RVA: 0x000072EE File Offset: 0x000054EE
		private static void createFakeTeam(IEnumerable<string> abilityIds1, IEnumerable<string> abilityIds2, IEnumerable<string> abilityIds3, Action<TeamData> onComplete)
		{
		}

		// Token: 0x04004180 RID: 16768
		private BattleState battleState;

		// Token: 0x04004181 RID: 16769
		private readonly Dictionary<long, TestCaseRunner.Request> sentRequests = new Dictionary<long, TestCaseRunner.Request>();

		// Token: 0x04004182 RID: 16770
		private readonly HashSet<string> playedAbilities = new HashSet<string>();

		// Token: 0x04004183 RID: 16771
		private Action<HashSet<string>> onError;

		// Token: 0x04004184 RID: 16772
		private Action<bool, HashSet<string>> onCompleted;

		// Token: 0x04004185 RID: 16773
		private bool success;

		// Token: 0x04004186 RID: 16774
		private float startTime;

		// Token: 0x0200123D RID: 4669
		private class Request
		{
			// Token: 0x04004187 RID: 16775
			public RequestJson request;

			// Token: 0x04004188 RID: 16776
			public bool responed;
		}
	}
}
