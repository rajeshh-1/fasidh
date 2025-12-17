using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AA7 RID: 2727
	public class ItemRecipeView : MonoBehaviour
	{
		// Token: 0x0600672E RID: 26414 RVA: 0x000D381B File Offset: 0x000D1A1B
		public void OnClick()
		{
			UnityEvent<ItemRecipeView> unityEvent = this.onSelect;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this);
		}

		// Token: 0x0600672F RID: 26415 RVA: 0x000D3830 File Offset: 0x000D1A30
		public void Setup(CraftingItemRecipeInfo info)
		{
			this.recipeInfo = info;
			ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(info.itemId);
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(itemInfo.image, delegate(string s, Sprite sprite)
			{
				this.icon.SafeSprite(sprite);
			}, null);
			this.tmpTitle.SafeText(itemInfo.LName());
			int level = CraftingService.GetLevel();
			this.levelLocker.SafeActive(level < info.craftingLevel);
			this.tmpLocker.SafeText(I2L.crafting_level.Replace("{x}", info.craftingLevel.ToString()));
			this.timeLocker.SafeActive(!this.recipeInfo.IsUnlocked());
			this.scholarLockIcon.SafeActive(this.recipeInfo.IsNFT() && GameServerAPI.LoginState.payload.isScholar);
		}

		// Token: 0x06006730 RID: 26416 RVA: 0x000D390B File Offset: 0x000D1B0B
		public void SetSelected(bool isTrue)
		{
			this.selected.SafeActive(isTrue);
		}

		// Token: 0x0400284D RID: 10317
		public TextMeshProUGUI tmpTitle;

		// Token: 0x0400284E RID: 10318
		public Image icon;

		// Token: 0x0400284F RID: 10319
		public GameObject levelLocker;

		// Token: 0x04002850 RID: 10320
		public GameObject timeLocker;

		// Token: 0x04002851 RID: 10321
		public GameObject selected;

		// Token: 0x04002852 RID: 10322
		public TextMeshProUGUI tmpLocker;

		// Token: 0x04002853 RID: 10323
		public GameObject scholarLockIcon;

		// Token: 0x04002854 RID: 10324
		public UnityEvent<ItemRecipeView> onSelect;

		// Token: 0x04002855 RID: 10325
		public CraftingItemRecipeInfo recipeInfo;
	}
}
