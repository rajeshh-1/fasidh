using System;
using AxieCore.Singleton;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200075A RID: 1882
	public class DamageProcessor : StateProcessor<Origin.State.Action.Damage>
	{
		// Token: 0x0600596C RID: 22892 RVA: 0x000A084C File Offset: 0x0009EA4C
		public override void Process(Origin.State.Action.Damage _state, Action<Origin.State.Action.Damage> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BlockDecision, null, delegate
			{
				base.ProcessActionsSequence(this.state.CritDecision, null, delegate
				{
					base.ProcessActionsSequence(this.state.CritBlockDecision, null, delegate
					{
						base.ProcessActionsSequence(this.state.BeforeDamage, null, delegate
						{
							base.ProcessActionsSequence(this.state.TheDamage, null, delegate
							{
								this.ShowSource();
								this.ShowDamage();
								this.controller.vfxController.ShowDamageVfx(this.state);
								base.ProcessActionsSequence(this.state.AfterDamage, null, delegate
								{
									base.ProcessActionsSequence(this.state.AfterDeathExecution, null, new System.Action(this.Finish));
								});
							});
						});
					});
				});
			});
		}

		// Token: 0x0600596D RID: 22893 RVA: 0x000A0874 File Offset: 0x0009EA74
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

		// Token: 0x0600596E RID: 22894 RVA: 0x000A08D0 File Offset: 0x0009EAD0
		private void ShowDamage()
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
			Color color = Color.red;
			if (this.state.DamageType.AttackVariant != null)
			{
				color = Color.red;
			}
			else if (this.state.DamageType.NormalVariant != null)
			{
				color = Color.magenta;
			}
			else if (this.state.DamageType.PureVariant != null)
			{
				color = Color.black;
			}
			Vector3 partWorldPosition = fighterViewByIndex.figure.GetPartWorldPosition("horn");
			if (this.state.IsCrit && !this.state.IsCritBlocked && this.state.OutputDamage > 0U)
			{
				UnitySingleton<BattleTextManager>.instance.SpawnText(string.Format("{0}", this.state.OutputDamage), Color.white, partWorldPosition, BattleText.Template.Crit, 0, 0f, true);
				return;
			}
			UnitySingleton<BattleTextManager>.instance.SpawnText(string.Format("{0}", this.state.OutputDamage), color, partWorldPosition, BattleText.Template.None, 0, 0f, true);
		}
	}
}
