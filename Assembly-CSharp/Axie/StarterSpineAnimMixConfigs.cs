using System;

namespace Axie
{
	// Token: 0x0200094F RID: 2383
	public class StarterSpineAnimMixConfigs : DataDict<StarterSpineAnimMixConfig>
	{
		// Token: 0x0600628F RID: 25231 RVA: 0x000C1E66 File Offset: 0x000C0066
		public StarterSpineAnimMixConfig Get(int axieId, int bodyStage)
		{
			return base.Get(string.Format("{0}:{1}", axieId, bodyStage));
		}
	}
}
