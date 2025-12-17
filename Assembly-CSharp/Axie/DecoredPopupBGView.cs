using System;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000ADD RID: 2781
	public class DecoredPopupBGView : BaseUIView
	{
		// Token: 0x0600683F RID: 26687 RVA: 0x000D71B8 File Offset: 0x000D53B8
		protected override void OnBeforeShow(object initData)
		{
			DecoredPopupBGData decoredPopupBGData = initData as DecoredPopupBGData;
			if (decoredPopupBGData == null)
			{
				return;
			}
			this.background.color = ExtensionUtils.HexToColor(decoredPopupBGData.hexColor);
		}

		// Token: 0x06006840 RID: 26688 RVA: 0x000D71E6 File Offset: 0x000D53E6
		public void SetData(DecoredPopupBGData data)
		{
			this.background.color = ExtensionUtils.HexToColor(data.hexColor);
		}

		// Token: 0x04002958 RID: 10584
		[SerializeField]
		private Image background;
	}
}
