using System;
using System.Collections.Generic;
using System.Linq;
using Axie;

namespace Home.Rewards
{
	// Token: 0x02000141 RID: 321
	public class AxieCheckinSystem
	{
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00017C13 File Offset: 0x00015E13
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x00017C1B File Offset: 0x00015E1B
		public bool IsLimitCheckpointShowed { get; set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x00017C24 File Offset: 0x00015E24
		public AxieCheckinResponseData AxieCheckinsData { get; } = new AxieCheckinResponseData();

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00017C2C File Offset: 0x00015E2C
		public List<int> EventIds
		{
			get
			{
				return this.AxieCheckinsData.eventIds;
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00017C39 File Offset: 0x00015E39
		public void SetAxieCheckinData(int eventId, IEnumerable<GameAPIService.AxieCheckinData> datas)
		{
			this.AxieCheckinsData.dict[eventId] = new List<GameAPIService.AxieCheckinData>(datas);
			this.AxieCheckinsData.eventIds = this.AxieCheckinsData.dict.Keys.ToList<int>();
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00017C74 File Offset: 0x00015E74
		public IEnumerable<GameAPIService.AxieCheckinData> GetEventData(int eventId)
		{
			List<GameAPIService.AxieCheckinData> result;
			if (this.AxieCheckinsData.dict.TryGetValue(eventId, out result))
			{
				return result;
			}
			return new List<GameAPIService.AxieCheckinData>();
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00017CA0 File Offset: 0x00015EA0
		public bool GetEventData(int eventId, out IEnumerable<GameAPIService.AxieCheckinData> list)
		{
			List<GameAPIService.AxieCheckinData> list2;
			if (this.AxieCheckinsData.dict.TryGetValue(eventId, out list2))
			{
				list = list2;
				return true;
			}
			list = null;
			return false;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00017CCC File Offset: 0x00015ECC
		public GameAPIService.AxieCheckinData UpdateData(int eventId, int dataId, bool isClaimed)
		{
			List<GameAPIService.AxieCheckinData> source;
			if (this.AxieCheckinsData.dict.TryGetValue(eventId, out source))
			{
				GameAPIService.AxieCheckinData axieCheckinData = source.FirstOrDefault((GameAPIService.AxieCheckinData e) => e.DataId == dataId);
				if (axieCheckinData != null)
				{
					axieCheckinData.isClaimed = isClaimed;
					return axieCheckinData;
				}
			}
			return null;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00017D1C File Offset: 0x00015F1C
		public static DailyRewardState GetStatus(GameAPIService.AxieCheckinData data, long resetTimeOffset)
		{
			bool isClaimed = data.isClaimed;
			DateTime date = data.Date;
			if (isClaimed)
			{
				return DailyRewardState.Claimed;
			}
			DateTime d = DateTime.UtcNow - TimeSpan.FromSeconds((double)resetTimeOffset);
			if (date.Day == d.Day)
			{
				return DailyRewardState.Claimable;
			}
			if ((date - d).TotalMinutes > 0.0)
			{
				return DailyRewardState.UnClaimable;
			}
			return DailyRewardState.Missed;
		}
	}
}
