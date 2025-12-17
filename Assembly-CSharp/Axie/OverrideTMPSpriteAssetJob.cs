using System;
using System.Reflection;
using AxieCore.Singleton;
using Core;
using TMPro;

namespace Axie
{
	// Token: 0x02000FB8 RID: 4024
	public class OverrideTMPSpriteAssetJob : Job
	{
		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06007EC9 RID: 32457 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007ECA RID: 32458 RVA: 0x0011C8D1 File Offset: 0x0011AAD1
		protected override void Execute()
		{
			UnitySingleton<SpriteAssetManager>.instance.GetAsync("main", delegate(TMP_SpriteAsset asset)
			{
				TMP_Settings instance = TMP_Settings.instance;
				FieldInfo field = typeof(TMP_Settings).GetField("m_defaultSpriteAsset", BindingFlags.Instance | BindingFlags.NonPublic);
				if (field == null)
				{
					return;
				}
				field.SetValue(instance, asset);
			});
		}
	}
}
