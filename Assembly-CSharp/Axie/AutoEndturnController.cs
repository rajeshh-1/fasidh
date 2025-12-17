using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EasyButtons;
using Origin.State;
using Steit.State.Event;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000693 RID: 1683
	public class AutoEndturnController : MonoBehaviour
	{
		// Token: 0x060054E3 RID: 21731 RVA: 0x0008C7F4 File Offset: 0x0008A9F4
		public void OnReady(BattleController con)
		{
			this.controller = con;
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return;
			}
			BattleProcessor connection = this.connection;
			connection.OnNewRawMessage = (UnityAction<ActionMessage>)Delegate.Combine(connection.OnNewRawMessage, new UnityAction<ActionMessage>(this.OnNewRawMessage));
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonMessage));
			ActionProcessor.OnFinishActionAny += this.OnActionFinish;
			BattleState.OnTurnPlayerIndexUpdate += delegate(object _, FieldUpdateEventArgs<uint, BattleState> e)
			{
				if (e.NewValue != e.OldValue)
				{
					DelayRunner.RunNextFrame(new System.Action(this.OnTurnChange));
				}
			};
			if (this.connection.rawMessages.Count > 0)
			{
				this.OnNewRawMessage(this.connection.rawMessages.LastOrDefault<KeyValuePair<uint, ActionMessage>>().Value);
			}
			base.StartCoroutine(this.OnUpdate());
		}

		// Token: 0x060054E4 RID: 21732 RVA: 0x0008C8B2 File Offset: 0x0008AAB2
		private void OnTurnChange()
		{
			this.turnChanging = false;
			this.yourTurnDrawnCards = 0;
			if ((ulong)this.battleState.TurnPlayerIndex != (ulong)((long)this.battleState.myIndex))
			{
				this.HideCounter();
			}
		}

		// Token: 0x060054E5 RID: 21733 RVA: 0x0008C8E2 File Offset: 0x0008AAE2
		private void OnActionFinish(ActionProcessor processor)
		{
			if (processor.state.AncientCount > HttpConstants.Current.common.autoEndturnActionMaxAncient)
			{
				return;
			}
			if ((ulong)this.battleState.TurnPlayerIndex != (ulong)((long)this.mainViewTeam))
			{
				return;
			}
			this.CheckToShowHide();
		}

		// Token: 0x060054E6 RID: 21734 RVA: 0x0008C91D File Offset: 0x0008AB1D
		private IEnumerator OnUpdate()
		{
			while (!this.battleState.Winner.IsSome)
			{
				yield return null;
				if ((ulong)this.battleState.TurnPlayerIndex == (ulong)((long)this.mainViewTeam))
				{
					if (this.battleState.Winner.IsSome)
					{
						yield break;
					}
					if (this.autoEndturn.activeSelf)
					{
						this.UpdateTimer();
					}
					else
					{
						this.CheckToShowHide();
					}
				}
			}
			this.autoEndturn.SetActive(false);
			yield break;
		}

		// Token: 0x060054E7 RID: 21735 RVA: 0x0008C92C File Offset: 0x0008AB2C
		private void UpdateTimer()
		{
			float num = Time.realtimeSinceStartup - this.startCountingTime;
			this.background.fillAmount = num / HttpConstants.Current.common.autoEndturnDuration;
			num = HttpConstants.Current.common.autoEndturnDuration - num;
			this.autoTimerText.SafeText(((int)num).ToString());
			if (num <= 1E-45f)
			{
				this.controller.EndTurnClick();
				this.turnChanging = true;
				this.HideCounter();
			}
		}

		// Token: 0x060054E8 RID: 21736 RVA: 0x0008C9AC File Offset: 0x0008ABAC
		[Button]
		private void CheckToShowHide()
		{
			List<CardState> cardsInHand = this.battleState.PlayerSecrets[this.mainViewTeam].GetCardsInHand();
			if (this.yourTurnDrawnCards < cardsInHand.Count)
			{
				this.yourTurnDrawnCards = cardsInHand.Count;
			}
			if (this.turnChanging)
			{
				this.HideCounter();
				return;
			}
			if (this.yourTurnDrawnCards >= this.MaxCardInHand())
			{
				bool flag = this.battleState.Players[this.mainViewTeam].LunarTributable && cardsInHand.Count > 0;
				if (cardsInHand.Count((CardState x) => x.visualState() == CardVisualState.Playable) > 0 || flag)
				{
					this.HideCounter();
					return;
				}
				this.ShowCounter();
			}
		}

		// Token: 0x060054E9 RID: 21737 RVA: 0x0008CA70 File Offset: 0x0008AC70
		private void ShowCounter()
		{
			if (this.autoEndturn.activeSelf)
			{
				return;
			}
			if (this.timeToEndTurn <= HttpConstants.Current.common.autoEndturnDuration)
			{
				return;
			}
			if (this.turnChanging)
			{
				return;
			}
			this.startCountingTime = Time.realtimeSinceStartup;
			this.autoEndturn.SafeActive(true);
			this.UpdateTimer();
		}

		// Token: 0x060054EA RID: 21738 RVA: 0x0008CAC9 File Offset: 0x0008ACC9
		private void HideCounter()
		{
			this.autoEndturn.SafeActive(false);
		}

		// Token: 0x060054EB RID: 21739 RVA: 0x0008CAD7 File Offset: 0x0008ACD7
		private void OnNewRawMessage(ActionMessage actionMessage)
		{
			this.timeToEndTurn = (float)actionMessage.GetTimeToTurnEnd();
		}

		// Token: 0x060054EC RID: 21740 RVA: 0x0008CAE8 File Offset: 0x0008ACE8
		private void OnJsonMessage(IResponseJson responseJson)
		{
			int messageType = responseJson.messageType;
			if (messageType != 22)
			{
				if (messageType != 29)
				{
					return;
				}
				if (responseJson.success)
				{
					this.turnChanging = true;
					this.CheckToShowHide();
				}
			}
			else if (responseJson.success)
			{
				this.CheckToShowHide();
				return;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x060054ED RID: 21741 RVA: 0x0008CB2B File Offset: 0x0008AD2B
		private BattleState battleState
		{
			get
			{
				return this.controller.battleState;
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x060054EE RID: 21742 RVA: 0x0008CB38 File Offset: 0x0008AD38
		private BattleProcessor connection
		{
			get
			{
				return this.controller.connection;
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x060054EF RID: 21743 RVA: 0x0008CB45 File Offset: 0x0008AD45
		private int mainViewTeam
		{
			get
			{
				return this.controller.mainViewTeam;
			}
		}

		// Token: 0x060054F0 RID: 21744 RVA: 0x0008CB54 File Offset: 0x0008AD54
		private int MaxCardInHand()
		{
			if (this.battleState.PveNodeId.IsSome)
			{
				return 5;
			}
			Dictionary<int, int> turnCards = HttpConstants.Current.common.turnCards;
			if (turnCards.Count <= 0)
			{
				return 5;
			}
			int turnNumber = (int)this.battleState.TurnNumber;
			if (turnCards.ContainsKey(turnNumber))
			{
				return turnCards[turnNumber];
			}
			int key = turnCards.Keys.Last<int>();
			return turnCards[key];
		}

		// Token: 0x040017D2 RID: 6098
		public float timeToEndTurn;

		// Token: 0x040017D3 RID: 6099
		public float startCountingTime;

		// Token: 0x040017D4 RID: 6100
		public bool turnChanging;

		// Token: 0x040017D5 RID: 6101
		public int yourTurnDrawnCards;

		// Token: 0x040017D6 RID: 6102
		private BattleController controller;

		// Token: 0x040017D7 RID: 6103
		public GameObject autoEndturn;

		// Token: 0x040017D8 RID: 6104
		public Image background;

		// Token: 0x040017D9 RID: 6105
		public TextMeshProUGUI autoTimerText;
	}
}
