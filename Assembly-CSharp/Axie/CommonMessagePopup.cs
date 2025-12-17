using System;
using UIManagement.Helper;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008B9 RID: 2233
	public class CommonMessagePopup : SystemMessagePopup
	{
		// Token: 0x06005FA9 RID: 24489 RVA: 0x000B8312 File Offset: 0x000B6512
		protected override void OnRebuildedLayout()
		{
			base.OnRebuildedLayout();
			this.scrollRect.enabled = this.contentSizeFilter.ReachToMaxHeight;
		}

		// Token: 0x040020A5 RID: 8357
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x040020A6 RID: 8358
		[SerializeField]
		private ContentSizeFilterMax contentSizeFilter;
	}
}
