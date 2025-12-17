using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008A3 RID: 2211
	public class CheatConfig
	{
		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06005F4B RID: 24395 RVA: 0x000B72B4 File Offset: 0x000B54B4
		public static CheatConfig instance
		{
			get
			{
				if (CheatConfig._instance == null)
				{
					CheatConfig._instance = JsonConvert.DeserializeObject<CheatConfig>(PlayerPrefs.GetString("cheat_config", "{}"));
				}
				return CheatConfig._instance;
			}
		}

		// Token: 0x06005F4C RID: 24396 RVA: 0x000B72DB File Offset: 0x000B54DB
		public void Save()
		{
			PlayerPrefs.SetString("cheat_config", JsonConvert.SerializeObject(CheatConfig._instance));
			CheatConfig.Changed onChanged = CheatConfig.OnChanged;
			if (onChanged == null)
			{
				return;
			}
			onChanged(CheatConfig._instance);
		}

		// Token: 0x140002E8 RID: 744
		// (add) Token: 0x06005F4D RID: 24397 RVA: 0x000B7308 File Offset: 0x000B5508
		// (remove) Token: 0x06005F4E RID: 24398 RVA: 0x000B733C File Offset: 0x000B553C
		public static event CheatConfig.Changed OnChanged;

		// Token: 0x0400206B RID: 8299
		public bool sandboxUI = true;

		// Token: 0x0400206C RID: 8300
		public bool debugUI;

		// Token: 0x0400206D RID: 8301
		private static CheatConfig _instance;

		// Token: 0x020008A4 RID: 2212
		// (Invoke) Token: 0x06005F51 RID: 24401
		public delegate void Changed(CheatConfig data);
	}
}
