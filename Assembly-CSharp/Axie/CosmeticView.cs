using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BAD RID: 2989
	public class CosmeticView : MonoBehaviour
	{
		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06006CB4 RID: 27828 RVA: 0x000E5AAA File Offset: 0x000E3CAA
		// (set) Token: 0x06006CB5 RID: 27829 RVA: 0x000E5AB2 File Offset: 0x000E3CB2
		public Sprite sprite { get; set; }

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06006CB6 RID: 27830 RVA: 0x000E5ABB File Offset: 0x000E3CBB
		// (set) Token: 0x06006CB7 RID: 27831 RVA: 0x000E5AC3 File Offset: 0x000E3CC3
		public GameObject animatedSprite { get; set; }

		// Token: 0x06006CB8 RID: 27832 RVA: 0x000E5ACC File Offset: 0x000E3CCC
		private void Awake()
		{
			this.tooltipSource.type = TooltipType.Cosmetic;
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06006CBA RID: 27834 RVA: 0x000E5AF3 File Offset: 0x000E3CF3
		// (set) Token: 0x06006CB9 RID: 27833 RVA: 0x000E5ADE File Offset: 0x000E3CDE
		public bool IsLock
		{
			get
			{
				return this.isLock;
			}
			set
			{
				this.isLock = value;
				this.SetGrayScale(this.isLock);
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (set) Token: 0x06006CBB RID: 27835 RVA: 0x000E5AFB File Offset: 0x000E3CFB
		public bool ShowFavorite
		{
			set
			{
				this.tglFavorite.SafeActive(value);
			}
		}

		// Token: 0x06006CBC RID: 27836 RVA: 0x000E5B0C File Offset: 0x000E3D0C
		public void Setup(string image, string animatedImage, string name, Rarity rarity)
		{
			this._animatedImage = animatedImage;
			if (animatedImage.IsOk())
			{
				this.LoadAnimatedSprite(animatedImage, image);
			}
			else
			{
				this.LoadSprite(image);
			}
			this.selectedGO.SafeActive(false);
			Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("rarity/{0}.png", rarity));
			if (sprite == null)
			{
				sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/Common.png");
			}
			this.imgRare.SafeSprite(sprite);
			this.txtName.text = name;
			CosmeticView.RarityVisualInfo rarityVisualInfo = this.rarityVisualInfos.Find((CosmeticView.RarityVisualInfo info) => info.rarity.ToLower() == rarity.ToString().ToLower());
			if (rarityVisualInfo != null)
			{
				this.textColor = rarityVisualInfo.textColor;
				this.txtName.color = this.textColor;
			}
		}

		// Token: 0x06006CBD RID: 27837 RVA: 0x000E5BDC File Offset: 0x000E3DDC
		public void Release()
		{
			if (this.animatedSprite != null)
			{
				UnityEngine.Object.Destroy(this.animatedSprite);
				this.animatedSprite = null;
			}
			this.imgAvatar.enabled = true;
		}

		// Token: 0x06006CBE RID: 27838 RVA: 0x000E5C0C File Offset: 0x000E3E0C
		private void LoadAnimatedSprite(string animatedPrefab, string fallbackImage)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(animatedPrefab, delegate(string address, GameObject prefab)
			{
				if (this._animatedImage != animatedPrefab)
				{
					return;
				}
				if (prefab != null)
				{
					if (this.animatedSprite == null)
					{
						this.animatedSprite = UnityEngine.Object.Instantiate<GameObject>(prefab, this.imgAvatar.transform);
					}
					else if (this.animatedSprite.name != prefab.name)
					{
						UnityEngine.Object.Destroy(this.animatedSprite);
						this.animatedSprite = UnityEngine.Object.Instantiate<GameObject>(prefab, this.imgAvatar.transform);
					}
					this.animatedSprite.transform.localScale = this.imgAvatar.transform.localScale;
					this.animatedSprite.name = prefab.name;
					this.imgAvatar.enabled = false;
					SkeletonGraphic componentInChildren = this.animatedSprite.GetComponentInChildren<SkeletonGraphic>();
					if (componentInChildren != null)
					{
						this.spineNormalMat = componentInChildren.material;
					}
					this.SetSpineGrayscale(this.isLock);
					return;
				}
				this.LoadSprite(fallbackImage);
			}, null);
		}

		// Token: 0x06006CBF RID: 27839 RVA: 0x000E5C51 File Offset: 0x000E3E51
		private void LoadSprite(string image)
		{
			this.imgAvatar.enabled = true;
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(image, delegate(string s, Sprite sprite1)
			{
				this.sprite = sprite1;
				this.imgAvatar.SafeSprite(sprite1);
			}, null);
		}

		// Token: 0x06006CC0 RID: 27840 RVA: 0x000E5C78 File Offset: 0x000E3E78
		private void SetGrayScale(bool isGrayscale)
		{
			this.lockGO.SafeActive(isGrayscale);
			this.uiGrayScale.SetGrayscaleForce((float)(isGrayscale ? 1 : 0));
			this.txtName.color = (isGrayscale ? this.grayscaleTextColor : this.textColor);
			this.SetSpineGrayscale(isGrayscale);
		}

		// Token: 0x06006CC1 RID: 27841 RVA: 0x000E5CC8 File Offset: 0x000E3EC8
		private void SetSpineGrayscale(bool isGrayscale)
		{
			if (this.animatedSprite == null)
			{
				return;
			}
			SkeletonGraphic componentInChildren = this.animatedSprite.GetComponentInChildren<SkeletonGraphic>();
			if (componentInChildren == null)
			{
				return;
			}
			componentInChildren.material = (isGrayscale ? this.spineGrayscaleMat : this.spineNormalMat);
		}

		// Token: 0x06006CC2 RID: 27842 RVA: 0x000E5D11 File Offset: 0x000E3F11
		public void OnClick()
		{
			if (this.IsLock)
			{
				return;
			}
			UnityEvent<CosmeticView> unityEvent = this.onSelect;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this);
		}

		// Token: 0x06006CC3 RID: 27843 RVA: 0x000E5D2D File Offset: 0x000E3F2D
		public bool IsFavorite()
		{
			return this.tglFavorite.isOn;
		}

		// Token: 0x06006CC4 RID: 27844 RVA: 0x000E5D3A File Offset: 0x000E3F3A
		public void SetFavorite(bool isOn)
		{
			this.tglFavorite.isOn = isOn;
		}

		// Token: 0x06006CC5 RID: 27845 RVA: 0x000E5D48 File Offset: 0x000E3F48
		public void SetSelected(bool isOn)
		{
			this.selectedGO.SafeActive(isOn);
		}

		// Token: 0x06006CC6 RID: 27846 RVA: 0x000E5D56 File Offset: 0x000E3F56
		public void SetNoticeNew(bool isNew)
		{
			this.noticeNewGO.SafeActive(isNew);
		}

		// Token: 0x06006CC7 RID: 27847 RVA: 0x000E5D64 File Offset: 0x000E3F64
		public void SetQuantity(int quantity)
		{
			this.textQuantity.SafeText(quantity);
			this.quantityGO.SafeActive(quantity > 1);
		}

		// Token: 0x04002BD8 RID: 11224
		[SerializeField]
		private List<CosmeticView.RarityVisualInfo> rarityVisualInfos;

		// Token: 0x04002BD9 RID: 11225
		[SerializeField]
		private Color grayscaleTextColor;

		// Token: 0x04002BDA RID: 11226
		[SerializeField]
		private Image imgAvatar;

		// Token: 0x04002BDB RID: 11227
		[SerializeField]
		private TextMeshProUGUI txtName;

		// Token: 0x04002BDC RID: 11228
		[SerializeField]
		private Image imgRare;

		// Token: 0x04002BDD RID: 11229
		[SerializeField]
		private GameObject selectedGO;

		// Token: 0x04002BDE RID: 11230
		[SerializeField]
		private GameObject lockGO;

		// Token: 0x04002BDF RID: 11231
		[SerializeField]
		private UIGrayScale uiGrayScale;

		// Token: 0x04002BE0 RID: 11232
		[SerializeField]
		private TooltipSource tooltipSource;

		// Token: 0x04002BE1 RID: 11233
		[SerializeField]
		private GameObject noticeNewGO;

		// Token: 0x04002BE2 RID: 11234
		[SerializeField]
		private GameObject quantityGO;

		// Token: 0x04002BE3 RID: 11235
		[SerializeField]
		private TMP_Text textQuantity;

		// Token: 0x04002BE4 RID: 11236
		[SerializeField]
		private Material spineGrayscaleMat;

		// Token: 0x04002BE5 RID: 11237
		private Material spineNormalMat;

		// Token: 0x04002BE6 RID: 11238
		[SerializeField]
		private Toggle tglFavorite;

		// Token: 0x04002BE7 RID: 11239
		public UnityEvent<CosmeticView> onSelect;

		// Token: 0x04002BE8 RID: 11240
		public object data;

		// Token: 0x04002BE9 RID: 11241
		private bool isLock;

		// Token: 0x04002BEA RID: 11242
		private Color textColor;

		// Token: 0x04002BED RID: 11245
		private string _animatedImage;

		// Token: 0x02000BAE RID: 2990
		[Serializable]
		private class RarityVisualInfo
		{
			// Token: 0x04002BEE RID: 11246
			public string rarity;

			// Token: 0x04002BEF RID: 11247
			public Color textColor;
		}
	}
}
