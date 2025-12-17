using System;
using System.Collections.Generic;

namespace Steit.State.Event
{
	// Token: 0x02000208 RID: 520
	public sealed class MapInsertEventArgs<TValue, TMap> : EventArgs where TMap : IDictionary<uint, TValue>, IState
	{
		// Token: 0x06000D77 RID: 3447 RVA: 0x000252E6 File Offset: 0x000234E6
		public MapInsertEventArgs(uint tag, TValue value, TMap map)
		{
			this.Tag = tag;
			this.Value = value;
			this.Map = map;
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00025303 File Offset: 0x00023503
		public uint Tag { get; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0002530B File Offset: 0x0002350B
		public TValue Value { get; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x00025313 File Offset: 0x00023513
		public TMap Map { get; }
	}
}
