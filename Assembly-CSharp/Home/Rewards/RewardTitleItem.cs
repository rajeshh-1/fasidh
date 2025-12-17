using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x02000177 RID: 375
	public class RewardTitleItem : MonoBehaviour
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0001BE1F File Offset: 0x0001A01F
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0001BE27 File Offset: 0x0001A027
		public object Data { get; set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0001BE30 File Offset: 0x0001A030
		public Toggle Toggle
		{
			get
			{
				return this._toggle;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0001BE38 File Offset: 0x0001A038
		public TMP_Text Title
		{
			get
			{
				return this._txtTitle;
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0001BE40 File Offset: 0x0001A040
		private void Awake()
		{
			this._toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.OnToggle));
			this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggle));
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0001BE7A File Offset: 0x0001A07A
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0001BE82 File Offset: 0x0001A082
		public UnityEvent<object> OnSelected { get; private set; } = new UnityEvent<object>();

		// Token: 0x060009D0 RID: 2512 RVA: 0x0001BE8B File Offset: 0x0001A08B
		private void OnToggle(bool isOn)
		{
			this.OnSelected.Invoke(this.Data);
		}

		// Token: 0x040005D0 RID: 1488
		[SerializeField]
		private Toggle _toggle;

		// Token: 0x040005D1 RID: 1489
		[SerializeField]
		private TMP_Text _txtTitle;
	}
}
