using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B38 RID: 2872
	public class ItemView_Potion : MonoBehaviour, IItemView, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x06006A62 RID: 27234 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06006A63 RID: 27235 RVA: 0x000DEBFE File Offset: 0x000DCDFE
		public ItemInfo Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06006A64 RID: 27236 RVA: 0x000DEC06 File Offset: 0x000DCE06
		public UserItem UserItem
		{
			get
			{
				return this._userItem;
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06006A65 RID: 27237 RVA: 0x000DEC0E File Offset: 0x000DCE0E
		public int UsableQuantity
		{
			get
			{
				return this._usableQuantity;
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06006A66 RID: 27238 RVA: 0x000DEC16 File Offset: 0x000DCE16
		public UnityEvent<ItemView_Potion> ClickedEvent { get; } = new UnityEvent<ItemView_Potion>();

		// Token: 0x06006A67 RID: 27239 RVA: 0x000DEC20 File Offset: 0x000DCE20
		public void Setup(ItemInfo item, UserItem userItem, PotionInfo potion)
		{
			this._userItem = userItem;
			this._item = item;
			this._potion = potion;
			this.SetItemIcon(this._imgIcon);
			this.SetItemRarity(this._imgRarity);
			this.SetItemType(this._imgType);
			this.SetItemQuantity(this._txtQuantity, userItem.quantity);
			this._capacity = potion.capacity;
			this._usedQuantity = 0;
			this._txtQuantity2.SafeText(string.Format("{0}/{1}", this._usedQuantity, this._capacity));
			this._grayScale.SetGrayscaleForce((this._userItem.quantity > 0) ? 0f : 1f);
			this._txtQuantity2.SafeActive(this._capacity > 0);
			if (this._capacity > 0)
			{
				int a = this._capacity - this._usedQuantity;
				this._usableQuantity = Mathf.Min(a, this._userItem.quantity);
				return;
			}
			this._usableQuantity = this._userItem.quantity;
		}

		// Token: 0x06006A68 RID: 27240 RVA: 0x000DED2F File Offset: 0x000DCF2F
		public void SetSelected(bool selected)
		{
			this._selected.SafeActive(selected);
		}

		// Token: 0x06006A69 RID: 27241 RVA: 0x000DED3D File Offset: 0x000DCF3D
		public void OnPointerClick(PointerEventData eventData)
		{
			this.ClickedEvent.Invoke(this);
		}

		// Token: 0x04002A9F RID: 10911
		[SerializeField]
		private RectTransform _selected;

		// Token: 0x04002AA0 RID: 10912
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x04002AA1 RID: 10913
		[SerializeField]
		private TMP_Text _txtQuantity;

		// Token: 0x04002AA2 RID: 10914
		[SerializeField]
		private Image _imgType;

		// Token: 0x04002AA3 RID: 10915
		[SerializeField]
		private Image _imgRarity;

		// Token: 0x04002AA4 RID: 10916
		[SerializeField]
		private TMP_Text _txtQuantity2;

		// Token: 0x04002AA5 RID: 10917
		[SerializeField]
		private UIGrayScale _grayScale;

		// Token: 0x04002AA6 RID: 10918
		private ItemInfo _item;

		// Token: 0x04002AA7 RID: 10919
		private UserItem _userItem;

		// Token: 0x04002AA8 RID: 10920
		private PotionInfo _potion;

		// Token: 0x04002AA9 RID: 10921
		private int _capacity;

		// Token: 0x04002AAA RID: 10922
		private int _usedQuantity;

		// Token: 0x04002AAB RID: 10923
		private int _usableQuantity;
	}
}
