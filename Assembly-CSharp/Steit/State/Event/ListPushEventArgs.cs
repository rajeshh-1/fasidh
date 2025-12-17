using System;
using System.Collections.Generic;

namespace Steit.State.Event
{
	// Token: 0x02000207 RID: 519
	public sealed class ListPushEventArgs<TItem, TList> : EventArgs where TList : IList<TItem>, IState
	{
		// Token: 0x06000D73 RID: 3443 RVA: 0x000252B1 File Offset: 0x000234B1
		public ListPushEventArgs(uint tag, TItem item, TList list)
		{
			this.Tag = tag;
			this.Item = item;
			this.List = list;
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000252CE File Offset: 0x000234CE
		public uint Tag { get; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x000252D6 File Offset: 0x000234D6
		public TItem Item { get; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000252DE File Offset: 0x000234DE
		public TList List { get; }
	}
}
