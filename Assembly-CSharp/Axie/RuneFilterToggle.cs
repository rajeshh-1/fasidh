using System;

namespace Axie
{
	// Token: 0x02000C53 RID: 3155
	public abstract class RuneFilterToggle : DataFilterRule<RuneInfo>, IRuneFilterToggle
	{
		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x06007013 RID: 28691 RVA: 0x000F20A1 File Offset: 0x000F02A1
		public bool IsDirty
		{
			get
			{
				return !this.include;
			}
		}

		// Token: 0x06007014 RID: 28692 RVA: 0x000F20AC File Offset: 0x000F02AC
		public void Reset()
		{
			this.include = true;
		}

		// Token: 0x06007015 RID: 28693 RVA: 0x000F20B5 File Offset: 0x000F02B5
		public override bool IsMatch(RuneInfo info)
		{
			return !this.MatchProperty(info) || this.include;
		}

		// Token: 0x06007016 RID: 28694
		protected abstract bool MatchProperty(RuneInfo info);

		// Token: 0x04002E51 RID: 11857
		public bool include = true;
	}
}
