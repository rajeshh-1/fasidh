using System;

namespace Axie
{
	// Token: 0x02000E16 RID: 3606
	public class ExpLevelInfos : DataDict<ExpLevelInfo>
	{
		// Token: 0x060078FE RID: 30974 RVA: 0x0010DB01 File Offset: 0x0010BD01
		public new bool TryGet(int level, out ExpLevelInfo expLevel)
		{
			return base.TryGet(level.ToString(), out expLevel);
		}

		// Token: 0x060078FF RID: 30975 RVA: 0x0010DB14 File Offset: 0x0010BD14
		public ExpLevelInfos.LevelProgress GetLevelProgress(int totalExp)
		{
			ExpLevelInfo expLevelInfo = this._items.FindLast((ExpLevelInfo item) => totalExp >= item.exp);
			if (expLevelInfo != null)
			{
				int exp = expLevelInfo.exp;
			}
			ExpLevelInfo expLevelInfo2 = this._items.Find((ExpLevelInfo item) => totalExp < item.exp);
			if (expLevelInfo2 != null)
			{
				int exp2 = expLevelInfo2.exp;
			}
			return new ExpLevelInfos.LevelProgress
			{
				totalExp = totalExp,
				curLevelInfo = expLevelInfo,
				nextLevelInfo = expLevelInfo2
			};
		}

		// Token: 0x02000E17 RID: 3607
		public class LevelProgress
		{
			// Token: 0x17001530 RID: 5424
			// (get) Token: 0x06007901 RID: 30977 RVA: 0x0010DB99 File Offset: 0x0010BD99
			public bool IsMaxlevel
			{
				get
				{
					return this.nextLevelInfo == null;
				}
			}

			// Token: 0x17001531 RID: 5425
			// (get) Token: 0x06007902 RID: 30978 RVA: 0x0010DBA4 File Offset: 0x0010BDA4
			public int CurrentExp
			{
				get
				{
					return this.totalExp - this.curLevelInfo.exp;
				}
			}

			// Token: 0x17001532 RID: 5426
			// (get) Token: 0x06007903 RID: 30979 RVA: 0x0010DBB8 File Offset: 0x0010BDB8
			public int LevelExp
			{
				get
				{
					ExpLevelInfo expLevelInfo = this.nextLevelInfo;
					return ((expLevelInfo != null) ? expLevelInfo.exp : 99999) - this.curLevelInfo.exp;
				}
			}

			// Token: 0x17001533 RID: 5427
			// (get) Token: 0x06007904 RID: 30980 RVA: 0x0010DBDC File Offset: 0x0010BDDC
			public float Progress
			{
				get
				{
					return (float)this.CurrentExp / (float)this.LevelExp;
				}
			}

			// Token: 0x040033EF RID: 13295
			public int totalExp;

			// Token: 0x040033F0 RID: 13296
			public ExpLevelInfo curLevelInfo;

			// Token: 0x040033F1 RID: 13297
			public ExpLevelInfo nextLevelInfo;
		}
	}
}
