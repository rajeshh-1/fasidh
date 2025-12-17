using System;
using System.Collections.Generic;
using Axie;
using UnityEngine;

namespace Home.HomePvE
{
	// Token: 0x0200018B RID: 395
	public class ListItemView : MonoBehaviour
	{
		// Token: 0x06000A44 RID: 2628 RVA: 0x0001D694 File Offset: 0x0001B894
		public void Setup(List<ItemInfo> items)
		{
			Utils.ShowCachedViews<ItemInfo, ItemView>(this.template, items, this.itemViews, delegate(ItemView view, ItemInfo item)
			{
				view.Setup(item);
			});
		}

		// Token: 0x0400063C RID: 1596
		public ItemView template;

		// Token: 0x0400063D RID: 1597
		private readonly List<ItemView> itemViews = new List<ItemView>();
	}
}
