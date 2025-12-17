using System;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000049 RID: 73
public interface ISkeletonAsset
{
	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060001A5 RID: 421
	// (set) Token: 0x060001A6 RID: 422
	SkeletonDataAsset skeletonData { get; set; }

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060001A7 RID: 423
	// (set) Token: 0x060001A8 RID: 424
	Material material { get; set; }

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060001A9 RID: 425
	// (set) Token: 0x060001AA RID: 426
	MaterialPropertyBlock propertyBlock { get; set; }
}
