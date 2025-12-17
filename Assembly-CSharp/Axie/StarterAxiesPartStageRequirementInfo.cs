using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E68 RID: 3688
	public class StarterAxiesPartStageRequirementInfo
	{
		// Token: 0x06007987 RID: 31111 RVA: 0x0010E35C File Offset: 0x0010C55C
		public Dictionary<PartType, int> PartStageRequirement()
		{
			return new Dictionary<PartType, int>
			{
				{
					PartType.Back,
					this.requiredBackStage
				},
				{
					PartType.Ears,
					this.requiredEarsStage
				},
				{
					PartType.Eyes,
					this.requiredEyesStage
				},
				{
					PartType.Mouth,
					this.requiredMouthStage
				},
				{
					PartType.Tail,
					this.requiredTailStage
				},
				{
					PartType.Horn,
					this.requiredHornStage
				}
			};
		}

		// Token: 0x0400351E RID: 13598
		public int bodyStage;

		// Token: 0x0400351F RID: 13599
		public int requiredEarsStage;

		// Token: 0x04003520 RID: 13600
		public int requiredEyesStage;

		// Token: 0x04003521 RID: 13601
		public int requiredMouthStage;

		// Token: 0x04003522 RID: 13602
		public int requiredHornStage;

		// Token: 0x04003523 RID: 13603
		public int requiredBackStage;

		// Token: 0x04003524 RID: 13604
		public int requiredTailStage;
	}
}
