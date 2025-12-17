using System;
using AxieCore.Singleton;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000763 RID: 1891
	public class HpRemovalProcessor : StateProcessor<Origin.State.Action.HpRemoval>
	{
		// Token: 0x06005999 RID: 22937 RVA: 0x000A1043 File Offset: 0x0009F243
		public override void Process(Origin.State.Action.HpRemoval _state, Action<Origin.State.Action.HpRemoval> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeHpRemoval, null, delegate
			{
				base.ProcessActionsSequence(this.state.TheHpRemoval, null, delegate
				{
					this.ShowSource();
					this.ShowDamage();
					this.controller.vfxController.ShowDamageVfx(this.state);
					base.ProcessActionsSequence(this.state.AfterHpRemoval, null, delegate
					{
						base.ProcessActionsSequence(this.state.AfterDeathExecution, null, new System.Action(this.Finish));
					});
				});
			});
		}

		// Token: 0x0600599A RID: 22938 RVA: 0x000A106C File Offset: 0x0009F26C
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

		// Token: 0x0600599B RID: 22939 RVA: 0x000A10C8 File Offset: 0x0009F2C8
		private void ShowDamage()
		{
			if (this.state.RemovedAmount <= 0U)
			{
				return;
			}
			FighterFigure fighterViewByIndex = base.GetFighterViewByIndex(this.state.TargetFighterIndex);
			if (fighterViewByIndex != null)
			{
				Vector3 partWorldPosition = fighterViewByIndex.figure.GetPartWorldPosition("horn");
				UnitySingleton<BattleTextManager>.instance.SpawnText(string.Format("{0}", this.state.RemovedAmount), Color.red, partWorldPosition, BattleText.Template.None, 0, 0f, true);
			}
		}
	}
}
