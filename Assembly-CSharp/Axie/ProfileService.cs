using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020009F4 RID: 2548
	public class ProfileService
	{
		// Token: 0x06006387 RID: 25479 RVA: 0x000C61CC File Offset: 0x000C43CC
		public static void SetVstar(int vstar)
		{
			ProfileData profileData = JsonConvert.DeserializeObject<ProfileData>(JsonConvert.SerializeObject(GameServerAPI.ProfileState));
			if (profileData == null)
			{
				return;
			}
			VstarRankInfo vstarRank = ProfileService.GetVstarRank(vstar);
			if (vstarRank != null)
			{
				profileData.rank = vstarRank.rank;
				profileData.tier = vstarRank.tier;
				GameServerAPI.Store.SetState(ProfileStateReducer.StateName, profileData, true);
			}
		}

		// Token: 0x06006388 RID: 25480 RVA: 0x000C6220 File Offset: 0x000C4420
		public static VstarRankInfo GetVstarRank(int exp)
		{
			List<VstarRankInfo> list = Locator<DataSystem>.Instance.Get<VstarRankInfos>(null).ToList<VstarRankInfo>();
			list.Sort((VstarRankInfo x, VstarRankInfo y) => y.vstar.CompareTo(x.vstar));
			return list.FirstOrDefault((VstarRankInfo x) => x.vstar <= exp) ?? list.FirstOrDefault<VstarRankInfo>();
		}

		// Token: 0x06006389 RID: 25481 RVA: 0x000C628C File Offset: 0x000C448C
		public static void SetExp(int exp)
		{
			ProfileData profileData = JsonConvert.DeserializeObject<ProfileData>(JsonConvert.SerializeObject(GameServerAPI.ProfileState));
			if (profileData == null)
			{
				return;
			}
			ExpLevelInfos.LevelProgress levelProgress = Locator<DataSystem>.Instance.Get<ExpLevelInfos>(null).GetLevelProgress(exp);
			profileData.level = levelProgress.curLevelInfo.level;
			GameServerAPI.Store.SetState(ProfileStateReducer.StateName, profileData, true);
		}
	}
}
