using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x02001404 RID: 5124
	public interface IContentLayout
	{
		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x060092C3 RID: 37571
		List<ItemInfo> ItemInfos { get; }

		// Token: 0x060092C4 RID: 37572
		void Init(ScrollView scrollView);

		// Token: 0x060092C5 RID: 37573
		void RebuildLayout();

		// Token: 0x060092C6 RID: 37574
		Range GetVisibleItems(Rect viewRect);

		// Token: 0x060092C7 RID: 37575
		void SetItemLayout(ScrollViewItem item);

		// Token: 0x060092C8 RID: 37576
		void FocusOnItem(int index, bool animation);
	}
}
