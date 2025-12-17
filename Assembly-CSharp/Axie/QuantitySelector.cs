using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AB9 RID: 2745
	public class QuantitySelector : MonoBehaviour
	{
		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x060067A6 RID: 26534 RVA: 0x000D520E File Offset: 0x000D340E
		// (set) Token: 0x060067A7 RID: 26535 RVA: 0x000D5216 File Offset: 0x000D3416
		public int quantity { get; private set; }

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x060067A8 RID: 26536 RVA: 0x000D521F File Offset: 0x000D341F
		// (set) Token: 0x060067A9 RID: 26537 RVA: 0x000D5227 File Offset: 0x000D3427
		public int maxQuantity { get; private set; }

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x060067AA RID: 26538 RVA: 0x000D5230 File Offset: 0x000D3430
		// (set) Token: 0x060067AB RID: 26539 RVA: 0x000D5238 File Offset: 0x000D3438
		public int correctQuantity { get; private set; }

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x060067AC RID: 26540 RVA: 0x000D5241 File Offset: 0x000D3441
		// (set) Token: 0x060067AD RID: 26541 RVA: 0x000D5249 File Offset: 0x000D3449
		public int minQuantity { get; private set; }

		// Token: 0x060067AE RID: 26542 RVA: 0x000D5254 File Offset: 0x000D3454
		private void Start()
		{
			if (this.inputQuantity != null)
			{
				this.inputQuantity.onValueChanged.RemoveAllListeners();
				this.inputQuantity.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
				this.inputQuantity.onEndEdit.RemoveAllListeners();
				this.inputQuantity.onEndEdit.AddListener(new UnityAction<string>(this.OnInputEnded));
			}
		}

		// Token: 0x060067AF RID: 26543 RVA: 0x000D52C8 File Offset: 0x000D34C8
		public void Setup(int _quantity, int _minQuantity, int _maxQuantity, int _correctQuantity, bool notify = false)
		{
			this.quantity = Mathf.Clamp(_quantity, _minQuantity, _maxQuantity);
			this.maxQuantity = _maxQuantity;
			this.minQuantity = _minQuantity;
			this.correctQuantity = _correctQuantity;
			if (this.minQuantity > this.maxQuantity || this.quantity > this.maxQuantity || this.quantity < this.minQuantity)
			{
				this.minQuantity = 0;
				this.quantity = 1;
				this.maxQuantity = 1;
				return;
			}
			this.Refresh();
			if (notify)
			{
				UnityEvent<int> unityEvent = this.onChange;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke(this.quantity);
			}
		}

		// Token: 0x060067B0 RID: 26544 RVA: 0x000D535C File Offset: 0x000D355C
		private void Refresh()
		{
			this.tmpQuantity.SafeText(this.quantity);
			this.inputQuantity.SetTextWithoutNotify(this.quantity.ToString());
			this.buttonMax.SafeInteractable(this.quantity < this.maxQuantity);
			this.buttonCorrect.SafeInteractable(this.quantity != this.correctQuantity);
			this.buttonInc.SafeInteractable(this.quantity < this.maxQuantity);
			this.buttonDec.SafeInteractable(this.quantity > this.minQuantity);
		}

		// Token: 0x060067B1 RID: 26545 RVA: 0x000D53FF File Offset: 0x000D35FF
		public void SetCurrentQuantity(int value)
		{
			this.quantity = value;
			this.Refresh();
			UnityEvent<int> unityEvent = this.onChange;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this.quantity);
		}

		// Token: 0x060067B2 RID: 26546 RVA: 0x000D5424 File Offset: 0x000D3624
		public void OnClickIncrease()
		{
			if (this.quantity < this.maxQuantity)
			{
				int quantity = this.quantity;
				this.quantity = quantity + 1;
				this.Refresh();
				UnityEvent<int> unityEvent = this.onChange;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke(this.quantity);
			}
		}

		// Token: 0x060067B3 RID: 26547 RVA: 0x000D546C File Offset: 0x000D366C
		public void OnClickDecrease()
		{
			if (this.quantity > this.minQuantity)
			{
				int quantity = this.quantity;
				this.quantity = quantity - 1;
				this.Refresh();
				UnityEvent<int> unityEvent = this.onChange;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke(this.quantity);
			}
		}

		// Token: 0x060067B4 RID: 26548 RVA: 0x000D54B3 File Offset: 0x000D36B3
		public void OnClickMax()
		{
			this.quantity = this.maxQuantity;
			this.Refresh();
			UnityEvent<int> unityEvent = this.onChange;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this.quantity);
		}

		// Token: 0x060067B5 RID: 26549 RVA: 0x000D54DD File Offset: 0x000D36DD
		public void OnClickCorrect()
		{
			this.quantity = Mathf.Clamp(this.correctQuantity, this.minQuantity, this.maxQuantity);
			this.Refresh();
			UnityEvent<int> unityEvent = this.onChange;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this.quantity);
		}

		// Token: 0x060067B6 RID: 26550 RVA: 0x000D5518 File Offset: 0x000D3718
		private void OnInputEnded(string text)
		{
			if (text.IsNullOrEmpty())
			{
				this.inputQuantity.SafeText(this.minQuantity);
			}
		}

		// Token: 0x060067B7 RID: 26551 RVA: 0x000D5538 File Offset: 0x000D3738
		private void OnInputChanged(string text)
		{
			if (text.IsNullOrEmpty())
			{
				return;
			}
			int num;
			if (!int.TryParse(text, out num))
			{
				this.inputQuantity.SafeText(this.quantity);
				return;
			}
			if (num >= this.minQuantity && num <= this.maxQuantity)
			{
				this.quantity = num;
				this.Refresh();
				UnityEvent<int> unityEvent = this.onChange;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke(this.quantity);
				return;
			}
			else
			{
				if (num < this.minQuantity)
				{
					this.inputQuantity.SafeText(this.minQuantity);
					return;
				}
				if (num > this.maxQuantity)
				{
					this.inputQuantity.SafeText(this.maxQuantity);
					return;
				}
				this.inputQuantity.SafeText(this.quantity);
				return;
			}
		}

		// Token: 0x040028CD RID: 10445
		public UnityEvent<int> onChange;

		// Token: 0x040028CE RID: 10446
		public Button buttonInc;

		// Token: 0x040028CF RID: 10447
		public Button buttonDec;

		// Token: 0x040028D0 RID: 10448
		public Button buttonMax;

		// Token: 0x040028D1 RID: 10449
		public Button buttonCorrect;

		// Token: 0x040028D2 RID: 10450
		public TextMeshProUGUI tmpQuantity;

		// Token: 0x040028D3 RID: 10451
		public TMP_InputField inputQuantity;
	}
}
