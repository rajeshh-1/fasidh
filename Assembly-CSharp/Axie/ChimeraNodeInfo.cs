using System;

namespace Axie
{
	// Token: 0x02000DFA RID: 3578
	public class ChimeraNodeInfo : IIdentifiable
	{
		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x060078B8 RID: 30904 RVA: 0x0010D6A3 File Offset: 0x0010B8A3
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x060078B9 RID: 30905 RVA: 0x0010D6B0 File Offset: 0x0010B8B0
		public int UniqueId
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x040033A8 RID: 13224
		public int id;

		// Token: 0x040033A9 RID: 13225
		public int nodeId;

		// Token: 0x040033AA RID: 13226
		public int level;

		// Token: 0x040033AB RID: 13227
		public int teamRepeatable;

		// Token: 0x040033AC RID: 13228
		public bool isfinalNode;

		// Token: 0x040033AD RID: 13229
		public string winRewardPack;

		// Token: 0x040033AE RID: 13230
		public string tieRewardPack;

		// Token: 0x040033AF RID: 13231
		public string loseRewardPack;

		// Token: 0x040033B0 RID: 13232
		public ChimeraNodeInfo.NoteTag tags;

		// Token: 0x040033B1 RID: 13233
		public int consumeStamina;

		// Token: 0x040033B2 RID: 13234
		public string background;

		// Token: 0x040033B3 RID: 13235
		public string music;

		// Token: 0x02000DFB RID: 3579
		public enum NoteTag
		{
			// Token: 0x040033B5 RID: 13237
			normal,
			// Token: 0x040033B6 RID: 13238
			elite,
			// Token: 0x040033B7 RID: 13239
			final_boss
		}
	}
}
