using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200077E RID: 1918
	public class SummoningProcessor : StateProcessor<Origin.State.Action.Summoning>
	{
		// Token: 0x06005A19 RID: 23065 RVA: 0x000A2CEF File Offset: 0x000A0EEF
		public override void Process(Origin.State.Action.Summoning _state, Action<Origin.State.Action.Summoning> _onComplete)
		{
			base.Process(_state, _onComplete);
			this.ShowHistory();
			base.ProcessActionsSequence(this.state.BeforeSummoning, null, delegate
			{
				base.ProcessActionsSequence(this.state.TheSummoning, null, delegate
				{
					if (this.state.FighterIndex.IsSome)
					{
						this.controller.SummonFighter(this.state.FighterIndex.ValueOrDefault, delegate(FighterFigure figure)
						{
							base.ProcessActionsSequence(this.state.AfterSummoning, null, new System.Action(this.Finish));
						});
						return;
					}
					base.ProcessActionsSequence(this.state.AfterSummoning, null, new System.Action(this.Finish));
				});
			});
		}

		// Token: 0x06005A1A RID: 23066 RVA: 0x000A2D20 File Offset: 0x000A0F20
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
					cardEffectType = CardEffectType.Summon,
					attacker = fighterState,
					cardUniqueId = item2
				});
			}
		}
	}
}
