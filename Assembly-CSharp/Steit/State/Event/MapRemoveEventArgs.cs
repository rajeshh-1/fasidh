using System;
using System.Collections.Generic;

namespace Steit.State.Event
{
	// Token: 0x02000209 RID: 521
	public sealed class MapRemoveEventArgs<TValue, TMap> : EventArgs where TMap : IDictionary<uint, TValue>, IState
	{
		// Token: 0x06000D7B RID: 3451 RVA: 0x0002531B File Offset: 0x0002351B
		public MapRemoveEventArgs(uint tag, TValue value, TMap map)
		{
			this.Tag = tag;
			this.Value = value;
			this.Map = map;
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00025338 File Offset: 0x00023538
		public uint Tag { get; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00025340 File Offset: 0x00023540
		public TValue Value { get; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00025348 File Offset: 0x00023548
		public TMap Map { get; }
	}
}
