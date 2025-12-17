using System;
using Origin.State;

namespace Axie
{
	// Token: 0x02000778 RID: 1912
	public class SkillCastProcessor : StateProcessor<Origin.State.Action.SkillCast>
	{
		// Token: 0x060059FE RID: 23038 RVA: 0x000A26E8 File Offset: 0x000A08E8
		public override void Process(Origin.State.Action.SkillCast _state, Action<Origin.State.Action.SkillCast> _onComplete)
		{
			base.Process(_state, _onComplete);
			this.state.SkillCasts.ForEach(delegate(SingleSkillCast x)
			{
				x.parent = this.state;
			});
			base.ProcessActionsSequence(this.state.BeforeAllSkillCasts, null, delegate
			{
				this.ProcessAttacks(null);
			});
		}

		// Token: 0x060059FF RID: 23039 RVA: 0x000A2738 File Offset: 0x000A0938
		private void ProcessAttacks(SingleSkillCast currentAttack)
		{
			int num = this.state.SkillCasts.IndexOf(currentAttack);
			if (num < this.state.SkillCasts.Count - 1)
			{
				num++;
				SingleSkillCastProcessor singleSkillCastProcessor = this.CreateMono<SingleSkillCastProcessor>();
				singleSkillCastProcessor.Setup(this.controller, null);
				singleSkillCastProcessor.Process(this.state, this.state.SkillCasts[num], new Action<SingleSkillCast>(this.ProcessAttacks));
				return;
			}
			base.ProcessActionsSequence(this.state.AfterAllSkillCasts, null, new System.Action(this.Finish));
		}
	}
}
