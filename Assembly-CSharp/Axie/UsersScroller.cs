using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BE3 RID: 3043
	public class UsersScroller : BaseLoadingScroller
	{
		// Token: 0x06006D9D RID: 28061 RVA: 0x000E84D4 File Offset: 0x000E66D4
		public override void Reset()
		{
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06006D9E RID: 28062 RVA: 0x000E8596 File Offset: 0x000E6796
		protected override void OnFillData<T>(List<T> listData)
		{
			this.list.Clear();
			this.list.AddRange(listData.Cast<IProfileData>());
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06006D9F RID: 28063 RVA: 0x000E85C2 File Offset: 0x000E67C2
		public override MonoBehaviour GetCellView(DynamicScroller _, int dataIndex)
		{
			UserView userView = (UserView)this.scroller.GetCellView<ScrollerCellView>(this.prefabEntry, dataIndex);
			userView.SafeActive(true);
			userView.SetInfo(this.list[dataIndex]);
			return userView;
		}

		// Token: 0x04002C9E RID: 11422
		private readonly List<IProfileData> list = new List<IProfileData>();
	}
}
