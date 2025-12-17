using System;
using System.Collections.Generic;

namespace Steit.State.Event
{
	// Token: 0x02000206 RID: 518
	public sealed class ListPopEventArgs<TItem, TList> : EventArgs where TList : IList<TItem>, IState
	{
		// Token: 0x06000D6F RID: 3439 RVA: 0x0002527C File Offset: 0x0002347C
		public ListPopEventArgs(uint tag, TItem item, TList list)
		{
			this.Tag = tag;
			this.Item = item;
			this.List = list;
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00025299 File Offset: 0x00023499
		public uint Tag { get; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x000252A1 File Offset: 0x000234A1
		public TItem Item { get; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x000252A9 File Offset: 0x000234A9
		public TList List { get; }
	}
}
