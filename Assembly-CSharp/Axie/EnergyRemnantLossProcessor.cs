using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200075F RID: 1887
	public class EnergyRemnantLossProcessor : StateProcessor<Origin.State.Action.EnergyRemnantLoss>
	{
		// Token: 0x06005987 RID: 22919 RVA: 0x000A0D05 File Offset: 0x0009EF05
		public override void Process(Origin.State.Action.EnergyRemnantLoss _state, Action<Origin.State.Action.EnergyRemnantLoss> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeLoss, null, delegate
			{
				base.ProcessActionsSequence(this.state.Loss, null, delegate
				{
					base.ProcessActionsSequence(this.state.AfterLoss, null, new System.Action(this.Finish));
				});
			});
		}
	}
}
