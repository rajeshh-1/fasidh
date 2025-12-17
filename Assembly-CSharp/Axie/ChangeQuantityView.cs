using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A7A RID: 2682
	public class ChangeQuantityView : MonoBehaviour
	{
		// Token: 0x06006631 RID: 26161 RVA: 0x000CEAC0 File Offset: 0x000CCCC0
		private void Start()
		{
			GameObject gameObject = this.buttonIncrease.gameObject;
			HoldToRun holdToRun = gameObject.AddComponent<HoldToRun>();
			holdToRun.target = gameObject;
			holdToRun.callback.AddListener(new UnityAction(this.OnClickIncreaseQuantity));
			gameObject = this.buttonDecrease.gameObject;
			HoldToRun holdToRun2 = gameObject.AddComponent<HoldToRun>();
			holdToRun2.target = gameObject;
			holdToRun2.callback.AddListener(new UnityAction(this.OnClickDecreaseQuantity));
			this.buttonIncrease.onClick.RemoveListener(new UnityAction(this.OnClickIncreaseQuantity));
			this.buttonIncrease.onClick.AddListener(new UnityAction(this.OnClickIncreaseQuantity));
			this.buttonDecrease.onClick.RemoveListener(new UnityAction(this.OnClickDecreaseQuantity));
			this.buttonDecrease.onClick.AddListener(new UnityAction(this.OnClickDecreaseQuantity));
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06006632 RID: 26162 RVA: 0x000CEB9B File Offset: 0x000CCD9B
		// (set) Token: 0x06006633 RID: 26163 RVA: 0x000CEBA3 File Offset: 0x000CCDA3
		public IItemView ItemView { get; set; }

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06006634 RID: 26164 RVA: 0x000CEBAC File Offset: 0x000CCDAC
		public int MaxQuantity
		{
			get
			{
				return this.maxQuantity;
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06006635 RID: 26165 RVA: 0x000CEBB4 File Offset: 0x000CCDB4
		public int LimitQuantity
		{
			get
			{
				return this.limitQuantity;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06006636 RID: 26166 RVA: 0x000CEBBC File Offset: 0x000CCDBC
		public int Quantity
		{
			get
			{
				return this.quantity;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06006637 RID: 26167 RVA: 0x000CEBC4 File Offset: 0x000CCDC4
		public UnityEvent<ChangeQuantityView, int> ChangedEvent { get; } = new UnityEvent<ChangeQuantityView, int>();

		// Token: 0x06006638 RID: 26168 RVA: 0x000CEBCC File Offset: 0x000CCDCC
		public void Setup(int current, int limit, int max)
		{
			if (current > max)
			{
				current = max;
			}
			this.maxQuantity = max;
			this.limitQuantity = limit;
			this.quantity = current;
			this.UpdateQuantity(0, this.quantity, true);
			this.UpdateButtonsStatus();
		}

		// Token: 0x06006639 RID: 26169 RVA: 0x000CEC00 File Offset: 0x000CCE00
		private void UpdateButtonsStatus()
		{
			this.buttonDecrease.interactable = (this.interactable & this.quantity > 0);
			this.buttonIncrease.interactable = (this.interactable & (this.quantity < this.maxQuantity && this.quantity < this.limitQuantity));
		}

		// Token: 0x0600663A RID: 26170 RVA: 0x000CEC59 File Offset: 0x000CCE59
		private void OnClickIncreaseQuantity()
		{
			if (this.quantity >= this.maxQuantity)
			{
				return;
			}
			this.UpdateQuantity(this.quantity, this.quantity + 1, true);
			this.UpdateButtonsStatus();
		}

		// Token: 0x0600663B RID: 26171 RVA: 0x000CEC85 File Offset: 0x000CCE85
		private void OnClickDecreaseQuantity()
		{
			if (this.quantity == 0)
			{
				return;
			}
			this.UpdateQuantity(this.quantity, this.quantity - 1, true);
			this.UpdateButtonsStatus();
		}

		// Token: 0x0600663C RID: 26172 RVA: 0x000CECAC File Offset: 0x000CCEAC
		private void UpdateQuantity(int prevValue, int newValue, bool notify = true)
		{
			this.quantity = newValue;
			this.currentQuantityTxt.SafeText(this.isShowMaxNumber ? (newValue.Format() + "/" + this.maxQuantity.Format()) : newValue.Format());
			if (notify)
			{
				this.ChangedEvent.Invoke(this, prevValue);
			}
		}

		// Token: 0x0600663D RID: 26173 RVA: 0x000CED06 File Offset: 0x000CCF06
		public void SetInteractable(bool inter)
		{
			this.interactable = inter;
			this.buttonIncrease.interactable = inter;
			this.buttonDecrease.interactable = inter;
		}

		// Token: 0x04002762 RID: 10082
		[SerializeField]
		private TextMeshProUGUI currentQuantityTxt;

		// Token: 0x04002763 RID: 10083
		[SerializeField]
		private Button buttonDecrease;

		// Token: 0x04002764 RID: 10084
		[SerializeField]
		private Button buttonIncrease;

		// Token: 0x04002765 RID: 10085
		[SerializeField]
		private bool isShowMaxNumber;

		// Token: 0x04002766 RID: 10086
		private int maxQuantity;

		// Token: 0x04002767 RID: 10087
		private int quantity;

		// Token: 0x04002768 RID: 10088
		private int limitQuantity;

		// Token: 0x04002769 RID: 10089
		private bool interactable = true;
	}
}
