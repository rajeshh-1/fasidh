using System;
using UnityEngine;

namespace Core.Asset
{
	// Token: 0x020013FA RID: 5114
	[Serializable]
	public class AssetInfo
	{
		// Token: 0x060092AB RID: 37547 RVA: 0x0015FB24 File Offset: 0x0015DD24
		public AssetInfo(string id, UnityEngine.Object asset)
		{
			this.id = id;
			this.asset = asset;
		}

		// Token: 0x04004770 RID: 18288
		public string id;

		// Token: 0x04004771 RID: 18289
		public UnityEngine.Object asset;
	}
}
