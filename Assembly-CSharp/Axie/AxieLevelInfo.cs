using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DDE RID: 3550
	public class AxieLevelInfo : IIdentifiable
	{
		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06007891 RID: 30865 RVA: 0x0010D4F6 File Offset: 0x0010B6F6
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.axieLevel.ToString();
			}
		}

		// Token: 0x0400333B RID: 13115
		public int axieLevel;

		// Token: 0x0400333C RID: 13116
		public int nextLevelAxp;

		// Token: 0x0400333D RID: 13117
		public int totalAxp;

		// Token: 0x0400333E RID: 13118
		public bool nextLevelAscension;
	}
}
