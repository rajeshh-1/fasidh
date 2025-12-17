using System;
using System.Linq;
using Axie;

// Token: 0x02000092 RID: 146
public class LiteProfileDataCache
{
	// Token: 0x060002CE RID: 718 RVA: 0x0000AF10 File Offset: 0x00009110
	private static void AddProfile(LiteProfileData profile)
	{
		if (profile == null)
		{
			return;
		}
		UserLiteProfileData userLiteProfileData = Locators.DataSystem.Get<UserLiteProfileData>(null);
		LiteProfileData liteProfileData = userLiteProfileData.profiles.FirstOrDefault((LiteProfileData e) => e.userID == profile.userID);
		if (liteProfileData != null)
		{
			userLiteProfileData.profiles.Remove(liteProfileData);
		}
		profile.lastUpdate = DateTime.UtcNow.ToUnixTimeS();
		userLiteProfileData.profiles.Add(profile);
		userLiteProfileData.profiles = userLiteProfileData.profiles.SortDescBy((LiteProfileData e) => (float)e.lastUpdate);
		if (userLiteProfileData.profiles.Count >= 30)
		{
			int num = 0;
			while (num < 999 && userLiteProfileData.profiles.Count > 20)
			{
				userLiteProfileData.profiles.RemoveAt(userLiteProfileData.profiles.Count - 1);
				num++;
			}
		}
		userLiteProfileData.MarkDirty();
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0000B009 File Offset: 0x00009209
	private static void FetchProfile(string userId)
	{
		AddressBookStateCache.GetProfile(userId, delegate(IProfileData p)
		{
			LiteProfileDataCache.AddProfile(LiteProfileData.Create(p));
		});
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0000B030 File Offset: 0x00009230
	private static void CheckOutUpdate(LiteProfileData profile)
	{
		if (profile == null)
		{
			return;
		}
		if (DateTime.UtcNow.ToUnixTimeS() - profile.lastUpdate > HttpConstants.Current.common.cacheProfileTimeout)
		{
			LiteProfileDataCache.FetchProfile(profile.userID);
		}
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0000B068 File Offset: 0x00009268
	public static LiteProfileData GetProfile(string userId)
	{
		if (userId.IsNotOk())
		{
			return null;
		}
		LiteProfileData liteProfileData = Locators.DataSystem.Get<UserLiteProfileData>(null).profiles.FirstOrDefault((LiteProfileData e) => e.userID == userId);
		if (liteProfileData != null)
		{
			LiteProfileDataCache.CheckOutUpdate(liteProfileData);
			return liteProfileData;
		}
		IProfileData profile = GameServerAPI.AddressBookState.GetProfile(userId);
		if (profile != null)
		{
			liteProfileData = LiteProfileData.Create(profile);
			if (liteProfileData != null)
			{
				LiteProfileDataCache.AddProfile(liteProfileData);
				return liteProfileData;
			}
		}
		LiteProfileDataCache.FetchProfile(userId);
		return null;
	}

	// Token: 0x04000189 RID: 393
	private const int LIMIT_PROFILE = 30;

	// Token: 0x0400018A RID: 394
	private const int LIMIT_CLEANUP = 20;
}
