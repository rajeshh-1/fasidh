using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Core.Asset;
using UnityEngine;

namespace Core
{
	// Token: 0x020013F9 RID: 5113
	[CreateAssetMenu(menuName = "Axie/AssetDB", fileName = "AssetDB")]
	public class AssetMap : ScriptableObject
	{
		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x060092A8 RID: 37544 RVA: 0x0015FB0A File Offset: 0x0015DD0A
		public ReadOnlyCollection<PreloadedAssetGroup> PreloadGroups
		{
			get
			{
				return this._preloadGroups.AsReadOnly();
			}
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x060092A9 RID: 37545 RVA: 0x0015FB17 File Offset: 0x0015DD17
		public ReadOnlyCollection<OnDemandAssetGroup> OnDemandGroups
		{
			get
			{
				return this._onDemandGroups.AsReadOnly();
			}
		}

		// Token: 0x0400476E RID: 18286
		[SerializeField]
		private List<PreloadedAssetGroup> _preloadGroups;

		// Token: 0x0400476F RID: 18287
		[SerializeField]
		private List<OnDemandAssetGroup> _onDemandGroups;
	}
}
