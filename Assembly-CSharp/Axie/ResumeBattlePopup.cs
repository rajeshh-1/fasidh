using System;
using UIManagement.Helper;

namespace Axie
{
	// Token: 0x02000BE2 RID: 3042
	public class ResumeBattlePopup : SystemConfirmPopup
	{
		// Token: 0x06006D99 RID: 28057 RVA: 0x000E855A File Offset: 0x000E675A
		protected override void OnShown()
		{
			base.OnShown();
			this.Result = null;
		}

		// Token: 0x06006D9A RID: 28058 RVA: 0x000E856E File Offset: 0x000E676E
		public override void OnOKButtonClicked()
		{
			base.OnOKButtonClicked();
			this.Result = new bool?(true);
		}

		// Token: 0x06006D9B RID: 28059 RVA: 0x000E8582 File Offset: 0x000E6782
		public override void OnCancelButtonClicked()
		{
			this.Result = new bool?(false);
			base.OnCancelButtonClicked();
		}

		// Token: 0x04002C9D RID: 11421
		public bool? Result;
	}
}
