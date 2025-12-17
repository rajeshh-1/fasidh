using System;
using System.Linq;
using Core;
using Home.Rewards;

namespace Axie
{
	// Token: 0x02000D34 RID: 3380
	public class AxieCheckinEventBadge : NotificationBadge
	{
		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06007558 RID: 30040 RVA: 0x00104D24 File Offset: 0x00102F24
		// (set) Token: 0x06007559 RID: 30041 RVA: 0x00104D2C File Offset: 0x00102F2C
		public int EventId { get; set; } = -1;

		// Token: 0x0600755A RID: 30042 RVA: 0x00104D35 File Offset: 0x00102F35
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<AxieCheckinResponseData>(new Action<AxieCheckinResponseData, AxieCheckinResponseData>(this.OnAxieCheckinChanged));
			base.CheckNotify();
		}

		// Token: 0x0600755B RID: 30043 RVA: 0x00104D54 File Offset: 0x00102F54
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<AxieCheckinResponseData>(new Action<AxieCheckinResponseData, AxieCheckinResponseData>(this.OnAxieCheckinChanged));
		}

		// Token: 0x0600755C RID: 30044 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnAxieCheckinChanged(AxieCheckinResponseData data1, AxieCheckinResponseData data2)
		{
			base.CheckNotify();
		}

		// Token: 0x0600755D RID: 30045 RVA: 0x00104D70 File Offset: 0x00102F70
		public override void DoCheckNotify()
		{
			AxieCheckinSystem instance = Locator<AxieCheckinSystem>.Instance;
			AxieCheckinInfo axieCheckinInfo = Locators.DataSystem.Get<AxieCheckinInfos>(null).Get(this.EventId);
			base.Count = 0;
			if (axieCheckinInfo != null)
			{
				foreach (GameAPIService.AxieCheckinData data in instance.GetEventData(this.EventId).ToList<GameAPIService.AxieCheckinData>())
				{
					DailyRewardState status = AxieCheckinSystem.GetStatus(data, axieCheckinInfo.resetTime);
					base.Count += ((status == DailyRewardState.Claimable) ? 1 : 0);
				}
			}
		}
	}
}
