using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F3A RID: 3898
	public class TeamMemberData : AxieData
	{
		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x06007CEC RID: 31980 RVA: 0x0011686F File Offset: 0x00114A6F
		[JsonIgnore]
		public bool IsValid
		{
			get
			{
				return this.genes.IsOk();
			}
		}

		// Token: 0x06007CED RID: 31981 RVA: 0x0011687C File Offset: 0x00114A7C
		public static TeamMemberData Clone(AxieData data)
		{
			return JsonConvert.DeserializeObject<TeamMemberData>(JsonConvert.SerializeObject(data));
		}

		// Token: 0x040037B1 RID: 14257
		public int position;
	}
}
