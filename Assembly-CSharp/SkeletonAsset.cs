using System;
using Spine.Unity;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class SkeletonAsset : ISkeletonAsset
{
	// Token: 0x060001AB RID: 427 RVA: 0x000071FB File Offset: 0x000053FB
	public SkeletonAsset(SkeletonDataAsset skeletonDataAsset, Material material, MaterialPropertyBlock materialPropertyBlock)
	{
		this.skeletonData = skeletonDataAsset;
		this.material = material;
		this.propertyBlock = materialPropertyBlock;
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060001AC RID: 428 RVA: 0x00007218 File Offset: 0x00005418
	// (set) Token: 0x060001AD RID: 429 RVA: 0x00007220 File Offset: 0x00005420
	public SkeletonDataAsset skeletonData { get; set; }

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060001AE RID: 430 RVA: 0x00007229 File Offset: 0x00005429
	// (set) Token: 0x060001AF RID: 431 RVA: 0x00007231 File Offset: 0x00005431
	public Material material { get; set; }

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000723A File Offset: 0x0000543A
	// (set) Token: 0x060001B1 RID: 433 RVA: 0x00007242 File Offset: 0x00005442
	public MaterialPropertyBlock propertyBlock { get; set; }
}
