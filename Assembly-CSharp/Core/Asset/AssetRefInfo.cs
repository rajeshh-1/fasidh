using System;
using UnityEngine.AddressableAssets;

namespace Core.Asset
{
	// Token: 0x020013FB RID: 5115
	[Serializable]
	public class AssetRefInfo
	{
		// Token: 0x060092AC RID: 37548 RVA: 0x0015FB3A File Offset: 0x0015DD3A
		public AssetRefInfo(string id, AssetReference assetRef)
		{
			this.id = id;
			this.assetRef = assetRef;
		}

		// Token: 0x04004772 RID: 18290
		public string id;

		// Token: 0x04004773 RID: 18291
		public AssetReference assetRef;
	}
}
