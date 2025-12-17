using System;

namespace Axie
{
	// Token: 0x0200071B RID: 1819
	public class BattleData
	{
		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060057E0 RID: 22496 RVA: 0x00099138 File Offset: 0x00097338
		public static BattleData instance
		{
			get
			{
				BattleData result;
				if ((result = BattleData._instance) == null)
				{
					result = (BattleData._instance = new BattleData());
				}
				return result;
			}
		}

		// Token: 0x060057E1 RID: 22497 RVA: 0x0009914E File Offset: 0x0009734E
		public BattleData Save()
		{
			return this;
		}

		// Token: 0x060057E2 RID: 22498 RVA: 0x00099151 File Offset: 0x00097351
		public BattleData SetLiveMode(LiveMode _liveMode)
		{
			this.liveMode = _liveMode;
			return this;
		}

		// Token: 0x040019A0 RID: 6560
		public LiveMode liveMode;

		// Token: 0x040019A1 RID: 6561
		private static BattleData _instance;
	}
}
