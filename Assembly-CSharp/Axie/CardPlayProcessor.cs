using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Origin.State;
using Steit.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000756 RID: 1878
	public class CardPlayProcessor : StateProcessor<Origin.State.Action.CardPlay>
	{
		// Token: 0x06005958 RID: 22872 RVA: 0x000A03CC File Offset: 0x0009E5CC
		public override void Process(Origin.State.Action.CardPlay _state, Action<Origin.State.Action.CardPlay> _onComplete)
		{
			base.Process(_state, _onComplete);
			CardState card = base.battleState.GetCard(this.state.CardId);
			if (card != null)
			{
				this.controller.CastCard(this.state.CardId.ToString() ?? "", (int)card.PlayerIndex);
			}
			this.PlayRevengeVfx();
			base.ProcessActionsSequence(this.state.BeforeCardPlay, null, delegate
			{
				base.ProcessActionsSequence(this.state.EnergyLoss, null, delegate
				{
					base.ProcessActionsSequence(this.state.AbilityUse, null, delegate
					{
						base.ProcessActionsSequence(this.state.CardMove, null, delegate
						{
							base.ProcessActionsSequence(this.state.AfterCardPlay, null, new System.Action(this.Finish));
						});
					});
				});
			});
		}

		// Token: 0x06005959 RID: 22873 RVA: 0x000A0450 File Offset: 0x0009E650
		private void PlayRevengeVfx()
		{
			List<Origin.State.Action.Damage> list = (from x in this.state.GetChildrenActions()
			select x as Origin.State.Action.Damage into x
			where x != null
			select x).ToList<Origin.State.Action.Damage>();
			if (list.Count == 0)
			{
				return;
			}
			CardState card = base.battleState.GetCard(this.state.CardId);
			if (card == null)
			{
				return;
			}
			if (card.FighterIndex.IsSome)
			{
				return;
			}
			SkillVfxInfo skill = UnitySingleton<SkillVfxManager>.instance.GetSkill(card.abilityId);
			if (skill == null)
			{
				return;
			}
			foreach (Origin.State.Action.Damage damage in list)
			{
				string fighterId = base.battleState.Fighters[(int)damage.TargetFighterIndex].FighterId;
				this.controller.GetFighterView(fighterId).fighterEffect.PlayBuff(skill.vfx, null);
			}
		}

		// Token: 0x0600595A RID: 22874 RVA: 0x000A0574 File Offset: 0x0009E774
		protected override void Finish()
		{
			float num = Time.realtimeSinceStartup - this.startedTime;
			this.RunAfterSeconds(HttpConstants.Current.battleSpeed.cardPlayMin - num, new System.Action(base.Finish));
		}
	}
}
