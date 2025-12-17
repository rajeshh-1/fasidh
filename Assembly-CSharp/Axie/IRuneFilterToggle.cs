using System;

namespace Axie
{
	// Token: 0x02000C52 RID: 3154
	public interface IRuneFilterToggle
	{
		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06007011 RID: 28689
		bool IsDirty { get; }

		// Token: 0x06007012 RID: 28690
		void Reset();
	}
}
