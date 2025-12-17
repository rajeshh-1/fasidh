using System;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000ADB RID: 2779
	public class DecoredPopupBGCoupleView : BaseUIView
	{
		// Token: 0x0600683B RID: 26683 RVA: 0x000D7144 File Offset: 0x000D5344
		protected override void OnBeforeShow(object initData)
		{
			DecoredPopupBGCoupleData decoredPopupBGCoupleData = initData as DecoredPopupBGCoupleData;
			if (decoredPopupBGCoupleData == null)
			{
				return;
			}
			this.firstImg.color = ExtensionUtils.HexToColor(decoredPopupBGCoupleData.firstHexColor);
			this.secondImg.color = ExtensionUtils.HexToColor(decoredPopupBGCoupleData.secondHexColor);
		}

		// Token: 0x0600683C RID: 26684 RVA: 0x000D7188 File Offset: 0x000D5388
		public void SetData(DecoredPopupBGCoupleData data)
		{
			this.firstImg.color = ExtensionUtils.HexToColor(data.firstHexColor);
			this.secondImg.color = ExtensionUtils.HexToColor(data.secondHexColor);
		}

		// Token: 0x04002955 RID: 10581
		[SerializeField]
		private Image firstImg;

		// Token: 0x04002956 RID: 10582
		[SerializeField]
		private Image secondImg;
	}
}
