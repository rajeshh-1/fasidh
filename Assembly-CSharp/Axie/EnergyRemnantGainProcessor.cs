using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200075E RID: 1886
	public class EnergyRemnantGainProcessor : StateProcessor<Origin.State.Action.EnergyRemnantGain>
	{
		// Token: 0x06005983 RID: 22915 RVA: 0x000A0C94 File Offset: 0x0009EE94
		public override void Process(Origin.State.Action.EnergyRemnantGain _state, Action<Origin.State.Action.EnergyRemnantGain> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeGain, null, delegate
			{
				base.ProcessActionsSequence(this.state.Gain, null, delegate
				{
					base.ProcessActionsSequence(this.state.AfterGain, null, new System.Action(this.Finish));
				});
			});
		}
	}
}
