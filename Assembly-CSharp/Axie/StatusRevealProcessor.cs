using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200077D RID: 1917
	public class StatusRevealProcessor : StateProcessor<Origin.State.Action.StatusReveal>
	{
		// Token: 0x06005A14 RID: 23060 RVA: 0x000A2BC8 File Offset: 0x000A0DC8
		public override void Process(Origin.State.Action.StatusReveal _state, Action<Origin.State.Action.StatusReveal> _onComplete)
		{
			base.Process(_state, _onComplete);
			this.ShowHistory();
			base.ProcessActionsSequence(this.state.Reveal, null, delegate
			{
				if (this.state.CardId.IsSome)
				{
					CardState card = base.battleState.GetCard(this.state.CardId.ValueOrDefault);
					this.ActiveSecretCard(card, this.state.PlayerIndex);
				}
				this.Finish();
			});
		}

		// Token: 0x06005A15 RID: 23061 RVA: 0x000A2BF8 File Offset: 0x000A0DF8
		private void ShowHistory()
		{
			ValueTuple<int, string> sourceFighterIndexs = this.state.GetSourceFighterIndexs();
			int item = sourceFighterIndexs.Item1;
			string item2 = sourceFighterIndexs.Item2;
			if (item >= 0)
			{
				FighterState fighterState = base.battleState.Fighters[item];
				this.PostCardBattleEvent(CardBattleEventID.OnCardEffect, new CardActionParam
				{
					yourTeam = ((ulong)fighterState.PlayerIndex == (ulong)((long)this.controller.mainViewTeam)),
					turnNumber = base.battleState.TurnNumber,
					cardEffectType = CardEffectType.Secret,
					attacker = fighterState,
					cardUniqueId = item2
				});
			}
		}

		// Token: 0x06005A16 RID: 23062 RVA: 0x000A2C80 File Offset: 0x000A0E80
		public void ActiveSecretCard(CardState cardState, uint teamIndex)
		{
			if (cardState == null)
			{
				return;
			}
			this.controller.ActiveSecretCard(cardState, (int)teamIndex);
		}
	}
}
