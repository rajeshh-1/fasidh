using System;
using Origin.State;

namespace Axie
{
	// Token: 0x02000781 RID: 1921
	public class TargetHintProcessor : StateProcessor<Origin.State.Action.TargetHint>
	{
		// Token: 0x06005A28 RID: 23080 RVA: 0x000A3061 File Offset: 0x000A1261
		public override void Process(Origin.State.Action.TargetHint _state, Action<Origin.State.Action.TargetHint> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.UpdateTargetHint, null, new System.Action(this.Finish));
		}

		// Token: 0x06005A29 RID: 23081 RVA: 0x000A308A File Offset: 0x000A128A
		protected override void Finish()
		{
			base.Finish();
			this.controller.TargetCard_Check();
		}
	}
}
