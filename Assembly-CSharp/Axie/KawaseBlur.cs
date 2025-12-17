using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200087F RID: 2175
	public class KawaseBlur
	{
		// Token: 0x06005E5A RID: 24154 RVA: 0x000B3D64 File Offset: 0x000B1F64
		public RenderTexture Execute(RenderTexture src, Material mat, int totalPass)
		{
			if (src == null || mat == null || totalPass <= 0)
			{
				Debug.LogError(string.Format("Sumthing is wong! {0} - {1} - {2}", src == null, mat == null, totalPass <= 0));
				return null;
			}
			RenderTexture renderTexture = this.DownSample(src, mat, totalPass);
			RenderTexture result = this.UpSample(renderTexture, mat, totalPass);
			RenderTexture.ReleaseTemporary(renderTexture);
			return result;
		}

		// Token: 0x06005E5B RID: 24155 RVA: 0x000B3DD8 File Offset: 0x000B1FD8
		private RenderTexture DownSample(RenderTexture originalSrc, Material mat, int totalPass)
		{
			RenderTexture src = originalSrc;
			RenderTexture renderTexture = null;
			RenderTexture renderTexture2 = null;
			for (int i = 0; i < totalPass; i++)
			{
				renderTexture = this.Blit(src, mat, 0.5f, 0);
				src = renderTexture;
				if (renderTexture2 != null)
				{
					RenderTexture.ReleaseTemporary(renderTexture2);
				}
				renderTexture2 = renderTexture;
			}
			return renderTexture;
		}

		// Token: 0x06005E5C RID: 24156 RVA: 0x000B3E1C File Offset: 0x000B201C
		private RenderTexture UpSample(RenderTexture originalSrc, Material mat, int totalPass)
		{
			RenderTexture src = originalSrc;
			RenderTexture renderTexture = null;
			RenderTexture renderTexture2 = null;
			for (int i = 0; i < totalPass; i++)
			{
				renderTexture = this.Blit(src, mat, 2f, 1);
				src = renderTexture;
				if (renderTexture2 != null)
				{
					RenderTexture.ReleaseTemporary(renderTexture2);
				}
				renderTexture2 = renderTexture;
			}
			return renderTexture;
		}

		// Token: 0x06005E5D RID: 24157 RVA: 0x000B3E60 File Offset: 0x000B2060
		private RenderTexture Blit(RenderTexture src, Material mat, float scale, int pass)
		{
			Vector2 vector = new Vector2((float)src.width, (float)src.height) * scale;
			Vector2 vector2 = new Vector2(1f / vector.x, 1f / vector.y) * 0.5f;
			mat.SetVector(KawaseBlur.kHalfTexelPropertyID, new Vector4(vector2.x, vector2.y));
			RenderTexture temporary = RenderTexture.GetTemporary((int)vector.x, (int)vector.y, 0);
			Graphics.Blit(src, temporary, mat, pass);
			return temporary;
		}

		// Token: 0x04001FB1 RID: 8113
		private const int kDownSamplePass = 0;

		// Token: 0x04001FB2 RID: 8114
		private const int kUpSamplePass = 1;

		// Token: 0x04001FB3 RID: 8115
		private static readonly int kHalfTexelPropertyID = Shader.PropertyToID("_HalfTexel");
	}
}
