using System;

namespace Axie
{
	// Token: 0x02000986 RID: 2438
	public class MetamorphConfig
	{
		// Token: 0x040024B3 RID: 9395
		public bool enableButtonInAxieProfile = true;

		// Token: 0x040024B4 RID: 9396
		public bool enableHomeButton = true;

		// Token: 0x040024B5 RID: 9397
		public bool enableRedDot = true;

		// Token: 0x040024B6 RID: 9398
		public int rateStep = 5;

		// Token: 0x040024B7 RID: 9399
		public bool enableMorphAuraInUI = true;

		// Token: 0x040024B8 RID: 9400
		public bool unequipRuneCharmAfterMorph = true;

		// Token: 0x040024B9 RID: 9401
		public bool enableMorphedCardOutlineInBattle = true;

		// Token: 0x040024BA RID: 9402
		public string openMaterialShopPath = "Panel:ShopView:origins_minishop";

		// Token: 0x040024BB RID: 9403
		public string openSLPShopPath;

		// Token: 0x040024BC RID: 9404
		public bool battleMorphGeneEnable = true;

		// Token: 0x040024BD RID: 9405
		public float battleMorphGeneDelay = 0.6f;

		// Token: 0x040024BE RID: 9406
		public bool battleVFXEnable = true;

		// Token: 0x040024BF RID: 9407
		public string battleVFXAuraBurstId = "morph_aura_burst";

		// Token: 0x040024C0 RID: 9408
		public string battleVFXAuraLoopId = "morph_aura_loop";

		// Token: 0x040024C1 RID: 9409
		public float battleVFXAuraLoopDelay = 1f;

		// Token: 0x040024C2 RID: 9410
		public string axieMarketplaceUrl = "https://app.axieinfinity.com/marketplace/axies/?auctionTypes=Sale";

		// Token: 0x040024C3 RID: 9411
		public bool showMaterialConversion = true;

		// Token: 0x040024C4 RID: 9412
		public string materialConvertBoxId = "selection_class_material_01";
	}
}
