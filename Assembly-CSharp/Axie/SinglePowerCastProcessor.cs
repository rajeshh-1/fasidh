using System;
using System.Collections;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000774 RID: 1908
	public class SinglePowerCastProcessor : StateProcessor<SinglePowerCast>
	{
		// Token: 0x060059E3 RID: 23011 RVA: 0x000A164F File Offset: 0x0009F84F
		public override void Process(SinglePowerCast _state, Action<SinglePowerCast> _onComplete)
		{
			throw new Exception("Do not use this function");
		}

		// Token: 0x060059E4 RID: 23012 RVA: 0x000A228D File Offset: 0x000A048D
		public void Process(Origin.State.Action.PowerCast _PowerCast, SinglePowerCast singlePowerCast, Action<SinglePowerCast> _onComplete)
		{
			base.Process(singlePowerCast, _onComplete);
			this.PowerCast = _PowerCast;
			this.ShowHistory();
			base.ProcessActionsSequence(this.state.BeforePowerCast, null, delegate
			{
				base.StartCoroutine(this.ProcessPowerCast());
			});
		}

		// Token: 0x060059E5 RID: 23013 RVA: 0x000A22C2 File Offset: 0x000A04C2
		private IEnumerator ProcessPowerCast()
		{
			int num = CardAdditionProcessor.Prepare(this.state.PowerCast, this.controller);
			yield return new WaitForSeconds((num > 0) ? HttpConstants.Current.battleSpeed.powerCastWait : 0f);
			base.ProcessActionsSequence(this.state.PowerCast, null, delegate
			{
				this.ShowVfx();
				base.ProcessActionsSequence(this.state.AfterPowerCast, null, new System.Action(this.Finish));
			});
			yield break;
		}

		// Token: 0x060059E6 RID: 23014 RVA: 0x000A22D4 File Offset: 0x000A04D4
		private void ShowVfx()
		{
			FighterState fighterState = base.battleState.Fighters[(int)this.state.TargetIndex];
			this.controller.GetFighterView(fighterState.FighterId).fighterEffect.PlayBuff("power_gain", null);
		}

		// Token: 0x060059E7 RID: 23015 RVA: 0x000A2320 File Offset: 0x000A0520
		private void ShowHistory()
		{
			FighterState fighterState = base.battleState.Fighters[(int)this.state.TargetIndex];
			CardActionParam cardActionParam = new CardActionParam
			{
				turnNumber = base.battleState.TurnNumber,
				defender = fighterState,
				cardUniqueId = this.PowerCast.cardUniqueId
			};
			CardEffectType cardEffectType = CardEffectType.Spell;
			if (this.PowerCast.PowerCasterIndex.IsSome)
			{
				FighterState fighterState2 = base.battleState.Fighters[(int)this.PowerCast.PowerCasterIndex.ValueOrDefault];
				cardActionParam.attacker = fighterState2;
				cardActionParam.yourTeam = ((ulong)fighterState2.PlayerIndex == (ulong)((long)this.controller.mainViewTeam));
				cardEffectType = ((fighterState2.FighterId == fighterState.FighterId) ? CardEffectType.SelfSpell : CardEffectType.Spell);
			}
			cardActionParam.cardEffectType = cardEffectType;
			this.PostCardBattleEvent(CardBattleEventID.OnCardEffect, cardActionParam);
		}

		// Token: 0x04001AA9 RID: 6825
		private Origin.State.Action.PowerCast PowerCast;
	}
}
