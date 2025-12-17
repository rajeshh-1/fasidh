using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011E6 RID: 4582
	public class LevelUpDown : NumericUpDown
	{
		// Token: 0x06008823 RID: 34851 RVA: 0x0013CC7F File Offset: 0x0013AE7F
		private void Awake()
		{
			this._btnIncrease.SetClickListener(new UnityAction(this.OnClick_Increase));
			this._btnDecrease.SetClickListener(new UnityAction(this.OnClick_Decrease));
		}

		// Token: 0x06008824 RID: 34852 RVA: 0x0013CCAF File Offset: 0x0013AEAF
		private void OnEnable()
		{
			this.ValueChanged();
		}

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x06008825 RID: 34853 RVA: 0x0013CCB7 File Offset: 0x0013AEB7
		public UnityEvent IncreaseClickedEvent { get; } = new UnityEvent();

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06008826 RID: 34854 RVA: 0x0013CCBF File Offset: 0x0013AEBF
		public UnityEvent DecreaseClickedEvent { get; } = new UnityEvent();

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x06008827 RID: 34855 RVA: 0x0013CCC7 File Offset: 0x0013AEC7
		public TMP_Text Text
		{
			get
			{
				return this._txtValue;
			}
		}

		// Token: 0x06008828 RID: 34856 RVA: 0x0013CCD0 File Offset: 0x0013AED0
		protected override void ValueChanged()
		{
			string text = I2L.SafeGet("level_param", null, null);
			this._txtValue.text = text.Replace("{x}", base.Value.ToString() ?? "");
			this._btnIncrease.SafeInteractable(!base.IsReachedMax);
			this._btnDecrease.SafeInteractable(!base.IsReachedMin);
		}

		// Token: 0x06008829 RID: 34857 RVA: 0x0013CD3F File Offset: 0x0013AF3F
		public void OnClick_Increase()
		{
			this.IncreaseClickedEvent.Invoke();
			base.Increase();
		}

		// Token: 0x0600882A RID: 34858 RVA: 0x0013CD52 File Offset: 0x0013AF52
		public void OnClick_Decrease()
		{
			this.DecreaseClickedEvent.Invoke();
			base.Decrease();
		}

		// Token: 0x0400407C RID: 16508
		[SerializeField]
		private TMP_Text _txtValue;

		// Token: 0x0400407D RID: 16509
		[SerializeField]
		private Button _btnIncrease;

		// Token: 0x0400407E RID: 16510
		[SerializeField]
		private Button _btnDecrease;
	}
}
