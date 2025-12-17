using System;

namespace Core
{
	// Token: 0x020013C9 RID: 5065
	public class LambdaJob : Job
	{
		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x060091A0 RID: 37280 RVA: 0x0015CE9E File Offset: 0x0015B09E
		public override string Name
		{
			get
			{
				return this._action.Method.Name;
			}
		}

		// Token: 0x060091A1 RID: 37281 RVA: 0x0015CEB0 File Offset: 0x0015B0B0
		public LambdaJob(Action action)
		{
			this._action = action;
		}

		// Token: 0x060091A2 RID: 37282 RVA: 0x0015CEBF File Offset: 0x0015B0BF
		protected override void Execute()
		{
			Action action = this._action;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x040046DF RID: 18143
		private Action _action;
	}
}
