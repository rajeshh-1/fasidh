using System;
using System.Linq;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F8F RID: 3983
	public class InitL10NSystem : Job
	{
		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x06007E5A RID: 32346 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E5B RID: 32347 RVA: 0x0011B5C4 File Offset: 0x001197C4
		protected override void Execute()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			L10NSystem l10NSystem = new L10NSystem();
			Locator<L10NSystem>.Set(l10NSystem);
			l10NSystem.Init(instance.Get<L10NData>(null));
			string key = "I2 Language";
			if (PlayerPrefs.HasKey(key))
			{
				string nativeText = PlayerPrefs.GetString(key);
				LanguageInfo languageInfo = l10NSystem.LanguageInfos.FirstOrDefault((LanguageInfo info) => info.nativeText == nativeText);
				if (languageInfo != null)
				{
					PlayerPrefs.DeleteKey(key);
					l10NSystem.ChangeLanguage(languageInfo.code);
				}
			}
		}
	}
}
