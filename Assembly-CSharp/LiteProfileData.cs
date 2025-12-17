using System;
using Axie;
using Newtonsoft.Json;

// Token: 0x02000090 RID: 144
public class LiteProfileData : IUserData
{
	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060002CA RID: 714 RVA: 0x0000AE85 File Offset: 0x00009085
	[JsonIgnore]
	public string Id
	{
		get
		{
			return this.userID;
		}
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0000AE90 File Offset: 0x00009090
	public static LiteProfileData Create(IProfileData profile)
	{
		if (profile == null)
		{
			return null;
		}
		LiteProfileData liteProfileData = new LiteProfileData();
		liteProfileData.userID = profile.userID;
		liteProfileData.name = profile.name;
		ProfileData profileData = profile as ProfileData;
		liteProfileData.level = ((profileData != null) ? profileData.level : 0);
		liteProfileData.avatar = profile.avatar;
		liteProfileData.rank = profile.rank;
		liteProfileData.tier = profile.tier;
		return liteProfileData;
	}

	// Token: 0x04000181 RID: 385
	public string userID;

	// Token: 0x04000182 RID: 386
	public string name;

	// Token: 0x04000183 RID: 387
	public int level;

	// Token: 0x04000184 RID: 388
	public string avatar;

	// Token: 0x04000185 RID: 389
	public SeasonRank rank;

	// Token: 0x04000186 RID: 390
	public int tier;

	// Token: 0x04000187 RID: 391
	public long lastUpdate;
}
