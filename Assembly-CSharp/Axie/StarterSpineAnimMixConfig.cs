using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200094D RID: 2381
	public class StarterSpineAnimMixConfig : IIdentifiable
	{
		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x0600628C RID: 25228 RVA: 0x000C1E31 File Offset: 0x000C0031
		[JsonIgnore]
		public string Id
		{
			get
			{
				return string.Format("{0}:{1}", this.axieId, this.bodyStage);
			}
		}

		// Token: 0x04002307 RID: 8967
		public int axieId;

		// Token: 0x04002308 RID: 8968
		public int bodyStage;

		// Token: 0x04002309 RID: 8969
		public List<StarterSpineAnimMixConfig.MixAnim> mixAnims = new List<StarterSpineAnimMixConfig.MixAnim>();

		// Token: 0x0200094E RID: 2382
		public class MixAnim
		{
			// Token: 0x0400230A RID: 8970
			public int channel;

			// Token: 0x0400230B RID: 8971
			public string anim;
		}
	}
}
