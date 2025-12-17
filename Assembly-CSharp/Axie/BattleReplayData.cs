using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000F00 RID: 3840
	public class BattleReplayData
	{
		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x06007BE2 RID: 31714 RVA: 0x00114D41 File Offset: 0x00112F41
		// (set) Token: 0x06007BE3 RID: 31715 RVA: 0x00114D49 File Offset: 0x00112F49
		public int MyIndex { get; set; } = -1;

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x06007BE4 RID: 31716 RVA: 0x00114D52 File Offset: 0x00112F52
		// (set) Token: 0x06007BE5 RID: 31717 RVA: 0x00114D5A File Offset: 0x00112F5A
		public int Winner { get; set; }

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x06007BE6 RID: 31718 RVA: 0x00114D63 File Offset: 0x00112F63
		// (set) Token: 0x06007BE7 RID: 31719 RVA: 0x00114D6B File Offset: 0x00112F6B
		public string ViewerId { get; set; } = "";

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06007BE8 RID: 31720 RVA: 0x00114D74 File Offset: 0x00112F74
		// (set) Token: 0x06007BE9 RID: 31721 RVA: 0x00114D7C File Offset: 0x00112F7C
		public List<int> TopRanks { get; set; } = new List<int>();
	}
}
