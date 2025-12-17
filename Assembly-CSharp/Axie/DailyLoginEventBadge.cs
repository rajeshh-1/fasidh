using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000D39 RID: 3385
	public class DailyLoginEventBadge : NotificationBadge
	{
		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x06007572 RID: 30066 RVA: 0x00105074 File Offset: 0x00103274
		// (set) Token: 0x06007573 RID: 30067 RVA: 0x0010507C File Offset: 0x0010327C
		public string EventId { get; set; } = "";

		// Token: 0x06007574 RID: 30068 RVA: 0x00105085 File Offset: 0x00103285
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserDailyEventResponseData>(new Action<UserDailyEventResponseData, UserDailyEventResponseData>(this.OnDailyChanged));
			base.CheckNotify();
		}

		// Token: 0x06007575 RID: 30069 RVA: 0x001050A4 File Offset: 0x001032A4
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserDailyEventResponseData>(new Action<UserDailyEventResponseData, UserDailyEventResponseData>(this.OnDailyChanged));
		}

		// Token: 0x06007576 RID: 30070 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnDailyChanged(UserDailyEventResponseData data1, UserDailyEventResponseData data2)
		{
			base.CheckNotify();
		}

		// Token: 0x06007577 RID: 30071 RVA: 0x001050C0 File Offset: 0x001032C0
		public override void DoCheckNotify()
		{
			base.Count = 0;
			if (this.EventId.IsNotOk())
			{
				return;
			}
			Dictionary<string, UserDailyEventData> userDailyEventDatas = GameServerAPI.DailyEventData.userDailyEventDatas;
			DailyLoginInfoItem dailyLoginInfoItem = DailyEventService.GetListEventDailyDataAvailable().FirstOrDefault((DailyLoginInfoItem e) => e.eventID == this.EventId);
			UserDailyEventData userDailyEventData;
			if (dailyLoginInfoItem != null && userDailyEventDatas.TryGetValue(dailyLoginInfoItem.eventID, out userDailyEventData))
			{
				base.Count += userDailyEventData.items.Count((UserDailyEventDetail e) => e.status == DailyRewardState.Claimable);
			}
		}
	}
}
