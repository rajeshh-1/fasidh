using System;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D73 RID: 3443
	public class GauntletGuidePopup : BaseUIView
	{
		// Token: 0x060076AA RID: 30378 RVA: 0x0010813C File Offset: 0x0010633C
		protected override void OnBeforeShow(object initData)
		{
			GauntletGuidePopup.ViewData viewData = (GauntletGuidePopup.ViewData)initData;
			this._textContent.text = viewData.content;
		}

		// Token: 0x040031EB RID: 12779
		[SerializeField]
		private TMP_Text _textContent;

		// Token: 0x02000D74 RID: 3444
		public class ViewData
		{
			// Token: 0x040031EC RID: 12780
			public string content;
		}
	}
}
