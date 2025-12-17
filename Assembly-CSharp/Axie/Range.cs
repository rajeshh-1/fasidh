using System;

namespace Axie
{
	// Token: 0x02000F30 RID: 3888
	public class Range
	{
		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x06007CCC RID: 31948 RVA: 0x001165AB File Offset: 0x001147AB
		// (set) Token: 0x06007CCD RID: 31949 RVA: 0x001165B3 File Offset: 0x001147B3
		public int limit { get; set; }

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x06007CCE RID: 31950 RVA: 0x001165BC File Offset: 0x001147BC
		// (set) Token: 0x06007CCF RID: 31951 RVA: 0x001165C4 File Offset: 0x001147C4
		public int offset { get; set; }

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x06007CD0 RID: 31952 RVA: 0x001165CD File Offset: 0x001147CD
		// (set) Token: 0x06007CD1 RID: 31953 RVA: 0x001165D5 File Offset: 0x001147D5
		public bool hasNext { get; set; }

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x06007CD2 RID: 31954 RVA: 0x001165DE File Offset: 0x001147DE
		// (set) Token: 0x06007CD3 RID: 31955 RVA: 0x001165E6 File Offset: 0x001147E6
		public int total { get; set; } = -1;
	}
}
