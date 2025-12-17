using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Axie
{
	// Token: 0x0200087E RID: 2174
	public class BlurRendererPass : ScriptableRenderPass
	{
		// Token: 0x06005E56 RID: 24150 RVA: 0x000B399C File Offset: 0x000B1B9C
		public BlurRendererPass(BlurRendererSettings settings)
		{
			this.settings = settings;
			base.renderPassEvent = settings.renderPassEvent;
			this.rtId0 = Shader.PropertyToID("_CameraColorAttachmentA");
			this.rtId1 = Shader.PropertyToID(settings.id + "_rt1");
			this.rtId2 = Shader.PropertyToID(settings.id + "_rt2");
			this.rtId3 = Shader.PropertyToID(settings.id + "_rt3");
			this.rtId4 = Shader.PropertyToID(settings.id + "_rt4");
		}

		// Token: 0x06005E57 RID: 24151 RVA: 0x000B3A40 File Offset: 0x000B1C40
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			RenderTargetIdentifier cameraColorTarget = renderingData.cameraData.renderer.cameraColorTarget;
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			Vector4 a = new Vector4(1f / (float)cameraTargetDescriptor.width, 1f / (float)cameraTargetDescriptor.height) * 0.5f;
			CommandBuffer commandBuffer = CommandBufferPool.Get("BlurFeature_" + this.settings.id);
			commandBuffer.GetTemporaryRT(this.rtId1, cameraTargetDescriptor.width / 2, cameraTargetDescriptor.height / 2, 0, FilterMode.Bilinear);
			commandBuffer.GetTemporaryRT(this.rtId2, cameraTargetDescriptor.width / 4, cameraTargetDescriptor.height / 4, 0, FilterMode.Bilinear);
			commandBuffer.GetTemporaryRT(this.rtId3, cameraTargetDescriptor.width / 8, cameraTargetDescriptor.height / 8, 0, FilterMode.Bilinear);
			commandBuffer.GetTemporaryRT(this.rtId4, cameraTargetDescriptor.width / 16, cameraTargetDescriptor.height / 16, 0, FilterMode.Bilinear);
			this.rtIdentifier1 = new RenderTargetIdentifier(this.rtId1);
			this.rtIdentifier2 = new RenderTargetIdentifier(this.rtId2);
			this.rtIdentifier3 = new RenderTargetIdentifier(this.rtId3);
			this.rtIdentifier4 = new RenderTargetIdentifier(this.rtId4);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 2f);
			commandBuffer.Blit(cameraColorTarget, this.rtIdentifier1, this.settings.blurMaterial, 0);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 4f);
			commandBuffer.Blit(this.rtIdentifier1, this.rtIdentifier2, this.settings.blurMaterial, 0);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 8f);
			commandBuffer.Blit(this.rtIdentifier2, this.rtIdentifier3, this.settings.blurMaterial, 0);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 16f);
			commandBuffer.Blit(this.rtIdentifier3, this.rtIdentifier4, this.settings.blurMaterial, 0);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 8f);
			commandBuffer.Blit(this.rtIdentifier4, this.rtIdentifier3, this.settings.blurMaterial, 1);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 4f);
			commandBuffer.Blit(this.rtIdentifier3, this.rtIdentifier2, this.settings.blurMaterial, 1);
			commandBuffer.SetGlobalVector(BlurRendererPass.kHalfTexelPropertyID, a * 2f);
			commandBuffer.Blit(this.rtIdentifier2, this.rtIdentifier1, this.settings.blurMaterial, 1);
			commandBuffer.SetGlobalTexture(this.settings.targetName, this.rtIdentifier1);
			commandBuffer.SetRenderTarget(renderingData.cameraData.renderer.cameraColorTarget);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}

		// Token: 0x06005E58 RID: 24152 RVA: 0x000B3D1F File Offset: 0x000B1F1F
		public override void OnFinishCameraStackRendering(CommandBuffer cmd)
		{
			cmd.ReleaseTemporaryRT(this.rtId1);
			cmd.ReleaseTemporaryRT(this.rtId2);
			cmd.ReleaseTemporaryRT(this.rtId3);
			cmd.ReleaseTemporaryRT(this.rtId4);
		}

		// Token: 0x04001FA6 RID: 8102
		private static readonly int kHalfTexelPropertyID = Shader.PropertyToID("_HalfTexel");

		// Token: 0x04001FA7 RID: 8103
		public BlurRendererSettings settings;

		// Token: 0x04001FA8 RID: 8104
		private readonly int rtId0;

		// Token: 0x04001FA9 RID: 8105
		private readonly int rtId1;

		// Token: 0x04001FAA RID: 8106
		private readonly int rtId2;

		// Token: 0x04001FAB RID: 8107
		private readonly int rtId3;

		// Token: 0x04001FAC RID: 8108
		private readonly int rtId4;

		// Token: 0x04001FAD RID: 8109
		private RenderTargetIdentifier rtIdentifier1;

		// Token: 0x04001FAE RID: 8110
		private RenderTargetIdentifier rtIdentifier2;

		// Token: 0x04001FAF RID: 8111
		private RenderTargetIdentifier rtIdentifier3;

		// Token: 0x04001FB0 RID: 8112
		private RenderTargetIdentifier rtIdentifier4;
	}
}
