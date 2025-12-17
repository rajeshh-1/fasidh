using System;
using System.Collections;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000776 RID: 1910
	public class SingleSkillCastProcessor : StateProcessor<SingleSkillCast>
	{
		// Token: 0x060059F1 RID: 23025 RVA: 0x000A164F File Offset: 0x0009F84F
		public override void Process(SingleSkillCast _state, Action<SingleSkillCast> _onComplete)
		{
			throw new Exception("Do not use this function");
		}

		// Token: 0x060059F2 RID: 23026 RVA: 0x000A24E2 File Offset: 0x000A06E2
		public void Process(Origin.State.Action.SkillCast _skillCast, SingleSkillCast singleSkillCast, Action<SingleSkillCast> _onComplete)
		{
			base.Process(singleSkillCast, _onComplete);
			this.skillCast = _skillCast;
			this.ShowHistory();
			base.ProcessActionsSequence(this.state.BeforeSkillCast, null, delegate
			{
				base.StartCoroutine(this.ProcessSkillCasts());
			});
		}

		// Token: 0x060059F3 RID: 23027 RVA: 0x000A2517 File Offset: 0x000A0717
		private IEnumerator ProcessSkillCasts()
		{
			int num = CardAdditionProcessor.Prepare(this.state.SkillCast, this.controller);
			yield return new WaitForSeconds((num > 0) ? HttpConstants.Current.battleSpeed.skillCastWait : 0f);
			base.ProcessActionsSequence(this.state.SkillCast, null, delegate
			{
				base.ProcessActionsSequence(this.state.AfterSkillCast, null, new System.Action(this.Finish));
			});
			yield break;
		}

		// Token: 0x060059F4 RID: 23028 RVA: 0x000A2528 File Offset: 0x000A0728
		private void ShowHistory()
		{
			FighterState fighterState = base.battleState.Fighters[(int)this.state.TargetIndex];
			CardActionParam cardActionParam = new CardActionParam
			{
				turnNumber = base.battleState.TurnNumber,
				defender = fighterState,
				cardUniqueId = this.skillCast.cardUniqueId
			};
			CardEffectType cardEffectType = CardEffectType.Spell;
			if (this.skillCast.SkillCasterIndex.IsSome)
			{
				FighterState fighterState2 = base.battleState.Fighters[(int)this.skillCast.SkillCasterIndex.ValueOrDefault];
				cardActionParam.attacker = fighterState2;
				cardActionParam.yourTeam = ((ulong)fighterState2.PlayerIndex == (ulong)((long)this.controller.mainViewTeam));
				cardEffectType = ((fighterState2.FighterId == fighterState.FighterId) ? CardEffectType.SelfSpell : CardEffectType.Spell);
			}
			cardActionParam.cardEffectType = cardEffectType;
			this.PostCardBattleEvent(CardBattleEventID.OnCardEffect, cardActionParam);
		}

		// Token: 0x04001AAD RID: 6829
		private Origin.State.Action.SkillCast skillCast;
	}
}
