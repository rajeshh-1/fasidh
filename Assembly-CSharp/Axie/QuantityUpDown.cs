using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011F0 RID: 4592
	public class QuantityUpDown : NumericUpDown
	{
		// Token: 0x06008868 RID: 34920 RVA: 0x0013D610 File Offset: 0x0013B810
		private void Awake()
		{
			this._btnIncrease.SetClickListener(new UnityAction(this.OnClick_Increase));
			this._btnDecrease.SetClickListener(new UnityAction(this.OnClick_Decrease));
			this._btnMax.SetClickListener(new UnityAction(this.OnClick_Max));
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x06008869 RID: 34921 RVA: 0x0013D662 File Offset: 0x0013B862
		public UnityEvent IncreaseClickedEvent { get; } = new UnityEvent();

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x0600886A RID: 34922 RVA: 0x0013D66A File Offset: 0x0013B86A
		public UnityEvent DecreaseClickedEvent { get; } = new UnityEvent();

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x0600886B RID: 34923 RVA: 0x0013D672 File Offset: 0x0013B872
		public UnityEvent MaxClickedEvent { get; } = new UnityEvent();

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x0600886C RID: 34924 RVA: 0x0013D67A File Offset: 0x0013B87A
		public TMP_Text Text
		{
			get
			{
				return this._txtValue;
			}
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x0600886D RID: 34925 RVA: 0x0013D682 File Offset: 0x0013B882
		public Button ButtonIncrease
		{
			get
			{
				return this._btnIncrease;
			}
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x0600886E RID: 34926 RVA: 0x0013D68A File Offset: 0x0013B88A
		public Button ButtonDescrease
		{
			get
			{
				return this._btnDecrease;
			}
		}

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x0600886F RID: 34927 RVA: 0x0013D692 File Offset: 0x0013B892
		public Button ButtonMax
		{
			get
			{
				return this._btnMax;
			}
		}

		// Token: 0x06008870 RID: 34928 RVA: 0x0013D69A File Offset: 0x0013B89A
		public override void Refresh()
		{
			base.Refresh();
			this._btnIncrease.SafeInteractable(base.CanIncrease);
			this._btnDecrease.SafeInteractable(base.CanDecrease);
			this._btnMax.SafeInteractable(!base.IsReachedMax);
		}

		// Token: 0x06008871 RID: 34929 RVA: 0x0013D6D8 File Offset: 0x0013B8D8
		protected override void MinChanged()
		{
			this._btnDecrease.SafeInteractable(base.CanDecrease);
		}

		// Token: 0x06008872 RID: 34930 RVA: 0x0013D6EB File Offset: 0x0013B8EB
		protected override void MaxChanged()
		{
			this._btnIncrease.SafeInteractable(base.CanIncrease);
			this._btnMax.SafeInteractable(!base.IsReachedMax);
		}

		// Token: 0x06008873 RID: 34931 RVA: 0x0013D714 File Offset: 0x0013B914
		protected override void ValueChanged()
		{
			this._txtValue.text = string.Format("{0}", base.Value);
			this._btnIncrease.SafeInteractable(base.CanIncrease);
			this._btnDecrease.SafeInteractable(base.CanDecrease);
			this._btnMax.SafeInteractable(!base.IsReachedMax);
		}

		// Token: 0x06008874 RID: 34932 RVA: 0x0013D777 File Offset: 0x0013B977
		public void OnClick_Increase()
		{
			this.IncreaseClickedEvent.Invoke();
			base.Increase();
		}

		// Token: 0x06008875 RID: 34933 RVA: 0x0013D78A File Offset: 0x0013B98A
		public void OnClick_Decrease()
		{
			this.DecreaseClickedEvent.Invoke();
			base.Decrease();
		}

		// Token: 0x06008876 RID: 34934 RVA: 0x0013D7A0 File Offset: 0x0013B9A0
		public void OnClick_Max()
		{
			this.MaxClickedEvent.Invoke();
			if (base.IsReachedMax)
			{
				return;
			}
			this._value = base.Max;
			this.ValueChanged();
			base.ValueIncreaseEvent.Invoke();
			base.ValueChangedEvent.Invoke();
			Action reachedMaxEvent = base.ReachedMaxEvent;
			if (reachedMaxEvent == null)
			{
				return;
			}
			reachedMaxEvent();
		}

		// Token: 0x040040A1 RID: 16545
		[SerializeField]
		private TMP_Text _txtValue;

		// Token: 0x040040A2 RID: 16546
		[SerializeField]
		private Button _btnIncrease;

		// Token: 0x040040A3 RID: 16547
		[SerializeField]
		private Button _btnDecrease;

		// Token: 0x040040A4 RID: 16548
		[SerializeField]
		private Button _btnMax;
	}
}
