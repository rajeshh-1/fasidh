using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BDE RID: 3038
	public class HomeFriendScroller : BaseLoadingScroller
	{
		// Token: 0x06006D84 RID: 28036 RVA: 0x000E81F0 File Offset: 0x000E63F0
		public override MonoBehaviour GetCellView(DynamicScroller scroller, int dataIndex)
		{
			FriendEntryView friendEntryView = scroller.GetCellView<ScrollerCellView>(this.prefabEntry, dataIndex) as FriendEntryView;
			friendEntryView.SafeActive(true);
			friendEntryView.SetInfo(this.friendEntries[dataIndex]);
			friendEntryView.onSelect.RemoveListener(new UnityAction<FriendEntryView>(this.OnSelectCell));
			friendEntryView.onSelect.AddListener(new UnityAction<FriendEntryView>(this.OnSelectCell));
			return friendEntryView;
		}

		// Token: 0x06006D85 RID: 28037 RVA: 0x000E8256 File Offset: 0x000E6456
		protected override void OnFillData<T>(List<T> listData)
		{
			this.friendEntries.Clear();
			this.friendEntries.AddRange((listData as List<FriendEntry>) ?? new List<FriendEntry>());
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06006D86 RID: 28038 RVA: 0x000E828C File Offset: 0x000E648C
		private void OnSelectCell(FriendEntryView cell)
		{
			foreach (MonoBehaviour monoBehaviour in this.scroller.GetActiveCells())
			{
				FriendEntryView friendEntryView = (FriendEntryView)monoBehaviour;
				friendEntryView.SetSelected(friendEntryView == cell);
			}
			UnityEvent<FriendEntryView> unityEvent = this.onSelect;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(cell);
		}

		// Token: 0x04002C93 RID: 11411
		private readonly List<FriendEntry> friendEntries = new List<FriendEntry>();

		// Token: 0x04002C94 RID: 11412
		public UnityEvent<FriendEntryView> onSelect;
	}
}
