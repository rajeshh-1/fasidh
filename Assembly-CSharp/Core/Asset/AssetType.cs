using System;

namespace Core.Asset
{
	// Token: 0x020013FC RID: 5116
	[Flags]
	public enum AssetType
	{
		// Token: 0x04004775 RID: 18293
		None = 0,
		// Token: 0x04004776 RID: 18294
		Sprite = 2,
		// Token: 0x04004777 RID: 18295
		Texture = 4,
		// Token: 0x04004778 RID: 18296
		Audio = 8,
		// Token: 0x04004779 RID: 18297
		Prefab = 16,
		// Token: 0x0400477A RID: 18298
		Spine = 32
	}
}
