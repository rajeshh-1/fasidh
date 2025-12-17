using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Axie
{
	// Token: 0x0200087C RID: 2172
	[Serializable]
	public class BlurRendererSettings
	{
		// Token: 0x04001F9D RID: 8093
		public string id;

		// Token: 0x04001F9E RID: 8094
		public RenderPassEvent renderPassEvent;

		// Token: 0x04001F9F RID: 8095
		public Material blurMaterial;

		// Token: 0x04001FA0 RID: 8096
		public string targetName = "_BlurTex";

		// Token: 0x04001FA1 RID: 8097
		[NonSerialized]
		public bool enable;
	}
}
