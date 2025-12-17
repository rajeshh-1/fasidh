using System;
using Analytic;
using Core;

namespace Axie
{
	// Token: 0x02000FC4 RID: 4036
	public class ShowIDFAConsentDialog : Job
	{
		// Token: 0x06007EF0 RID: 32496 RVA: 0x0011CD6D File Offset: 0x0011AF6D
		protected override void Execute()
		{
			if (HttpConstants.Current.common.showIDFAConsent)
			{
				ATTrackingHelper.ShowIDFAConsent();
			}
		}
	}
}
