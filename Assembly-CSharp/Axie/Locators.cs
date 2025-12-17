using System;
using Core;
using Home.RoguelikePVE;

namespace Axie
{
	// Token: 0x0200117D RID: 4477
	public static class Locators
	{
		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x06008642 RID: 34370 RVA: 0x00136FB8 File Offset: 0x001351B8
		public static Axie2dSpineGenerator Axie2dSpineGenerator
		{
			get
			{
				return Locator<Axie2dSpineGenerator>.Instance;
			}
		}

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x06008643 RID: 34371 RVA: 0x000A825B File Offset: 0x000A645B
		public static DataSystem DataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x06008644 RID: 34372 RVA: 0x000B55A0 File Offset: 0x000B37A0
		public static AssetDB AssetDB
		{
			get
			{
				return Locator<AssetDB>.Instance;
			}
		}

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x06008645 RID: 34373 RVA: 0x00136FBF File Offset: 0x001351BF
		public static RoguelikeData RoguelikeData
		{
			get
			{
				return Locator<RoguelikeData>.Instance;
			}
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x06008646 RID: 34374 RVA: 0x00136FC6 File Offset: 0x001351C6
		public static GameAPIService GameAPIService
		{
			get
			{
				return Locator<GameAPIService>.Instance;
			}
		}
	}
}
