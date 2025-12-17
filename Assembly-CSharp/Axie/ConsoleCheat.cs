using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200085B RID: 2139
	public class ConsoleCheat : MonoBehaviour
	{
		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06005DCA RID: 24010 RVA: 0x000B20C9 File Offset: 0x000B02C9
		// (set) Token: 0x06005DCB RID: 24011 RVA: 0x000B20F6 File Offset: 0x000B02F6
		private static bool userValue
		{
			get
			{
				if (ConsoleCheat.initialized)
				{
					return ConsoleCheat.cacheValue;
				}
				ConsoleCheat.cacheValue = (PlayerPrefs.GetInt("log_button", 0) == 1);
				ConsoleCheat.initialized = true;
				return ConsoleCheat.cacheValue;
			}
			set
			{
				ConsoleCheat.cacheValue = value;
				PlayerPrefs.SetInt("log_button", value ? 1 : 0);
			}
		}

		// Token: 0x06005DCC RID: 24012 RVA: 0x000B210F File Offset: 0x000B030F
		public bool shouldShow()
		{
			return PlayerPrefs.HasKey("log_button") && ConsoleCheat.userValue;
		}

		// Token: 0x06005DCD RID: 24013 RVA: 0x000B2124 File Offset: 0x000B0324
		private void Awake()
		{
			ConsoleCheat.instance = this;
			this.root.gameObject.SetActive(this.shouldShow());
		}

		// Token: 0x06005DCE RID: 24014 RVA: 0x000B2142 File Offset: 0x000B0342
		public void SwitchActive()
		{
			ConsoleCheat.userValue = !ConsoleCheat.userValue;
			this.root.gameObject.SetActive(ConsoleCheat.userValue);
		}

		// Token: 0x04001EB3 RID: 7859
		private const string key = "log_button";

		// Token: 0x04001EB4 RID: 7860
		private static bool cacheValue;

		// Token: 0x04001EB5 RID: 7861
		private static bool initialized;

		// Token: 0x04001EB6 RID: 7862
		private const bool builtinValue = false;

		// Token: 0x04001EB7 RID: 7863
		public Transform root;

		// Token: 0x04001EB8 RID: 7864
		public static ConsoleCheat instance;
	}
}
