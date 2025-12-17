using System;
using AxieCore.Singleton;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000761 RID: 1889
	public class HealingProcessor : StateProcessor<Origin.State.Action.Healing>
	{
		// Token: 0x06005990 RID: 22928 RVA: 0x000A0E8B File Offset: 0x0009F08B
		public override void Process(Origin.State.Action.Healing _state, Action<Origin.State.Action.Healing> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeHealing, null, delegate
			{
				base.ProcessActionsSequence(this.state.TheHealing, null, delegate
				{
					this.ShowHeal();
					this.ShowSource();
					base.ProcessActionsSequence(this.state.AfterHealing, null, new System.Action(this.Finish));
				});
			});
		}

		// Token: 0x06005991 RID: 22929 RVA: 0x000A0EB4 File Offset: 0x0009F0B4
		private void ShowSource()
		{
			if (this.state.SourceStatusId.IsSome)
			{
				uint id = this.state.SourceStatusId.ValueOrDefault;
				this.RunAfterSeconds(0.2f, delegate
				{
					this.PostCardBattleEvent(CardBattleEventID.RevealStatus, id);
				});
			}
		}

		// Token: 0x06005992 RID: 22930 RVA: 0x000A0F10 File Offset: 0x0009F110
		private void ShowHeal()
		{
			if (this.state.IsBlocked)
			{
				return;
			}
			FighterFigure fighterViewByIndex = base.GetFighterViewByIndex(this.state.TargetFighterIndex);
			if (fighterViewByIndex == null)
			{
				return;
			}
			Color32 c = HealingProcessor.colorGreen;
			Vector3 partWorldPosition = fighterViewByIndex.figure.GetPartWorldPosition("horn");
			UnitySingleton<BattleTextManager>.instance.SpawnText(string.Format("{0}", this.state.HealingAmount), c, partWorldPosition, BattleText.Template.None, 0, 0f, true);
			if (this.state.HealingAmount > 0U)
			{
				fighterViewByIndex.figure.PlayHealAnimation();
				fighterViewByIndex.fighterEffect.PlayBuff("heal", null);
			}
		}

		// Token: 0x04001A88 RID: 6792
		private static readonly Color32 colorGreen = new Color32(2, 186, 43, byte.MaxValue);
	}
}
