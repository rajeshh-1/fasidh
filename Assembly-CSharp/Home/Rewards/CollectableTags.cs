using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x02000143 RID: 323
	public class CollectableTags : MonoBehaviour
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x00017DA0 File Offset: 0x00015FA0
		public void SetAxie(AxieData axieData)
		{
			List<string> allTags = axieData.GetAllTags();
			bool iconOnly = true;
			AssetDB assetDB = Locator<AssetDB>.Instance;
			Utils.ShowCachedViews<string, Image>(this._prefab, allTags, this._items, delegate(Image image, string tag)
			{
				string tagSpriteName = Utils.GetTagSpriteName(tag, iconOnly);
				Sprite sprite = assetDB.Get<Sprite>(tagSpriteName);
				if (sprite != null)
				{
					image.sprite = sprite;
				}
			});
			base.gameObject.SafeActive(this._items.Any((Image e) => e.gameObject.activeSelf));
		}

		// Token: 0x04000508 RID: 1288
		[SerializeField]
		private Image _prefab;

		// Token: 0x04000509 RID: 1289
		private List<Image> _items = new List<Image>();
	}
}
