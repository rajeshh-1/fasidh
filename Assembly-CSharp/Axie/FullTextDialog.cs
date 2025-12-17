using System;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AEF RID: 2799
	public class FullTextDialog : BaseUIView
	{
		// Token: 0x060068A5 RID: 26789 RVA: 0x000D8DCC File Offset: 0x000D6FCC
		protected override void OnBeforeShow(object initData)
		{
			FullTextDialog.ViewData viewData = initData as FullTextDialog.ViewData;
			if (viewData == null)
			{
				return;
			}
			this.tmpTitle.SafeText(viewData.title);
			this.tmpDescription.SafeText(viewData.content);
		}

		// Token: 0x060068A6 RID: 26790 RVA: 0x000D8E06 File Offset: 0x000D7006
		protected override void OnShown()
		{
			RectTransform component = this.tmpDescription.transform.parent.GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			LayoutRebuilder.MarkLayoutForRebuild(component);
		}

		// Token: 0x040029AA RID: 10666
		public TextMeshProUGUI tmpTitle;

		// Token: 0x040029AB RID: 10667
		public TextMeshProUGUI tmpDescription;

		// Token: 0x02000AF0 RID: 2800
		public class ViewData
		{
			// Token: 0x040029AC RID: 10668
			public string title;

			// Token: 0x040029AD RID: 10669
			public string content;
		}
	}
}
