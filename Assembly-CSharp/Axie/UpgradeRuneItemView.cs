using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CCC RID: 3276
	public class UpgradeRuneItemView : MonoBehaviour, ICollectionRuneView
	{
		// Token: 0x06007299 RID: 29337 RVA: 0x000FB888 File Offset: 0x000F9A88
		private void Awake()
		{
			this.View.SelectedBG.SafeActive(false);
			this.View.BtnSelect.SetClickListener(new UnityAction(this.OnClick_Select));
			this._btnUpgrade = new UpgradeRuneItemView.UpgradeButton
			{
				gameObject = this.View.BtnUpgrade.gameObject,
				button = this.View.BtnUpgrade,
				imageBG = this.View.BtnUpgrade.GetComponent<Image>(),
				text = this.View.BtnUpgrade.GetComponentInChildren<TMP_Text>()
			};
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x0600729A RID: 29338 RVA: 0x000FB920 File Offset: 0x000F9B20
		public UnityEvent<bool, ICollectionRuneView> SelecteEvent { get; } = new UnityEvent<bool, ICollectionRuneView>();

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x0600729B RID: 29339 RVA: 0x000FB928 File Offset: 0x000F9B28
		public ComponentLinker Linker
		{
			get
			{
				return this._linker;
			}
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x0600729C RID: 29340 RVA: 0x000FB930 File Offset: 0x000F9B30
		// (set) Token: 0x0600729D RID: 29341 RVA: 0x000FB938 File Offset: 0x000F9B38
		public RuneInfo RuneInfo { get; set; }

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600729E RID: 29342 RVA: 0x000FB941 File Offset: 0x000F9B41
		// (set) Token: 0x0600729F RID: 29343 RVA: 0x000FB94C File Offset: 0x000F9B4C
		public bool IsSelected
		{
			get
			{
				return this._selected;
			}
			set
			{
				this._selected = value;
				this.View.TxtSelect.SafeText(this._selected ? I2L.SafeGet("deselect", null, null) : I2L.SafeGet("select", null, null));
				this.View.SelectedBG.SafeActive(this._selected);
			}
		}

		// Token: 0x060072A0 RID: 29344 RVA: 0x000FB9A8 File Offset: 0x000F9BA8
		public void Setup(RuneInfo runeInfo)
		{
			if (runeInfo == null)
			{
				return;
			}
			this.RuneInfo = runeInfo;
			AssetDB assetDB = Locators.AssetDB;
			ItemInfo itemInfo = runeInfo.Item();
			this.View.TxtName.SafeText(itemInfo.LName());
			this.View.TxtDesc.SafeText(itemInfo.LDesc());
			TMP_Text txtSeason = this.View.TxtSeason;
			SeasonInfo seasonInfo = runeInfo.Season();
			txtSeason.SafeText(((seasonInfo != null) ? seasonInfo.LShortName() : null) ?? I2L.season_none);
			this.View.TxtRarity.SafeText(runeInfo.GetRarityText());
			this.View.ImgIcon.SafeSprite(itemInfo.GetSprite());
			this.View.ImgRarity.SafeSprite(itemInfo.GetRaritySprite());
			this.View.ImgClass.SafeSprite(runeInfo.@class.GetSprite());
			this.View.ImgRonin.SafeActive(itemInfo.isNft);
			this.View.ImgNonCraftable.SafeActive(!runeInfo.craftable);
			this.View.ImgUndisenchantable.SafeActive(!runeInfo.disenchantable);
			this.View.ImgStar.SafeSprite(assetDB.Get<Sprite>("rarity/" + runeInfo.starImg));
			this.View.ImgStar.SafeActive(this.View.ImgStar.sprite != null);
			this.View.ImgBG.SafeSprite(runeInfo.GetSeasonalBGSprite());
			this.View.TooltipSource.staticText = itemInfo.id;
			this.View.TxtSelect.SafeText(I2L.SafeGet("select", null, null));
		}

		// Token: 0x060072A1 RID: 29345 RVA: 0x000FBB60 File Offset: 0x000F9D60
		public void SetMassSelection(bool isMassSelection)
		{
			RuneInfo runeInfo = this.RuneInfo;
			UpgradeRuneInfo upgradeRuneInfo = (runeInfo != null) ? runeInfo.GetUpgradeInfo() : null;
			if (this.RuneInfo != null && upgradeRuneInfo != null)
			{
				int availableQuantity = this.RuneInfo.GetAvailableQuantity();
				bool flag = DateTime.UtcNow >= upgradeRuneInfo.unlockAt;
				bool active = (isMassSelection & availableQuantity > 0) && flag;
				this.View.BtnSelect.SafeActive(active);
				this._btnUpgrade.button.interactable = !isMassSelection;
				this._btnUpgrade.imageBG.enabled = !isMassSelection;
				return;
			}
			this.View.BtnSelect.SafeActive(false);
			this.View.BtnUpgrade.SafeActive(false);
		}

		// Token: 0x060072A2 RID: 29346 RVA: 0x000FBC0D File Offset: 0x000F9E0D
		private void OnClick_Select()
		{
			this.IsSelected = !this.IsSelected;
			this.SelecteEvent.Invoke(this.IsSelected, this);
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x060072A3 RID: 29347 RVA: 0x000FBC30 File Offset: 0x000F9E30
		public UpgradeRuneItemView.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new UpgradeRuneItemView.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04003002 RID: 12290
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003003 RID: 12291
		private UpgradeRuneItemView.UpgradeButton _btnUpgrade;

		// Token: 0x04003004 RID: 12292
		private bool _selected;

		// Token: 0x04003007 RID: 12295
		private UpgradeRuneItemView.LinkerView _view;

		// Token: 0x02000CCD RID: 3277
		private class UpgradeButton
		{
			// Token: 0x04003008 RID: 12296
			public GameObject gameObject;

			// Token: 0x04003009 RID: 12297
			public Button button;

			// Token: 0x0400300A RID: 12298
			public TMP_Text text;

			// Token: 0x0400300B RID: 12299
			public Image imageBG;
		}

		// Token: 0x02000CCE RID: 3278
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060072A6 RID: 29350 RVA: 0x000FBC64 File Offset: 0x000F9E64
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700137A RID: 4986
			// (get) Token: 0x060072A7 RID: 29351 RVA: 0x000FBC73 File Offset: 0x000F9E73
			public TextMeshProUGUI TxtName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x1700137B RID: 4987
			// (get) Token: 0x060072A8 RID: 29352 RVA: 0x000FBC81 File Offset: 0x000F9E81
			public TextMeshProUGUI TxtDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x1700137C RID: 4988
			// (get) Token: 0x060072A9 RID: 29353 RVA: 0x000FBC8F File Offset: 0x000F9E8F
			public TextMeshProUGUI TxtSeason
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x1700137D RID: 4989
			// (get) Token: 0x060072AA RID: 29354 RVA: 0x000FBC9D File Offset: 0x000F9E9D
			public TextMeshProUGUI TxtRarity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x1700137E RID: 4990
			// (get) Token: 0x060072AB RID: 29355 RVA: 0x000FBCAB File Offset: 0x000F9EAB
			public Image ImgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x1700137F RID: 4991
			// (get) Token: 0x060072AC RID: 29356 RVA: 0x000FBCB9 File Offset: 0x000F9EB9
			public Image ImgStar
			{
				get
				{
					return this._linker.UnsafeGet<Image>(5);
				}
			}

			// Token: 0x17001380 RID: 4992
			// (get) Token: 0x060072AD RID: 29357 RVA: 0x000FBCC7 File Offset: 0x000F9EC7
			public Image ImgRonin
			{
				get
				{
					return this._linker.UnsafeGet<Image>(6);
				}
			}

			// Token: 0x17001381 RID: 4993
			// (get) Token: 0x060072AE RID: 29358 RVA: 0x000FBCD5 File Offset: 0x000F9ED5
			public Image ImgNonCraftable
			{
				get
				{
					return this._linker.UnsafeGet<Image>(7);
				}
			}

			// Token: 0x17001382 RID: 4994
			// (get) Token: 0x060072AF RID: 29359 RVA: 0x000FBCE3 File Offset: 0x000F9EE3
			public Image ImgUndisenchantable
			{
				get
				{
					return this._linker.UnsafeGet<Image>(8);
				}
			}

			// Token: 0x17001383 RID: 4995
			// (get) Token: 0x060072B0 RID: 29360 RVA: 0x000FBCF1 File Offset: 0x000F9EF1
			public Image ImgRarity
			{
				get
				{
					return this._linker.UnsafeGet<Image>(9);
				}
			}

			// Token: 0x17001384 RID: 4996
			// (get) Token: 0x060072B1 RID: 29361 RVA: 0x000FBD00 File Offset: 0x000F9F00
			public Image ImgBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(10);
				}
			}

			// Token: 0x17001385 RID: 4997
			// (get) Token: 0x060072B2 RID: 29362 RVA: 0x000FBD0F File Offset: 0x000F9F0F
			public Image ImgClass
			{
				get
				{
					return this._linker.UnsafeGet<Image>(11);
				}
			}

			// Token: 0x17001386 RID: 4998
			// (get) Token: 0x060072B3 RID: 29363 RVA: 0x000FBD1E File Offset: 0x000F9F1E
			public TooltipSource TooltipSource
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(12);
				}
			}

			// Token: 0x17001387 RID: 4999
			// (get) Token: 0x060072B4 RID: 29364 RVA: 0x000FBD2D File Offset: 0x000F9F2D
			public UIGrayScale GrayscaleControl
			{
				get
				{
					return this._linker.UnsafeGet<UIGrayScale>(13);
				}
			}

			// Token: 0x17001388 RID: 5000
			// (get) Token: 0x060072B5 RID: 29365 RVA: 0x000FBD3C File Offset: 0x000F9F3C
			public Button BtnUpgrade
			{
				get
				{
					return this._linker.UnsafeGet<Button>(14);
				}
			}

			// Token: 0x17001389 RID: 5001
			// (get) Token: 0x060072B6 RID: 29366 RVA: 0x000FBD4B File Offset: 0x000F9F4B
			public TextMeshProUGUI TxtUpgrade
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(15);
				}
			}

			// Token: 0x1700138A RID: 5002
			// (get) Token: 0x060072B7 RID: 29367 RVA: 0x000FBD5A File Offset: 0x000F9F5A
			public TextMeshProUGUI TxtQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(16);
				}
			}

			// Token: 0x1700138B RID: 5003
			// (get) Token: 0x060072B8 RID: 29368 RVA: 0x000FBD69 File Offset: 0x000F9F69
			public RectTransform TfNewBadge
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(17);
				}
			}

			// Token: 0x1700138C RID: 5004
			// (get) Token: 0x060072B9 RID: 29369 RVA: 0x000FBD78 File Offset: 0x000F9F78
			public TooltipSource TooltipUpgrade
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(18);
				}
			}

			// Token: 0x1700138D RID: 5005
			// (get) Token: 0x060072BA RID: 29370 RVA: 0x000FBD87 File Offset: 0x000F9F87
			public Image SelectedBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(19);
				}
			}

			// Token: 0x1700138E RID: 5006
			// (get) Token: 0x060072BB RID: 29371 RVA: 0x000FBD96 File Offset: 0x000F9F96
			public Button BtnSelect
			{
				get
				{
					return this._linker.UnsafeGet<Button>(20);
				}
			}

			// Token: 0x1700138F RID: 5007
			// (get) Token: 0x060072BC RID: 29372 RVA: 0x000FBDA5 File Offset: 0x000F9FA5
			public TextMeshProUGUI TxtSelect
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(21);
				}
			}

			// Token: 0x0400300C RID: 12300
			private ComponentLinker _linker;
		}
	}
}
