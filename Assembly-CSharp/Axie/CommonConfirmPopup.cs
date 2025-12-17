using System;
using UIManagement.Helper;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008B7 RID: 2231
	public class CommonConfirmPopup : SystemConfirmPopup
	{
		// Token: 0x06005FA4 RID: 24484 RVA: 0x000B82BB File Offset: 0x000B64BB
		public void OverrideMessageText(string message)
		{
			this.messageText.text = message;
			base.StartCoroutine(base.RebuildLayout());
		}

		// Token: 0x06005FA5 RID: 24485 RVA: 0x000B82D6 File Offset: 0x000B64D6
		public void OverrideCancelText(string text)
		{
			this.cancelText.text = text;
		}

		// Token: 0x06005FA6 RID: 24486 RVA: 0x000B82E4 File Offset: 0x000B64E4
		protected override void OnRebuildedLayout()
		{
			base.OnRebuildedLayout();
			this.scrollRect.enabled = this.contentSizeFilter.ReachToMaxHeight;
		}

		// Token: 0x040020A3 RID: 8355
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x040020A4 RID: 8356
		[SerializeField]
		private ContentSizeFilterMax contentSizeFilter;
	}
}
