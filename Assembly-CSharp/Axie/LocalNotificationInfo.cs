using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E39 RID: 3641
	public class LocalNotificationInfo
	{
		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06007932 RID: 31026 RVA: 0x0010DE9E File Offset: 0x0010C09E
		[JsonIgnore]
		public TimeSpan ConvertedTimeSpan
		{
			get
			{
				return TimeSpan.Parse(this.timeSpan);
			}
		}

		// Token: 0x0400347D RID: 13437
		public bool enable = true;

		// Token: 0x0400347E RID: 13438
		public string messageKey;

		// Token: 0x0400347F RID: 13439
		public NotificationTrigger triggerType;

		// Token: 0x04003480 RID: 13440
		public DateTimeKind timeKind = DateTimeKind.Utc;

		// Token: 0x04003481 RID: 13441
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime dateTime;

		// Token: 0x04003482 RID: 13442
		public string timeSpan;

		// Token: 0x04003483 RID: 13443
		public long delay;
	}
}
