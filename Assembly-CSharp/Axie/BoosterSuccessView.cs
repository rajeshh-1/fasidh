using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Core;
using TMPro;
using UIManagement;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C9C RID: 3228
	public class BoosterSuccessView : BaseUIView
	{
		// Token: 0x0600719A RID: 29082 RVA: 0x000F827C File Offset: 0x000F647C
		protected override void OnBeforeShow(object initData)
		{
			BoosterSuccessView.<OnBeforeShow>d__6 <OnBeforeShow>d__;
			<OnBeforeShow>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBeforeShow>d__.<>4__this = this;
			<OnBeforeShow>d__.initData = initData;
			<OnBeforeShow>d__.<>1__state = -1;
			<OnBeforeShow>d__.<>t__builder.Start<BoosterSuccessView.<OnBeforeShow>d__6>(ref <OnBeforeShow>d__);
		}

		// Token: 0x0600719B RID: 29083 RVA: 0x000F82BC File Offset: 0x000F64BC
		private void OnLoaded()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			BlessingInfo blessingInfo = instance.Get<BlessingInfos>(null).FirstOrDefault((BlessingInfo x) => x.GetBoosters().Any(([TupleElementNames(new string[]
			{
				"potion",
				"item"
			})] ValueTuple<PotionInfo, ItemInfo> y) => y.Item2.id == this.viewData.item.id));
			if (blessingInfo == null)
			{
				return;
			}
			this.userBlessing = instance.Get<UserBlessingData>(null).Get(blessingInfo.blessingId);
			this.UpdateTimer();
		}

		// Token: 0x0600719C RID: 29084 RVA: 0x000F830A File Offset: 0x000F650A
		private void OnEnable()
		{
			Runner.RunInterval(0.25f, 9999, delegate(int i)
			{
				this.UpdateTimer();
			}, this);
		}

		// Token: 0x0600719D RID: 29085 RVA: 0x000F8328 File Offset: 0x000F6528
		private void UpdateTimer()
		{
			if (this.userBlessing == null)
			{
				this.tmpTimer.SafeActive(false);
				return;
			}
			long num = this.userBlessing.expiredAt - DateTime.UtcNow.ToUnixTimeS();
			this.tmpTimer.SafeText(I2L.booster_time_left.Replace("{duration}", num.GetSimpleTimeFormat(false)));
			this.tmpTimer.SafeActive(num > 0L);
		}

		// Token: 0x04002F45 RID: 12101
		public Image icon;

		// Token: 0x04002F46 RID: 12102
		public TextMeshProUGUI tmpTitle;

		// Token: 0x04002F47 RID: 12103
		public TextMeshProUGUI tmpTimer;

		// Token: 0x04002F48 RID: 12104
		private BoosterSuccessView.ViewData viewData;

		// Token: 0x04002F49 RID: 12105
		private UserBlessing userBlessing;

		// Token: 0x02000C9D RID: 3229
		public class ViewData
		{
			// Token: 0x04002F4A RID: 12106
			public ItemInfo item;
		}
	}
}
