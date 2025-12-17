using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D71 RID: 3441
	public class GauntletGameModeButton : BaseGameModeButton
	{
		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x060076A0 RID: 30368 RVA: 0x00107EE0 File Offset: 0x001060E0
		protected Image ImgNew
		{
			get
			{
				return base.Get<Image>("ImgNew");
			}
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x060076A1 RID: 30369 RVA: 0x00107EED File Offset: 0x001060ED
		protected Image ImgCurrency
		{
			get
			{
				return base.Get<Image>("ImgCurrency");
			}
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x060076A2 RID: 30370 RVA: 0x00107EFA File Offset: 0x001060FA
		protected TextMeshProUGUI TextEntryCost
		{
			get
			{
				return base.Get<TextMeshProUGUI>("TextEntryCost");
			}
		}

		// Token: 0x060076A3 RID: 30371 RVA: 0x00107F08 File Offset: 0x00106108
		protected override void Setup()
		{
			Gauntlet gauntlet = HttpConstants.Current.gauntlet;
			GauntletConfigInfo gauntletConfig = this.GetGauntletConfig();
			if (gauntletConfig == null)
			{
				base.gameObject.SetActive(false);
				return;
			}
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			string text;
			if (num >= gauntletConfig.startTime)
			{
				long seconds = gauntletConfig.endTime - num;
				text = I2L.SafeGet("gauntlet_button_desc", string.Empty, null).Replace("{num_win}", gauntletConfig.winPoint.ToString()).Replace("{num_lose}", gauntletConfig.losePoint.ToString()).Replace("{time}", seconds.GetDayHourFormat(false));
			}
			else
			{
				long seconds2 = gauntletConfig.startTime - num;
				text = I2L.SafeGet("gauntlet_button_desc_start", string.Empty, null).Replace("{num_win}", gauntletConfig.winPoint.ToString()).Replace("{num_lose}", gauntletConfig.losePoint.ToString()).Replace("{time}", seconds2.GetDayHourFormat(false));
			}
			this.ImgNew.gameObject.SetActive(gauntlet.showNewBannerInGameMode);
			this.TextEntryCost.text = I2L.SafeGet("gauntlet_button_price", string.Empty, null).Replace("{currency}", gauntletConfig.currency).Replace("{quantity}", gauntletConfig.entryFeeQuantity.ToString());
			base.TextDesc.text = text;
			ItemInfo itemInfo;
			Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(gauntletConfig.currency, out itemInfo);
			if (itemInfo != null)
			{
				this.ImgCurrency.LoadSpriteAsync(itemInfo.image, null);
			}
			this.ImgCurrency.gameObject.SetActive(itemInfo != null);
		}

		// Token: 0x060076A4 RID: 30372 RVA: 0x001080AC File Offset: 0x001062AC
		protected override void OnClick()
		{
			UnitySingleton<UIManager>.instance.Show("PvP/GauntletView", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x060076A5 RID: 30373 RVA: 0x001080D9 File Offset: 0x001062D9
		private GauntletConfigInfo GetGauntletConfig()
		{
			return Locator<DataSystem>.Instance.Get<GauntletConfigInfos>(null).FirstOrDefault((GauntletConfigInfo config) => TimestampUtils.InPeriod((config.preopenTime > 0L) ? config.preopenTime : config.startTime, config.endTime));
		}
	}
}
