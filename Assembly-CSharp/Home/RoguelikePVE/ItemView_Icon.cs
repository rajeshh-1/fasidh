using System;
using Axie;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x02000113 RID: 275
	public class ItemView_Icon : MonoBehaviour, IItemView
	{
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00015DFC File Offset: 0x00013FFC
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00015E04 File Offset: 0x00014004
		public ItemInfo Item { get; private set; }

		// Token: 0x060007E6 RID: 2022 RVA: 0x00015E0D File Offset: 0x0001400D
		public void Setup(ItemInfo item)
		{
			this.Item = item;
			this.SetItemIcon(this._imgIcon);
		}

		// Token: 0x04000484 RID: 1156
		[SerializeField]
		private Image _imgIcon;
	}
}
