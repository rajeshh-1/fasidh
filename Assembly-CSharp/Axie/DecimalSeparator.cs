using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F59 RID: 3929
	public class DecimalSeparator : MonoBehaviour
	{
		// Token: 0x06007D9C RID: 32156 RVA: 0x00118E50 File Offset: 0x00117050
		private void Start()
		{
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(DecimalSeparator.OnBeforeLanguageChanged));
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(DecimalSeparator.OnBeforeLanguageChanged));
		}

		// Token: 0x06007D9D RID: 32157 RVA: 0x00118E74 File Offset: 0x00117074
		private static void OnBeforeLanguageChanged(LocalizationUpdateSignal _ = null)
		{
			L10NSystem instance = Locator<L10NSystem>.Instance;
			bool flag = HttpConstants.Current.common.commaLanguageCodes.Contains(instance.CurrentLanguageCode.ToString());
			CultureInfo currentCulture = new CultureInfo(Thread.CurrentThread.CurrentCulture.Name)
			{
				NumberFormat = 
				{
					NumberDecimalSeparator = (flag ? "," : "."),
					NumberGroupSeparator = (flag ? "." : ",")
				}
			};
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}
}
