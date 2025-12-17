using System;

namespace Axie
{
	// Token: 0x02000F23 RID: 3875
	public class IFighterInfo
	{
		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06007C81 RID: 31873 RVA: 0x00115E8B File Offset: 0x0011408B
		// (set) Token: 0x06007C82 RID: 31874 RVA: 0x00115E93 File Offset: 0x00114093
		public virtual string packedId { get; set; }

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06007C83 RID: 31875 RVA: 0x00115E9C File Offset: 0x0011409C
		// (set) Token: 0x06007C84 RID: 31876 RVA: 0x00115EA4 File Offset: 0x001140A4
		public virtual AxieClass @class { get; set; }

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06007C85 RID: 31877 RVA: 0x00115EAD File Offset: 0x001140AD
		// (set) Token: 0x06007C86 RID: 31878 RVA: 0x00115EB5 File Offset: 0x001140B5
		public virtual int level { get; set; }

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06007C87 RID: 31879 RVA: 0x00115EBE File Offset: 0x001140BE
		// (set) Token: 0x06007C88 RID: 31880 RVA: 0x00115EC6 File Offset: 0x001140C6
		public virtual uint maxHp { get; set; }

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06007C89 RID: 31881 RVA: 0x00115ECF File Offset: 0x001140CF
		// (set) Token: 0x06007C8A RID: 31882 RVA: 0x00115ED7 File Offset: 0x001140D7
		public virtual int teamIndex { get; set; }

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06007C8B RID: 31883 RVA: 0x00115EE0 File Offset: 0x001140E0
		// (set) Token: 0x06007C8C RID: 31884 RVA: 0x00115EE8 File Offset: 0x001140E8
		public virtual int position { get; set; }

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06007C8D RID: 31885 RVA: 0x00115EF1 File Offset: 0x001140F1
		// (set) Token: 0x06007C8E RID: 31886 RVA: 0x00115EF9 File Offset: 0x001140F9
		public virtual uint hp { get; set; }

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06007C8F RID: 31887 RVA: 0x00115F02 File Offset: 0x00114102
		// (set) Token: 0x06007C90 RID: 31888 RVA: 0x00115F0A File Offset: 0x0011410A
		public virtual bool alive { get; set; }

		// Token: 0x06007C91 RID: 31889 RVA: 0x00115F14 File Offset: 0x00114114
		public void CopyBaseInfo(IFighterInfo other)
		{
			this.packedId = other.packedId;
			this.@class = other.@class;
			this.level = other.level;
			this.maxHp = other.maxHp;
			this.teamIndex = other.teamIndex;
			this.position = other.position;
			this.hp = other.hp;
			this.alive = other.alive;
		}
	}
}
