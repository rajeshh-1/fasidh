using System;
using System.Collections.Generic;
using UnityEngine;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BE1 RID: 3041
	public class PendingRequestScroller : BaseLoadingScroller
	{
		// Token: 0x06006D95 RID: 28053 RVA: 0x000E84D4 File Offset: 0x000E66D4
		public override void Reset()
		{
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06006D96 RID: 28054 RVA: 0x000E84E4 File Offset: 0x000E66E4
		protected override void OnFillData<T>(List<T> listData)
		{
			this.pendingEntries.Clear();
			this.pendingEntries.AddRange((listData as List<FriendEntry>) ?? new List<FriendEntry>());
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06006D97 RID: 28055 RVA: 0x000E8519 File Offset: 0x000E6719
		public override MonoBehaviour GetCellView(DynamicScroller scroller, int dataIndex)
		{
			FriendRequestEntry friendRequestEntry = scroller.GetCellView<ScrollerCellView>(this.prefabEntry, dataIndex) as FriendRequestEntry;
			friendRequestEntry.SafeActive(true);
			friendRequestEntry.SetInfo(dataIndex, this.pendingEntries[dataIndex]);
			return friendRequestEntry;
		}

		// Token: 0x04002C9C RID: 11420
		private readonly List<FriendEntry> pendingEntries = new List<FriendEntry>();
	}
}
