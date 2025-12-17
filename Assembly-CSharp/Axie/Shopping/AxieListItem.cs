using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012C0 RID: 4800
	public class AxieListItem : MonoBehaviour
	{
		// Token: 0x06008CBE RID: 36030 RVA: 0x0014CF04 File Offset: 0x0014B104
		private void Awake()
		{
			this._layoutGroup = base.GetComponent<LayoutGroup>();
			int i = 0;
			int childCount = base.transform.childCount;
			while (i < childCount)
			{
				Transform child = base.transform.GetChild(i);
				CommonCard componentInChildren = child.GetComponentInChildren<CommonCard>();
				this._datas.Add(new AxieListItem.Data
				{
					transform = child,
					card = componentInChildren,
					index = child.GetSiblingIndex()
				});
				componentInChildren.gameObject.AddComponent<Text>();
				componentInChildren.zoomScale = 0.35f;
				componentInChildren.enableHoverZoom = true;
				componentInChildren.enableHoverMoveUp = true;
				componentInChildren.ZoomEvent.AddListener(new UnityAction<CommonCard>(this.OnZoom));
				componentInChildren.ZoomRevertEvent.AddListener(new UnityAction<CommonCard>(this.OnZoomRevert));
				i++;
			}
		}

		// Token: 0x06008CBF RID: 36031 RVA: 0x0014CFCC File Offset: 0x0014B1CC
		private void OnEnable()
		{
			foreach (AxieListItem.Data data in this._datas)
			{
				data.transform.SetSiblingIndex(data.index);
			}
		}

		// Token: 0x06008CC0 RID: 36032 RVA: 0x0014D02C File Offset: 0x0014B22C
		private void OnZoom(CommonCard card)
		{
			foreach (AxieListItem.Data data in this._datas)
			{
				data.index = data.transform.GetSiblingIndex();
			}
			if (this._layoutGroup != null)
			{
				this._layoutGroup.enabled = false;
			}
			AxieListItem.Data data2 = this._datas.Find((AxieListItem.Data e) => e.card == card);
			if (data2 != null)
			{
				data2.transform.SetAsLastSibling();
			}
		}

		// Token: 0x06008CC1 RID: 36033 RVA: 0x0014D0D4 File Offset: 0x0014B2D4
		private void OnZoomRevert(CommonCard card)
		{
			foreach (AxieListItem.Data data in this._datas)
			{
				data.transform.SetSiblingIndex(data.index);
			}
			if (this._layoutGroup != null)
			{
				this._layoutGroup.enabled = true;
			}
		}

		// Token: 0x04004335 RID: 17205
		private LayoutGroup _layoutGroup;

		// Token: 0x04004336 RID: 17206
		private List<AxieListItem.Data> _datas = new List<AxieListItem.Data>();

		// Token: 0x020012C1 RID: 4801
		private class Data
		{
			// Token: 0x04004337 RID: 17207
			public Transform transform;

			// Token: 0x04004338 RID: 17208
			public CommonCard card;

			// Token: 0x04004339 RID: 17209
			public int index;
		}
	}
}
