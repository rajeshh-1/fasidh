using System;
using Newtonsoft.Json;

namespace Core
{
	// Token: 0x020013AA RID: 5034
	public abstract class Data
	{
		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x06009115 RID: 37141 RVA: 0x0015BA1D File Offset: 0x00159C1D
		// (set) Token: 0x06009116 RID: 37142 RVA: 0x0015BA25 File Offset: 0x00159C25
		internal string Key { get; set; }

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x06009117 RID: 37143 RVA: 0x0015BA2E File Offset: 0x00159C2E
		// (set) Token: 0x06009118 RID: 37144 RVA: 0x0015BA36 File Offset: 0x00159C36
		[JsonProperty]
		internal long Version { get; set; }

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x06009119 RID: 37145 RVA: 0x0015BA3F File Offset: 0x00159C3F
		// (set) Token: 0x0600911A RID: 37146 RVA: 0x0015BA47 File Offset: 0x00159C47
		[JsonIgnore]
		internal bool IsDirty { get; set; }

		// Token: 0x0600911B RID: 37147 RVA: 0x0015BA50 File Offset: 0x00159C50
		public void MarkDirty()
		{
			this.IsDirty = true;
		}
	}
}
