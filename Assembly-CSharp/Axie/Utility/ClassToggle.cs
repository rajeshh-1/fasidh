using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Utility
{
	// Token: 0x0200122F RID: 4655
	[RequireComponent(typeof(Toggle))]
	public class ClassToggle : MonoBehaviour
	{
		// Token: 0x06008A20 RID: 35360 RVA: 0x00143DD0 File Offset: 0x00141FD0
		private void Awake()
		{
			this._toggle = base.GetComponent<Toggle>();
		}

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x06008A21 RID: 35361 RVA: 0x00143DDE File Offset: 0x00141FDE
		public Toggle Toggle
		{
			get
			{
				return this._toggle;
			}
		}

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x06008A22 RID: 35362 RVA: 0x00143DE6 File Offset: 0x00141FE6
		public AxieClass Class
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x06008A23 RID: 35363 RVA: 0x00143DEE File Offset: 0x00141FEE
		public void SetClass(AxieClass cls)
		{
			this._class = cls;
		}

		// Token: 0x06008A24 RID: 35364 RVA: 0x00143DF7 File Offset: 0x00141FF7
		public void SetIcon(Sprite sprite)
		{
			this._imgIcon.sprite = sprite;
		}

		// Token: 0x06008A25 RID: 35365 RVA: 0x00143E05 File Offset: 0x00142005
		public void SetName(string name)
		{
			this._txtName.text = name;
		}

		// Token: 0x04004151 RID: 16721
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x04004152 RID: 16722
		[SerializeField]
		private TextMeshProUGUI _txtName;

		// Token: 0x04004153 RID: 16723
		private AxieClass _class = AxieClass.None;

		// Token: 0x04004154 RID: 16724
		private Toggle _toggle;
	}
}
