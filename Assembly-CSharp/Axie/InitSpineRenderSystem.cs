using System;
using Core;

namespace Axie
{
	// Token: 0x02000F95 RID: 3989
	public class InitSpineRenderSystem : Job
	{
		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x06007E6B RID: 32363 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E6C RID: 32364 RVA: 0x0011B7B0 File Offset: 0x001199B0
		protected override void Execute()
		{
			SpineRenderSystem spineRenderSystem = new SpineRenderSystem();
			spineRenderSystem.AddHandler(new RoninAxieRenderHandler());
			spineRenderSystem.AddHandler(new StarterAxieRenderHandler());
			spineRenderSystem.AddHandler(new MorphVfxRenderHandler());
			spineRenderSystem.AddHandler(new ChimeraRenderHandler());
			Locator<SpineRenderSystem>.Set(spineRenderSystem);
		}
	}
}
