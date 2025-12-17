using System;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001204 RID: 4612
	[RequireComponent(typeof(Button), typeof(CursorSource), typeof(HoverZoom))]
	public class StatefulButton : MonoBehaviour
	{
		// Token: 0x06008926 RID: 35110 RVA: 0x00140084 File Offset: 0x0013E284
		private void OnValidate()
		{
			if (this._button == null)
			{
				this._button = base.GetComponent<Button>();
			}
			if (this._grayscale == null)
			{
				this._grayscale = base.GetComponent<UIGrayScale>();
			}
			if (this._cursor == null)
			{
				this._cursor = base.GetComponent<CursorSource>();
			}
			if (this._zoom == null)
			{
				this._zoom = base.GetComponent<HoverZoom>();
			}
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x06008927 RID: 35111 RVA: 0x001400F9 File Offset: 0x0013E2F9
		public Button Button
		{
			get
			{
				return this._button;
			}
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x06008928 RID: 35112 RVA: 0x00140101 File Offset: 0x0013E301
		public UIGrayScale Grayscale
		{
			get
			{
				return this._grayscale;
			}
		}

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x06008929 RID: 35113 RVA: 0x00140109 File Offset: 0x0013E309
		public CursorSource Cursor
		{
			get
			{
				return this._cursor;
			}
		}

		// Token: 0x0600892A RID: 35114 RVA: 0x00140111 File Offset: 0x0013E311
		[Button]
		public void SetInteractable(bool interactable)
		{
			this._button.interactable = interactable;
			this._cursor.enabled = interactable;
			this._zoom.enabled = interactable;
		}

		// Token: 0x04004103 RID: 16643
		[SerializeField]
		private Button _button;

		// Token: 0x04004104 RID: 16644
		[SerializeField]
		private CursorSource _cursor;

		// Token: 0x04004105 RID: 16645
		[SerializeField]
		private HoverZoom _zoom;

		// Token: 0x04004106 RID: 16646
		[SerializeField]
		private UIGrayScale _grayscale;
	}
}
