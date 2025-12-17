using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F92 RID: 3986
	public class InitMorphRenderRT : Job
	{
		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x06007E61 RID: 32353 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E62 RID: 32354 RVA: 0x0011B680 File Offset: 0x00119880
		protected override void Execute()
		{
			if (Locator<MorphAuraDrawerRT>.Instance != null)
			{
				UnityEngine.Object.Destroy(Locator<MorphAuraDrawerRT>.Instance.gameObject);
			}
			GameObject gameObject = Locators.AssetDB.Get<GameObject>("morph-vfx/morph_drawer_rt");
			if (gameObject == null)
			{
				return;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
			MorphAuraDrawerRT morphAuraDrawerRT = gameObject2.AddComponent<MorphAuraDrawerRT>();
			morphAuraDrawerRT.Setup();
			UnityEngine.Object.DontDestroyOnLoad(gameObject2);
			Locator<MorphAuraDrawerRT>.Set(morphAuraDrawerRT);
		}
	}
}
