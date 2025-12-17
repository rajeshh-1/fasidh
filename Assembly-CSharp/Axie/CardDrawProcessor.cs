using System;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000752 RID: 1874
	public class CardDrawProcessor : StateProcessor<Origin.State.Action.CardDraw>
	{
		// Token: 0x06005940 RID: 22848 RVA: 0x0009F929 File Offset: 0x0009DB29
		public override void Process(Origin.State.Action.CardDraw _state, Action<Origin.State.Action.CardDraw> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.Reshuffle, null, delegate
			{
				base.ProcessActionsSequence(this.state.BeforeDraw, null, delegate
				{
					base.ProcessActionsSequence(this.state.Draw, null, delegate
					{
						base.ProcessActionsSequence(this.state.AfterDraw, null, new System.Action(this.Finish));
					});
				});
			});
		}

		// Token: 0x06005941 RID: 22849 RVA: 0x0009F954 File Offset: 0x0009DB54
		protected override void Finish()
		{
			if ((ulong)base.battleState.TurnPlayerIndex == (ulong)((long)base.battleState.myIndex))
			{
				float num = Time.realtimeSinceStartup - this.startedTime;
				this.RunAfterSeconds(HttpConstants.Current.battleSpeed.cardDrawMin - num, new System.Action(base.Finish));
			}
			else
			{
				base.Finish();
			}
			if (this.state.FullCardsInHand)
			{
				this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.full_hand);
			}
			int playerIndex = (int)this.state.PlayerIndex;
			PlayerInput playerInput = this.controller.playerInfos[playerIndex].playerInput;
			HandController handController = this.controller.playerInfos[playerIndex].handController;
			if (playerInput != null && handController != null)
			{
				playerInput.BeginInputPhase(handController.cards);
			}
		}
	}
}
