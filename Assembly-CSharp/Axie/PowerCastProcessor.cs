using System;
using Origin.State;

namespace Axie
{
	// Token: 0x02000766 RID: 1894
	public class PowerCastProcessor : StateProcessor<Origin.State.Action.PowerCast>
	{
		// Token: 0x060059A5 RID: 22949 RVA: 0x000A1438 File Offset: 0x0009F638
		public override void Process(Origin.State.Action.PowerCast _state, Action<Origin.State.Action.PowerCast> _onComplete)
		{
			base.Process(_state, _onComplete);
			this.state.PowerCasts.ForEach(delegate(SinglePowerCast x)
			{
				x.parent = this.state;
			});
			base.ProcessActionsSequence(this.state.BeforeAllPowerCasts, null, delegate
			{
				this.ProcessAttacks(null);
			});
		}

		// Token: 0x060059A6 RID: 22950 RVA: 0x000A1488 File Offset: 0x0009F688
		private void ProcessAttacks(SinglePowerCast currentAttack)
		{
			int num = this.state.PowerCasts.IndexOf(currentAttack);
			if (num < this.state.PowerCasts.Count - 1)
			{
				num++;
				SinglePowerCastProcessor singlePowerCastProcessor = this.CreateMono<SinglePowerCastProcessor>();
				singlePowerCastProcessor.Setup(this.controller, null);
				singlePowerCastProcessor.Process(this.state, this.state.PowerCasts[num], new Action<SinglePowerCast>(this.ProcessAttacks));
				return;
			}
			base.ProcessActionsSequence(this.state.AfterAllPowerCasts, null, new System.Action(this.Finish));
		}
	}
}
