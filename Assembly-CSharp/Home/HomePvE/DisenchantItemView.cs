using System;
using Axie;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x02000179 RID: 377
	public class DisenchantItemView : MonoBehaviour, IItemView
	{
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0001BF5F File Offset: 0x0001A15F
		public ItemInfo Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0001BF68 File Offset: 0x0001A168
		public virtual void Setup(ItemInfo item)
		{
			this._item = item;
			this._txtName.SafeText(item.LName());
			this._imgBlockchain.SafeActive(item.isNft);
			DisenchantItemView.SetItemImage(this._imgIcon, item);
			DisenchantItemView.SetItemRarity(this._imgRarity, item);
			DisenchantItemView.CheckLockScholar(this._lockScholar, item, true);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0001BFC3 File Offset: 0x0001A1C3
		public void ShowEquipped(bool isEquipped)
		{
			this._equipped.SafeActive(isEquipped);
			this._grayscale.SetGrayscaleForce((float)(isEquipped ? 1 : 0));
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0001BFE4 File Offset: 0x0001A1E4
		public void SetSeason(SeasonInfo season)
		{
			this._txtSeason.SafeText((season == null) ? I2L.season_none : season.LShortName());
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0001C001 File Offset: 0x0001A201
		public void SetSeasonColor(Color color)
		{
			this._txtSeason.color = color;
			if (this._imgBlockchain != null)
			{
				this._imgBlockchain.color = color;
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0001C02C File Offset: 0x0001A22C
		[Obsolete]
		public void SetupBackground(int seasonId)
		{
			string address = string.Format("item-bg/season-{0}", Mathf.Max(0, seasonId));
			Sprite sprite = Locator<AssetDB>.Instance.Get<Sprite>(address);
			this._imgBackround.SafeSprite(sprite);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0001C068 File Offset: 0x0001A268
		public void SetupBackground(Sprite spr)
		{
			this._imgBackround.SafeSprite(spr);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0001C078 File Offset: 0x0001A278
		public static void SetItemImage(Image image, ItemInfo item)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(item.image, delegate(string s, Sprite sprite)
			{
				image.SafeSprite(sprite);
			}, null);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0001C0B0 File Offset: 0x0001A2B0
		public static void SetItemRarity(Image image, ItemInfo item)
		{
			Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("rarity/{0}.png", item.rarity));
			if (sprite == null)
			{
				sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/Common.png");
			}
			image.SafeSprite(sprite);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0001C0FD File Offset: 0x0001A2FD
		public static void CheckLockScholar(GameObject lockScholar, ItemInfo item, bool enable)
		{
			if (!enable)
			{
				lockScholar.SafeActive(false);
				return;
			}
			if (item == null)
			{
				return;
			}
			lockScholar.SafeActive(item.isNft && GameServerAPI.LoginState.payload.isScholar);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0001C12E File Offset: 0x0001A32E
		public static void SetClassImage(Image image, AxieClass cls)
		{
			image.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", cls)));
		}

		// Token: 0x040005D6 RID: 1494
		[SerializeField]
		protected Image _imgIcon;

		// Token: 0x040005D7 RID: 1495
		[SerializeField]
		protected TMP_Text _txtName;

		// Token: 0x040005D8 RID: 1496
		[SerializeField]
		protected GameObject _lockScholar;

		// Token: 0x040005D9 RID: 1497
		[SerializeField]
		protected Image _imgRarity;

		// Token: 0x040005DA RID: 1498
		[SerializeField]
		protected Image _imgBlockchain;

		// Token: 0x040005DB RID: 1499
		[SerializeField]
		protected Transform _equipped;

		// Token: 0x040005DC RID: 1500
		[SerializeField]
		protected UIGrayScale _grayscale;

		// Token: 0x040005DD RID: 1501
		[SerializeField]
		protected Image _imgClass;

		// Token: 0x040005DE RID: 1502
		[SerializeField]
		protected Image _imgStar;

		// Token: 0x040005DF RID: 1503
		[SerializeField]
		protected TMP_Text _txtSeason;

		// Token: 0x040005E0 RID: 1504
		[SerializeField]
		protected Image _imgBackround;

		// Token: 0x040005E1 RID: 1505
		private ItemInfo _item;
	}
}
