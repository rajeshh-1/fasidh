using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FC1 RID: 4033
	public class PreloadShopDataJob : CoroutineJob
	{
		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06007EE4 RID: 32484 RVA: 0x0011CCAB File Offset: 0x0011AEAB
		public override float Weight
		{
			get
			{
				return 3f;
			}
		}

		// Token: 0x06007EE5 RID: 32485 RVA: 0x0011CCB2 File Offset: 0x0011AEB2
		protected override IEnumerator ExecuteCoroutine()
		{
			bool done = false;
			if (HttpConstants.Current.common.enableShop)
			{
				UnitySingleton<ShopService>.instance.Load(delegate
				{
					done = true;
				});
			}
			else
			{
				done = true;
			}
			yield return new WaitUntil(() => done);
			yield break;
		}
	}
}
