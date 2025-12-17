using System;

namespace Steit.State
{
	// Token: 0x020001FA RID: 506
	public interface IEnumState : IState
	{
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000D35 RID: 3381
		uint Tag { get; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000D36 RID: 3382
		IState Variant { get; }
	}
}
