using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.LevelReward
{
	// Token: 0x02001300 RID: 4864
	public class ItemView_Reward : MonoBehaviour
	{
		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x06008E21 RID: 36385 RVA: 0x00151B2D File Offset: 0x0014FD2D
		// (set) Token: 0x06008E22 RID: 36386 RVA: 0x00151B35 File Offset: 0x0014FD35
		public ProgressionRewardData data { get; private set; }

		// Token: 0x06008E23 RID: 36387 RVA: 0x00151B3E File Offset: 0x0014FD3E
		protected virtual void Awake()
		{
			this.grayscale = base.GetComponent<UIGrayScale>();
		}

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x06008E24 RID: 36388 RVA: 0x00151B4C File Offset: 0x0014FD4C
		public RectTransform Transform
		{
			get
			{
				return (RectTransform)base.transform;
			}
		}

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x06008E25 RID: 36389 RVA: 0x00151B59 File Offset: 0x0014FD59
		public Rect Rect
		{
			get
			{
				return this.Transform.rect;
			}
		}

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x06008E26 RID: 36390 RVA: 0x00151B66 File Offset: 0x0014FD66
		public Vector3 Position
		{
			get
			{
				return this.Transform.position;
			}
		}

		// Token: 0x06008E27 RID: 36391 RVA: 0x00151B74 File Offset: 0x0014FD74
		public void Setup(ProgressionRewardData levelReward)
		{
			if (levelReward == null)
			{
				return;
			}
			this.data = levelReward;
			ItemPackInfo itemPackInfo = this.data.expLevel.ItemPack();
			List<ItemPackEntry> list = new List<ItemPackEntry>();
			if (itemPackInfo != null)
			{
				list.AddRange(itemPackInfo.GetGuaranteedEntries());
			}
			if (list.Count == 0)
			{
				Log.Error("UserItems count is 0, packId: " + this.data.expLevel.reward, null);
			}
			this.OnSetup(itemPackInfo, list);
			this.RebuildLayout_ForChildren((RectTransform)base.transform, null);
		}

		// Token: 0x06008E28 RID: 36392 RVA: 0x00151BF4 File Offset: 0x0014FDF4
		protected virtual void OnSetup(ItemPackInfo packInfo, List<ItemPackEntry> rewardEntries)
		{
			this.txtRequiredLevel.SafeText(this.data.expLevel.level);
			int level = GameServerAPI.ProfileState.level;
			bool flag = this.data.expLevel.level > level;
			this.claimableObject.SafeActive(!this.data.userRewardData.isClaimed && this.data.expLevel.level <= level);
			this.claimedObject.SafeActive(this.data.userRewardData.isClaimed);
			UIGrayScale uigrayScale = this.grayscale;
			if (uigrayScale != null)
			{
				uigrayScale.SetGrayscaleForce((float)(flag ? 1 : 0));
			}
			if (rewardEntries.Count > 0)
			{
				ItemPackEntry itemPackEntry = rewardEntries[0];
				ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(itemPackEntry.itemId);
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(itemInfo.image, delegate(string s, Sprite sprite)
				{
					this.imgIcon.SafeSprite(sprite);
				}, null);
				ItemType itemType = itemInfo.itemType;
				if (itemType != ItemType.Feature)
				{
					if (itemType - ItemType.Avatar <= 2)
					{
						this.txtQuantity.SafeActive(true);
						this.txtQuantity.SafeText(itemInfo.itemType.ToString().ToLower());
					}
					else
					{
						this.txtQuantity.SafeActive(true);
						this.txtQuantity.SafeText("x" + itemPackEntry.minQuantity.Format());
					}
				}
				else
				{
					this.txtQuantity.SafeActive(true);
					this.txtQuantity.SafeText(itemInfo.LName());
				}
			}
			else
			{
				this.txtQuantity.SafeText("");
				this.imgIcon.sprite = null;
			}
			if (rewardEntries.Count > 1)
			{
				if (packInfo != null)
				{
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(packInfo.image, delegate(string s, Sprite sprite)
					{
						this.imgIcon.sprite = sprite;
					}, null);
				}
				else
				{
					this.imgIcon.sprite = null;
				}
				this.txtQuantity.SafeActive(false);
			}
		}

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x06008E29 RID: 36393 RVA: 0x00151DE1 File Offset: 0x0014FFE1
		// (set) Token: 0x06008E2A RID: 36394 RVA: 0x00151DE9 File Offset: 0x0014FFE9
		public UnityEvent<ItemView_Reward> OnClicked { get; private set; } = new UnityEvent<ItemView_Reward>();

		// Token: 0x06008E2B RID: 36395 RVA: 0x00151DF2 File Offset: 0x0014FFF2
		public void OnClick()
		{
			this.OnClicked.Invoke(this);
		}

		// Token: 0x06008E2C RID: 36396 RVA: 0x00151E00 File Offset: 0x00150000
		private void OnValidate()
		{
			this.selected = this._selected;
		}

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x06008E2D RID: 36397 RVA: 0x00151E0E File Offset: 0x0015000E
		// (set) Token: 0x06008E2E RID: 36398 RVA: 0x00151E16 File Offset: 0x00150016
		public bool selected
		{
			get
			{
				return this._selected;
			}
			set
			{
				this._selected = value;
				this.selectedObject.SafeActive(value);
			}
		}

		// Token: 0x04004439 RID: 17465
		public Image imgIcon;

		// Token: 0x0400443A RID: 17466
		public TextMeshProUGUI txtRequiredLevel;

		// Token: 0x0400443B RID: 17467
		public TextMeshProUGUI txtQuantity;

		// Token: 0x0400443C RID: 17468
		public GameObject claimableObject;

		// Token: 0x0400443D RID: 17469
		public GameObject claimedObject;

		// Token: 0x0400443E RID: 17470
		public GameObject selectedObject;

		// Token: 0x0400443F RID: 17471
		private UIGrayScale grayscale;

		// Token: 0x04004442 RID: 17474
		[SerializeField]
		private bool _selected;
	}
}
