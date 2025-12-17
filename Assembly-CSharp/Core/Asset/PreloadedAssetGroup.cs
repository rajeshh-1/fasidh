using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Core.Asset
{
	// Token: 0x020013FE RID: 5118
	[CreateAssetMenu(menuName = "Axie/PreloadedAssetGroup", fileName = "Preloaded_")]
	public class PreloadedAssetGroup : ScriptableObject
	{
		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x060092B0 RID: 37552 RVA: 0x0015FB65 File Offset: 0x0015DD65
		public string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x060092B1 RID: 37553 RVA: 0x0015FB6D File Offset: 0x0015DD6D
		public ReadOnlyCollection<AssetInfo> AssetInfos
		{
			get
			{
				return this._assetInfos.AsReadOnly();
			}
		}

		// Token: 0x0400477D RID: 18301
		[SerializeField]
		protected string _id;

		// Token: 0x0400477E RID: 18302
		[SerializeField]
		protected List<AssetInfo> _assetInfos;
	}
}
