using System;

namespace Axie
{
	// Token: 0x02000B8D RID: 2957
	public abstract class CharmFilterToggle : DataFilterRule<CharmInfo>, ICharmFilterToggle
	{
		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06006C48 RID: 27720 RVA: 0x000E4705 File Offset: 0x000E2905
		public bool IsDirty
		{
			get
			{
				return !this.include;
			}
		}

		// Token: 0x06006C49 RID: 27721 RVA: 0x000E4710 File Offset: 0x000E2910
		public void Reset()
		{
			this.include = true;
		}

		// Token: 0x06006C4A RID: 27722 RVA: 0x000E4719 File Offset: 0x000E2919
		public override bool IsMatch(CharmInfo info)
		{
			return !this.MatchProperty(info) || this.include;
		}

		// Token: 0x06006C4B RID: 27723
		protected abstract bool MatchProperty(CharmInfo info);

		// Token: 0x04002BA8 RID: 11176
		public bool include = true;
	}
}
