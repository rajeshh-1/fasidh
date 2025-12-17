using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000004 RID: 4
	public interface IAxieMixerStuff
	{
		// Token: 0x06000018 RID: 24
		MixedSkeletonData GenerateAssetLite(Dictionary<string, string> adultCombo, List<ValueTuple<BoneComboType, byte, byte>> colorVariants, string suffix);
	}
}
