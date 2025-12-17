using System;
using AxieCore.Singleton;
using EasyButtons;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A3B RID: 2619
	public class UserAvatarView : MonoBehaviour
	{
		// Token: 0x060064B4 RID: 25780 RVA: 0x000CA9C1 File Offset: 0x000C8BC1
		private void Awake()
		{
			this.ResizeBorder();
		}

		// Token: 0x060064B5 RID: 25781 RVA: 0x000CA9CC File Offset: 0x000C8BCC
		[Button]
		[UsedImplicitly]
		public void ResizeBorder()
		{
			if (this.border == null)
			{
				return;
			}
			RectTransform rectTransform = this.border.rectTransform;
			rectTransform.anchorMin = new Vector2(-0.25f, -0.25f);
			rectTransform.anchorMax = new Vector2(1.25f, 1.25f);
			rectTransform.pivot = Vector2.one / 2f;
			rectTransform.sizeDelta = Vector2.zero;
		}

		// Token: 0x060064B6 RID: 25782 RVA: 0x000CAA3C File Offset: 0x000C8C3C
		private void OnValidate()
		{
			if (this.avatar == null)
			{
				Image[] componentsInChildren = base.GetComponentsInChildren<Image>(true);
				if (componentsInChildren.Length >= 2)
				{
					this.avatar = componentsInChildren[0];
				}
			}
			if (this.border == null)
			{
				Image[] componentsInChildren2 = base.GetComponentsInChildren<Image>(true);
				if (componentsInChildren2.Length >= 2)
				{
					this.border = componentsInChildren2[1];
				}
			}
			this.ResizeBorder();
		}

		// Token: 0x060064B7 RID: 25783 RVA: 0x000CAA9C File Offset: 0x000C8C9C
		public void Setup(IProfileData profile)
		{
			if (profile == null)
			{
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(profile.avatarInfo.image, delegate(string s, Sprite sprite1)
			{
				if (sprite1 == null)
				{
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(new ProfileData().avatarInfo.image, delegate(string s1, Sprite sprite2)
					{
						this.avatar.SafeSprite(sprite2);
					}, null);
					return;
				}
				this.avatar.SafeSprite(sprite1);
			}, null);
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(profile.borderInfo.image, delegate(string s, Sprite sprite1)
			{
				if (sprite1 == null)
				{
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(new ProfileData().borderInfo.image, delegate(string s1, Sprite sprite2)
					{
						this.border.SafeSprite(sprite2);
					}, null);
					return;
				}
				this.border.SafeSprite(sprite1);
			}, null);
		}

		// Token: 0x0400267F RID: 9855
		public Image avatar;

		// Token: 0x04002680 RID: 9856
		public Image border;
	}
}
