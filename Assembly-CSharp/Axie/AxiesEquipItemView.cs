using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000CA0 RID: 3232
	public class AxiesEquipItemView : MonoBehaviour
	{
		// Token: 0x060071A8 RID: 29096 RVA: 0x000F85A8 File Offset: 0x000F67A8
		public virtual void Setup(AxiesEquipItemView.AxieEquipItemData theAxieEquipItemData, string theItemId, Action<AxiesEquipItemView.AxieEquipItemData> onClickTakeItemCb)
		{
			this.axieEquipItemData = theAxieEquipItemData;
			this.itemId = theItemId;
			this.onClickTakeItem = onClickTakeItemCb;
			AxieData axieData = GameServerAPI.AxiesData.Find(this.axieEquipItemData.axieConfig.Id);
			if (axieData != null)
			{
				string text = axieData.Name().TrimIfLongerThanMaxLength(12);
				this.axieName.SafeText(text);
			}
			this.avatarView.Setup(axieData);
			this.axieName.SafeActive(axieData != null);
			this.SafeActive(axieData != null);
		}

		// Token: 0x04002F52 RID: 12114
		[SerializeField]
		private AxieAvatarView avatarView;

		// Token: 0x04002F53 RID: 12115
		[SerializeField]
		private TextMeshProUGUI axieName;

		// Token: 0x04002F54 RID: 12116
		protected AxiesEquipItemView.AxieEquipItemData axieEquipItemData;

		// Token: 0x04002F55 RID: 12117
		protected string itemId;

		// Token: 0x04002F56 RID: 12118
		protected Action<AxiesEquipItemView.AxieEquipItemData> onClickTakeItem;

		// Token: 0x02000CA1 RID: 3233
		public class AxieEquipItemData
		{
			// Token: 0x04002F57 RID: 12119
			public AxieConfig axieConfig;
		}
	}
}
