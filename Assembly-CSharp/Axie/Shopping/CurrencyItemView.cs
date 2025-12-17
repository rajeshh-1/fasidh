using System;
using System.Collections;
using System.Linq;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012C3 RID: 4803
	public class CurrencyItemView : MonoBehaviour, IItemView
	{
		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x06008CC6 RID: 36038 RVA: 0x0014D172 File Offset: 0x0014B372
		// (set) Token: 0x06008CC7 RID: 36039 RVA: 0x0014D17A File Offset: 0x0014B37A
		public ItemInfo Item { get; private set; }

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x06008CC8 RID: 36040 RVA: 0x0014D183 File Offset: 0x0014B383
		// (set) Token: 0x06008CC9 RID: 36041 RVA: 0x0014D18B File Offset: 0x0014B38B
		public string itemId
		{
			get
			{
				return this._itemId;
			}
			set
			{
				if (this._itemId != value)
				{
					this._itemId = value;
					this._firstLoad = false;
				}
			}
		}

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x06008CCA RID: 36042 RVA: 0x0014D1A9 File Offset: 0x0014B3A9
		// (set) Token: 0x06008CCB RID: 36043 RVA: 0x0014D1B1 File Offset: 0x0014B3B1
		public bool Animated { get; set; }

		// Token: 0x06008CCC RID: 36044 RVA: 0x0014D1BA File Offset: 0x0014B3BA
		private void OnEnable()
		{
			this.Load();
			base.StopCoroutine(this.Update20());
			base.StartCoroutine(this.Update20());
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanged));
		}

		// Token: 0x06008CCD RID: 36045 RVA: 0x0014D1EC File Offset: 0x0014B3EC
		private void OnDisable()
		{
			base.StopCoroutine(this.Update20());
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanged));
		}

		// Token: 0x06008CCE RID: 36046 RVA: 0x0014D20B File Offset: 0x0014B40B
		private void Awake()
		{
			if (this._btnAdd != null)
			{
				this._btnAdd.onClick.AddListener(new UnityAction(this.OnClick));
			}
		}

		// Token: 0x06008CCF RID: 36047 RVA: 0x0014D237 File Offset: 0x0014B437
		private void Start()
		{
			this.Load();
		}

		// Token: 0x06008CD0 RID: 36048 RVA: 0x0014D23F File Offset: 0x0014B43F
		private void Update()
		{
			if (!this._firstLoad)
			{
				this.Load();
			}
		}

		// Token: 0x06008CD1 RID: 36049 RVA: 0x0014D24F File Offset: 0x0014B44F
		private IEnumerator Update20()
		{
			WaitForSeconds wait = new WaitForSeconds(0.05f);
			while (base.gameObject.activeInHierarchy)
			{
				if (Mathf.Abs(this._accelQuantity - (float)this._quantity) > 1f)
				{
					float num = ((float)this._quantity - this._accelQuantity) * this._accelerateSpeed;
					this._accelQuantity += num;
					if (num > 0f && this._accelQuantity > (float)this._quantity)
					{
						this._accelQuantity = (float)this._quantity;
					}
					else if (num < 0f && this._accelQuantity < (float)this._quantity)
					{
						this._accelQuantity = (float)this._quantity;
					}
				}
				else
				{
					this._accelQuantity = (float)this._quantity;
				}
				this._txtQuantity.SafeText((int)this._accelQuantity);
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06008CD2 RID: 36050 RVA: 0x0014D260 File Offset: 0x0014B460
		private void OnClick()
		{
			if (this._uri.IsOk())
			{
				if (this._uri.StartsWith("http"))
				{
					Application.OpenURL(this._uri);
					return;
				}
				if (this._uri.StartsWith("Panel:") || this._uri.StartsWith("View:"))
				{
					Main.GoToFeaturePath(this._uri);
				}
			}
		}

		// Token: 0x06008CD3 RID: 36051 RVA: 0x0014D2C7 File Offset: 0x0014B4C7
		[Button]
		public void SetQuantity(int n)
		{
			this._quantity = n;
		}

		// Token: 0x06008CD4 RID: 36052 RVA: 0x0014D2D0 File Offset: 0x0014B4D0
		public void Load()
		{
			if (!this.itemId.IsOk())
			{
				return;
			}
			Env.CurrencyStore currencyStore = HttpConstants.Current.currencyStores.FirstOrDefault((Env.CurrencyStore e) => e.itemId == this._itemId);
			this._uri = ((currencyStore != null) ? currencyStore.uri : "");
			UserItem userItem = GameServerAPI.UserItems.Find(this.itemId);
			this._quantity = ((userItem != null) ? userItem.quantity : 0);
			if (!this.Animated)
			{
				this._accelQuantity = (float)this._quantity;
				this._txtQuantity.SafeText((int)this._accelQuantity);
			}
			if (!this._firstLoad)
			{
				ItemInfo item;
				Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(this.itemId, out item);
				this.Item = item;
				if (this.Item != null)
				{
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.Item.image, delegate(string s, Sprite sprite)
					{
						this._imgIcon.sprite = sprite;
					}, null);
				}
			}
			this._btnAdd.SafeEnable(this._uri.IsOk());
			this._imgAdd.SafeActive(this._uri.IsOk());
			this._firstLoad = true;
		}

		// Token: 0x06008CD5 RID: 36053 RVA: 0x0014D3F1 File Offset: 0x0014B5F1
		private void OnUserItemChanged(UserItemsData oldData, UserItemsData newData)
		{
			if (oldData.Find(this.itemId) != null)
			{
				this.Load();
			}
		}

		// Token: 0x0400433B RID: 17211
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x0400433C RID: 17212
		[SerializeField]
		private TextMeshProUGUI _txtQuantity;

		// Token: 0x0400433D RID: 17213
		[SerializeField]
		private Button _btnAdd;

		// Token: 0x0400433E RID: 17214
		[SerializeField]
		private Image _imgAdd;

		// Token: 0x0400433F RID: 17215
		[SerializeField]
		[Range(0.2f, 1f)]
		private float _accelerateSpeed = 0.4f;

		// Token: 0x04004340 RID: 17216
		private bool _firstLoad;

		// Token: 0x04004341 RID: 17217
		private int _quantity;

		// Token: 0x04004342 RID: 17218
		private float _accelQuantity;

		// Token: 0x04004343 RID: 17219
		private string _itemId = "";

		// Token: 0x04004344 RID: 17220
		private string _uri = "";
	}
}
