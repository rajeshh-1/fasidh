using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Core.Asset
{
	// Token: 0x020013FD RID: 5117
	[CreateAssetMenu(menuName = "Axie/OnDemandAssetGroup", fileName = "OnDemand_")]
	public class OnDemandAssetGroup : ScriptableObject
	{
		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x060092AD RID: 37549 RVA: 0x0015FB50 File Offset: 0x0015DD50
		public string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x060092AE RID: 37550 RVA: 0x0015FB58 File Offset: 0x0015DD58
		public ReadOnlyCollection<AssetRefInfo> AssetRefInfos
		{
			get
			{
				return this._assetRefInfos.AsReadOnly();
			}
		}

		// Token: 0x0400477B RID: 18299
		[SerializeField]
		private string _id;

		// Token: 0x0400477C RID: 18300
		[SerializeField]
		protected List<AssetRefInfo> _assetRefInfos;
	}
}
