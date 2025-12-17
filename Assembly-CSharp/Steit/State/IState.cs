using System;
using Steit.Codec;

namespace Steit.State
{
	// Token: 0x020001FB RID: 507
	public interface IState
	{
		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000D37 RID: 3383
		Path Path { get; }

		// Token: 0x06000D38 RID: 3384
		WireType? GetWireType(uint tag);

		// Token: 0x06000D39 RID: 3385
		IState GetNested(uint tag);

		// Token: 0x06000D3A RID: 3386
		void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify);

		// Token: 0x06000D3B RID: 3387
		void ReplayListPush(IReader reader);

		// Token: 0x06000D3C RID: 3388
		void ReplayListPop();

		// Token: 0x06000D3D RID: 3389
		void ReplayMapRemove(uint key);
	}
}
