using System;
using Origin.State;

namespace Axie
{
	// Token: 0x02000768 RID: 1896
	public class ShieldGainProcessor : StateProcessor<Origin.State.Action.ShieldGain>
	{
		// Token: 0x060059AB RID: 22955 RVA: 0x000A1562 File Offset: 0x0009F762
		public override void Process(Origin.State.Action.ShieldGain _state, Action<Origin.State.Action.ShieldGain> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeGain, null, delegate
			{
				base.ProcessActionsSequence(this.state.Gain, null, delegate
				{
					this.ShowSource();
					base.ProcessActionsSequence(this.state.AfterGain, null, new System.Action(this.Finish));
				});
			});
		}

		// Token: 0x060059AC RID: 22956 RVA: 0x000A158C File Offset: 0x0009F78C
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
	}
}
