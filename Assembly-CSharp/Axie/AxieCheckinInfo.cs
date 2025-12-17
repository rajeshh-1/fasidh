using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DDA RID: 3546
	public class AxieCheckinInfo : IIdentifiable
	{
		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x06007886 RID: 30854 RVA: 0x0010D42A File Offset: 0x0010B62A
		public string Id
		{
			get
			{
				return string.Format("{0}", this.eventId);
			}
		}

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x06007887 RID: 30855 RVA: 0x0010D444 File Offset: 0x0010B644
		[JsonIgnore]
		public DateTime StartTime
		{
			get
			{
				return DateTimeOffset.FromUnixTimeSeconds(this.startTime).UtcDateTime;
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06007888 RID: 30856 RVA: 0x0010D464 File Offset: 0x0010B664
		[JsonIgnore]
		public DateTime EndTime
		{
			get
			{
				return DateTimeOffset.FromUnixTimeSeconds(this.endTime).UtcDateTime;
			}
		}

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06007889 RID: 30857 RVA: 0x0010D484 File Offset: 0x0010B684
		[JsonIgnore]
		public string title2L
		{
			get
			{
				return I2L.SafeGet("title_event_" + this.localizeKey, null, null);
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x0600788A RID: 30858 RVA: 0x0010D49D File Offset: 0x0010B69D
		[JsonIgnore]
		public string description2L
		{
			get
			{
				return I2L.SafeGet("description_event_" + this.localizeKey, null, null);
			}
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x0600788B RID: 30859 RVA: 0x0010D4B6 File Offset: 0x0010B6B6
		[JsonIgnore]
		public string titleBanner2L
		{
			get
			{
				return I2L.SafeGet("title_banner_event_" + this.localizeKey, null, null);
			}
		}

		// Token: 0x04003329 RID: 13097
		public int eventId;

		// Token: 0x0400332A RID: 13098
		public long startTime;

		// Token: 0x0400332B RID: 13099
		public long endTime;

		// Token: 0x0400332C RID: 13100
		public string checkinType;

		// Token: 0x0400332D RID: 13101
		public long resetTime;

		// Token: 0x0400332E RID: 13102
		public long recordDuration;

		// Token: 0x0400332F RID: 13103
		public string localizeKey;
	}
}
