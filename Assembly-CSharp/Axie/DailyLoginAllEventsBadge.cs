using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000D37 RID: 3383
	public class DailyLoginAllEventsBadge : NotificationBadge
	{
		// Token: 0x0600756A RID: 30058 RVA: 0x00104F89 File Offset: 0x00103189
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserDailyEventResponseData>(new Action<UserDailyEventResponseData, UserDailyEventResponseData>(this.OnDailyChanged));
			base.CheckNotify();
		}

		// Token: 0x0600756B RID: 30059 RVA: 0x00104FA8 File Offset: 0x001031A8
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserDailyEventResponseData>(new Action<UserDailyEventResponseData, UserDailyEventResponseData>(this.OnDailyChanged));
		}

		// Token: 0x0600756C RID: 30060 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnDailyChanged(UserDailyEventResponseData data1, UserDailyEventResponseData data2)
		{
			base.CheckNotify();
		}

		// Token: 0x0600756D RID: 30061 RVA: 0x00104FC4 File Offset: 0x001031C4
		public override void DoCheckNotify()
		{
			base.Count = 0;
			Dictionary<string, UserDailyEventData> userDailyEventDatas = GameServerAPI.DailyEventData.userDailyEventDatas;
			foreach (DailyLoginInfoItem dailyLoginInfoItem in DailyEventService.GetListEventDailyDataAvailable())
			{
				UserDailyEventData userDailyEventData;
				if (userDailyEventDatas.TryGetValue(dailyLoginInfoItem.eventID, out userDailyEventData))
				{
					base.Count += userDailyEventData.items.Count((UserDailyEventDetail e) => e.status == DailyRewardState.Claimable);
				}
			}
		}
	}
}
