using System;

namespace Origin.Common
{
	// Token: 0x0200065A RID: 1626
	public interface IAxiePart
	{
		// Token: 0x060053CE RID: 21454
		CharacterClass PartClass();

		// Token: 0x060053CF RID: 21455
		AxiePartType PartType();

		// Token: 0x060053D0 RID: 21456
		uint PartValue();
	}
}
