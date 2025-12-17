using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Home.Rewards;

namespace Axie
{
	// Token: 0x02000D33 RID: 3379
	public class AxieCheckinAllEventsBadge : NotificationBadge
	{
		// Token: 0x06007553 RID: 30035 RVA: 0x00104C17 File Offset: 0x00102E17
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<AxieCheckinResponseData>(new Action<AxieCheckinResponseData, AxieCheckinResponseData>(this.OnAxieCheckinChanged));
			base.CheckNotify();
		}

		// Token: 0x06007554 RID: 30036 RVA: 0x00104C36 File Offset: 0x00102E36
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<AxieCheckinResponseData>(new Action<AxieCheckinResponseData, AxieCheckinResponseData>(this.OnAxieCheckinChanged));
		}

		// Token: 0x06007555 RID: 30037 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnAxieCheckinChanged(AxieCheckinResponseData data1, AxieCheckinResponseData data2)
		{
			base.CheckNotify();
		}

		// Token: 0x06007556 RID: 30038 RVA: 0x00104C50 File Offset: 0x00102E50
		public override void DoCheckNotify()
		{
			AxieCheckinSystem instance = Locator<AxieCheckinSystem>.Instance;
			List<int> eventIds = instance.EventIds;
			AxieCheckinInfos axieCheckinInfos = Locators.DataSystem.Get<AxieCheckinInfos>(null);
			base.Count = 0;
			foreach (int num in eventIds)
			{
				AxieCheckinInfo axieCheckinInfo = axieCheckinInfos.Get(num);
				foreach (GameAPIService.AxieCheckinData data in instance.GetEventData(num).ToList<GameAPIService.AxieCheckinData>())
				{
					DailyRewardState status = AxieCheckinSystem.GetStatus(data, axieCheckinInfo.resetTime);
					base.Count += ((status == DailyRewardState.Claimable) ? 1 : 0);
				}
			}
		}
	}
}
