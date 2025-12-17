using System;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

namespace Axie
{
	// Token: 0x0200087D RID: 2173
	public class BlurRendererFeature : ScriptableRendererFeature
	{
		// Token: 0x06005E50 RID: 24144 RVA: 0x000B387F File Offset: 0x000B1A7F
		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (this.rendererPass.settings.enable)
			{
				renderer.EnqueuePass(this.rendererPass);
			}
		}

		// Token: 0x06005E51 RID: 24145 RVA: 0x000B38A0 File Offset: 0x000B1AA0
		public override void Create()
		{
			this.rendererPass = new BlurRendererPass(this.settings);
			BlurRendererFeature.blurPasses[this.settings.id] = this.rendererPass;
			BlurRendererFeature.blurActives[this.settings.id] = new List<string>();
		}

		// Token: 0x06005E52 RID: 24146 RVA: 0x000B38F4 File Offset: 0x000B1AF4
		public static void EnableBlur(string id, string key)
		{
			List<string> list;
			if (BlurRendererFeature.blurActives.TryGetValue(id, out list))
			{
				list.Add(key);
				BlurRendererFeature.blurPasses[id].settings.enable = true;
			}
		}

		// Token: 0x06005E53 RID: 24147 RVA: 0x000B3930 File Offset: 0x000B1B30
		public static void DisableBlur(string id, string key)
		{
			List<string> list;
			if (BlurRendererFeature.blurActives.TryGetValue(id, out list))
			{
				list.Remove(key);
				if (list.Count == 0)
				{
					BlurRendererFeature.blurPasses[id].settings.enable = false;
				}
			}
		}

		// Token: 0x04001FA2 RID: 8098
		private static Dictionary<string, BlurRendererPass> blurPasses = new Dictionary<string, BlurRendererPass>();

		// Token: 0x04001FA3 RID: 8099
		private static Dictionary<string, List<string>> blurActives = new Dictionary<string, List<string>>();

		// Token: 0x04001FA4 RID: 8100
		public BlurRendererSettings settings = new BlurRendererSettings();

		// Token: 0x04001FA5 RID: 8101
		private BlurRendererPass rendererPass;
	}
}
