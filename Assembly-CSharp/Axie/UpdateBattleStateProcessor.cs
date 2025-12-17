using System;
using Origin.State;

namespace Axie
{
	// Token: 0x02000782 RID: 1922
	public class UpdateBattleStateProcessor : StateProcessor<Origin.State.Action.UpdateBattleState>
	{
		// Token: 0x06005A2B RID: 23083 RVA: 0x000A30A5 File Offset: 0x000A12A5
		public override void Process(Origin.State.Action.UpdateBattleState _state, Action<Origin.State.Action.UpdateBattleState> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.Change, null, new System.Action(this.Finish));
		}

		// Token: 0x06005A2C RID: 23084 RVA: 0x000A30D0 File Offset: 0x000A12D0
		protected override void Finish()
		{
			base.Finish();
			base.battleState.Players.ForEach(delegate(PlayerState x)
			{
				x.ResetEnergyClient((int)x.Energy);
				x.ResetKeepableCardsClient((int)x.KeepableCardsNumber);
			});
			DelayRunner.RunNextFrame(new System.Action(this.controller.ApplyFighterStatuses));
		}
	}
}
