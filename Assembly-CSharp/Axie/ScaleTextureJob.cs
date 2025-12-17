using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F6F RID: 3951
	public class ScaleTextureJob : Job
	{
		// Token: 0x06007DFA RID: 32250 RVA: 0x00119C54 File Offset: 0x00117E54
		public ScaleTextureJob(Texture2D texture, float scale)
		{
			this._texture = texture;
			this._scale = scale;
		}

		// Token: 0x06007DFB RID: 32251 RVA: 0x00119C6C File Offset: 0x00117E6C
		protected override void Execute()
		{
			int num = (int)((float)this._texture.width * this._scale);
			int num2 = (int)((float)this._texture.height * this._scale);
			RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0);
			Graphics.Blit(this._texture, temporary);
			this.result = new Texture2D(num, num2);
			this.result.ReadPixels(new Rect(0f, 0f, (float)num, (float)num2), 0, 0);
			this.result.Apply();
		}

		// Token: 0x0400386F RID: 14447
		private readonly Texture2D _texture;

		// Token: 0x04003870 RID: 14448
		private readonly float _scale;

		// Token: 0x04003871 RID: 14449
		public Texture2D result;
	}
}
