using System;

namespace Core.UIScrollView
{
	// Token: 0x02001407 RID: 5127
	[Flags]
	public enum RebuildType
	{
		// Token: 0x04004792 RID: 18322
		None = 0,
		// Token: 0x04004793 RID: 18323
		DataSource = 1,
		// Token: 0x04004794 RID: 18324
		ItemVisibility = 2,
		// Token: 0x04004795 RID: 18325
		All = -1
	}
}
