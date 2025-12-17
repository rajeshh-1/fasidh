using System;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001120 RID: 4384
	public class UserSettings : BaseUserData<UserSettings, UserSettings.Data>
	{
		// Token: 0x060084B8 RID: 33976 RVA: 0x00132200 File Offset: 0x00130400
		protected override string SaveTag()
		{
			return "user_settings.json";
		}

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x060084B9 RID: 33977 RVA: 0x00132207 File Offset: 0x00130407
		public static bool WillUnlimitedAxies
		{
			get
			{
				return UserSettings.UnlimitedAxies && HttpConstants.Current.common.unlimitedAxies && GameServerAPI.AxiesData.Range.total > HttpConstants.Current.common.axieMaxLoad;
			}
		}

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x060084BA RID: 33978 RVA: 0x00132243 File Offset: 0x00130443
		public static bool ShouldConfigUnlimitedAxies
		{
			get
			{
				return HttpConstants.Current.common.unlimitedAxies && GameServerAPI.AxiesData.Range.total > HttpConstants.Current.common.axieMaxLoad;
			}
		}

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x060084BB RID: 33979 RVA: 0x00132278 File Offset: 0x00130478
		// (set) Token: 0x060084BC RID: 33980 RVA: 0x00132289 File Offset: 0x00130489
		public static bool UnlimitedAxies
		{
			get
			{
				return UnitySingleton<UserSettings>.instance.data.unlimitedAxies;
			}
			set
			{
				UnitySingleton<UserSettings>.instance.data.unlimitedAxies = value;
				UnitySingleton<UserSettings>.instance.Changed("UnlimitedAxies");
			}
		}

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x060084BD RID: 33981 RVA: 0x001322AA File Offset: 0x001304AA
		// (set) Token: 0x060084BE RID: 33982 RVA: 0x001322BB File Offset: 0x001304BB
		public static bool MobileInput
		{
			get
			{
				return UnitySingleton<UserSettings>.instance.data.mobileInput;
			}
			set
			{
				UnitySingleton<UserSettings>.instance.data.mobileInput = value;
				UnitySingleton<UserSettings>.instance.Changed("MobileInput");
			}
		}

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x060084BF RID: 33983 RVA: 0x001322DC File Offset: 0x001304DC
		// (set) Token: 0x060084C0 RID: 33984 RVA: 0x001322ED File Offset: 0x001304ED
		public static bool QuickSelectKeys
		{
			get
			{
				return UnitySingleton<UserSettings>.instance.data.quickSelectKeys;
			}
			set
			{
				UnitySingleton<UserSettings>.instance.data.quickSelectKeys = value;
				UnitySingleton<UserSettings>.instance.Changed("QuickSelectKeys");
			}
		}

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x060084C1 RID: 33985 RVA: 0x0013230E File Offset: 0x0013050E
		// (set) Token: 0x060084C2 RID: 33986 RVA: 0x0013231F File Offset: 0x0013051F
		public static float MusicVolume
		{
			get
			{
				return UnitySingleton<UserSettings>.instance.data.musicVolume;
			}
			set
			{
				UnitySingleton<UserSettings>.instance.data.musicVolume = value;
				UnitySingleton<UserSettings>.instance.Changed("MusicVolume");
			}
		}

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x060084C3 RID: 33987 RVA: 0x00132340 File Offset: 0x00130540
		// (set) Token: 0x060084C4 RID: 33988 RVA: 0x00132351 File Offset: 0x00130551
		public static float SfxVolume
		{
			get
			{
				return UnitySingleton<UserSettings>.instance.data.sfxVolume;
			}
			set
			{
				UnitySingleton<UserSettings>.instance.data.sfxVolume = value;
				UnitySingleton<UserSettings>.instance.Changed("SfxVolume");
			}
		}

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x060084C5 RID: 33989 RVA: 0x00132372 File Offset: 0x00130572
		// (set) Token: 0x060084C6 RID: 33990 RVA: 0x00132383 File Offset: 0x00130583
		public static bool ShowOpponentSticker
		{
			get
			{
				return UnitySingleton<UserSettings>.instance.data.showOpponentSticker;
			}
			set
			{
				UnitySingleton<UserSettings>.instance.data.showOpponentSticker = value;
				UnitySingleton<UserSettings>.instance.Changed("ShowOpponentSticker");
			}
		}

		// Token: 0x02001121 RID: 4385
		public class Data
		{
			// Token: 0x04003E2A RID: 15914
			public bool mobileInput = Application.isMobilePlatform;

			// Token: 0x04003E2B RID: 15915
			public bool quickSelectKeys;

			// Token: 0x04003E2C RID: 15916
			public float musicVolume = 0.5f;

			// Token: 0x04003E2D RID: 15917
			public float sfxVolume = 0.5f;

			// Token: 0x04003E2E RID: 15918
			public bool showOpponentSticker = true;

			// Token: 0x04003E2F RID: 15919
			public bool unlimitedAxies;
		}
	}
}
