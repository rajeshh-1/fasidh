using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000DD2 RID: 3538
	public class VerifyCodeDialog : VerifyCodeDialogBase
	{
		// Token: 0x06007871 RID: 30833 RVA: 0x0010D1EC File Offset: 0x0010B3EC
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.tmpTitle.SafeText(this.viewData.title);
			this.tmpDescription.SafeText(this.viewData.description);
		}

		// Token: 0x04003314 RID: 13076
		[SerializeField]
		private TextMeshProUGUI tmpTitle;

		// Token: 0x04003315 RID: 13077
		[SerializeField]
		private TextMeshProUGUI tmpDescription;
	}
}
