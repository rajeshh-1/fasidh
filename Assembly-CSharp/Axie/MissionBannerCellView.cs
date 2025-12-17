using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B49 RID: 2889
	public class MissionBannerCellView : HomeBannerCellView
	{
		// Token: 0x06006ADA RID: 27354 RVA: 0x000E04C8 File Offset: 0x000DE6C8
		protected override void Awake()
		{
			base.Awake();
			Env.HomeBanner bannerInfoV = HttpConstants.Current.mission.bannerInfoV2;
			if (!bannerInfoV.enable)
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.Setup(bannerInfoV);
		}

		// Token: 0x06006ADB RID: 27355 RVA: 0x000E0507 File Offset: 0x000DE707
		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		// Token: 0x04002AEF RID: 10991
		[SerializeField]
		private Image imgNotification;
	}
}
