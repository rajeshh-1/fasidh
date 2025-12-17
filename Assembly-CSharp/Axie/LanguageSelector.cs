using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000C7F RID: 3199
	public class LanguageSelector : MonoBehaviour
	{
		// Token: 0x06007104 RID: 28932 RVA: 0x000F522E File Offset: 0x000F342E
		private void OnEnable()
		{
			this.SetupLanguageDropdown();
		}

		// Token: 0x06007105 RID: 28933 RVA: 0x000F5238 File Offset: 0x000F3438
		public void SetupLanguageDropdown()
		{
			L10NSystem system = Locator<L10NSystem>.Instance;
			List<LanguageInfo> languageInfos = system.LanguageInfos;
			int valueWithoutNotify = languageInfos.FindIndex((LanguageInfo info) => system.CurrentLanguageCode == info.code);
			List<TMP_Dropdown.OptionData> options = (from info in languageInfos
			select new TMP_Dropdown.OptionData(info.nativeText)).ToList<TMP_Dropdown.OptionData>();
			this.dropdownLanguage.SetOptions(options);
			this.dropdownLanguage.dropdown.SetValueWithoutNotify(valueWithoutNotify);
		}

		// Token: 0x06007106 RID: 28934 RVA: 0x000F52BC File Offset: 0x000F34BC
		public void OnLanguageChanged(int index)
		{
			L10NSystem instance = Locator<L10NSystem>.Instance;
			LanguageCode code = instance.LanguageInfos[index].code;
			instance.ChangeLanguage(code);
		}

		// Token: 0x04002EC3 RID: 11971
		[SerializeField]
		private StripeDropdown dropdownLanguage;
	}
}
