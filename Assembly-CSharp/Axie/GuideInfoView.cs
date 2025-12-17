using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C83 RID: 3203
	public class GuideInfoView : MonoBehaviour
	{
		// Token: 0x06007112 RID: 28946 RVA: 0x000F5369 File Offset: 0x000F3569
		private void Awake()
		{
			this.refGroupImage.SafeActive(false);
			this.refGroupText.SafeActive(false);
			this.refGroupSpace.SafeActive(false);
			this.refGroup.SafeActive(false);
		}

		// Token: 0x06007113 RID: 28947 RVA: 0x000F539C File Offset: 0x000F359C
		public void SetData(List<GuideDisplayInfo> guideDisplays)
		{
			this.infos = guideDisplays;
			this.infos.Sort((GuideDisplayInfo a, GuideDisplayInfo b) => a.displayOrder.CompareTo(b.displayOrder));
			this.listGroups.DestroyChildren<Transform>();
			for (int i = 0; i < this.infos.Count; i++)
			{
				GuideDisplayInfo guideDisplayInfo = this.infos[i];
				string applyTitle = guideDisplayInfo.applyTitle;
				List<string> ids = this.GetIds(guideDisplayInfo.leftImage, guideDisplayInfo.centerImage, guideDisplayInfo.rightImage);
				List<string> ids2 = this.GetIds(guideDisplayInfo.leftText, guideDisplayInfo.centerText, guideDisplayInfo.rightText);
				List<string> ids3 = this.GetIds(guideDisplayInfo.verticalSpace, "", "");
				Color[] array = null;
				if (!string.IsNullOrWhiteSpace(applyTitle))
				{
					string[] array2 = applyTitle.Split(',', StringSplitOptions.None);
					if (array2.Length >= 2)
					{
						array = new Color[2];
						ColorUtility.TryParseHtmlString(array2[0].Trim(), out array[0]);
						ColorUtility.TryParseHtmlString(array2[1].Trim(), out array[1]);
					}
				}
				if (ids.Count > 0)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.refGroup, this.refGroup.transform.parent, false);
					gameObject.SafeActive(true);
					this.listGroups.Add(gameObject.transform);
					float itemWidth = this.GetItemWidth(gameObject, ids.Count);
					foreach (string imageId in ids)
					{
						this.AddImageItem(imageId, gameObject.transform, itemWidth);
					}
				}
				if (ids2.Count > 0)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.refGroup, this.refGroup.transform.parent, false);
					gameObject2.SafeActive(true);
					this.listGroups.Add(gameObject2.transform);
					float itemWidth2 = this.GetItemWidth(gameObject2, ids2.Count);
					foreach (string text in ids2)
					{
						this.AddTextItem(text, gameObject2.transform, itemWidth2, array);
					}
				}
				if (ids3.Count > 0)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.refGroup, this.refGroup.transform.parent, false);
					gameObject3.SafeActive(true);
					this.listGroups.Add(gameObject3.transform);
					float itemWidth3 = this.GetItemWidth(gameObject3, ids3.Count);
					foreach (string s in ids3)
					{
						int num = 0;
						if (int.TryParse(s, out num))
						{
							this.AddSpaceItem(gameObject3.transform, itemWidth3, (float)num);
						}
					}
				}
			}
			this.RebuildLayout_ForChildren((RectTransform)base.transform, null);
		}

		// Token: 0x06007114 RID: 28948 RVA: 0x000F56B4 File Offset: 0x000F38B4
		private float GetItemWidth(GameObject group, int itemCount)
		{
			HorizontalLayoutGroup component = group.GetComponent<HorizontalLayoutGroup>();
			return (((RectTransform)group.transform).sizeDelta.x - (component.spacing * (float)itemCount - 1f)) / (float)itemCount;
		}

		// Token: 0x06007115 RID: 28949 RVA: 0x000F56F0 File Offset: 0x000F38F0
		private List<string> GetIds(string left, string center, string right)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(left))
			{
				list.Add(left);
			}
			if (!string.IsNullOrWhiteSpace(center))
			{
				list.Add(center);
			}
			if (!string.IsNullOrWhiteSpace(right))
			{
				list.Add(right);
			}
			return list;
		}

		// Token: 0x06007116 RID: 28950 RVA: 0x000F5734 File Offset: 0x000F3934
		private void AddSpaceItem(Transform parent, float width, float height)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.refItemSpace, parent, false);
			LayoutElement component = gameObject.GetComponent<LayoutElement>();
			gameObject.SafeActive(true);
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			sizeDelta.x = width;
			rectTransform.sizeDelta = sizeDelta;
			component.preferredHeight = height;
		}

		// Token: 0x06007117 RID: 28951 RVA: 0x000F5784 File Offset: 0x000F3984
		private void AddImageItem(string imageId, Transform parent, float width)
		{
			if (!string.IsNullOrWhiteSpace(imageId))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.refItemImage, parent, false);
				Image img = gameObject.GetComponent<Image>();
				gameObject.SafeActive(true);
				RectTransform rectTransform = (RectTransform)gameObject.transform;
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.x = width;
				rectTransform.sizeDelta = sizeDelta;
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(imageId, delegate(string s, Sprite sprite)
				{
					img.sprite = sprite;
				}, null);
			}
		}

		// Token: 0x06007118 RID: 28952 RVA: 0x000F57F8 File Offset: 0x000F39F8
		private void AddTextItem(string text, Transform parent, float width, Color[] colors)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.refItemText, parent, false);
				Image component = gameObject.GetComponent<Image>();
				TextMeshProUGUI componentInChildren = gameObject.GetComponentInChildren<TextMeshProUGUI>();
				gameObject.SafeActive(true);
				RectTransform rectTransform = (RectTransform)gameObject.transform;
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.x = width;
				rectTransform.sizeDelta = sizeDelta;
				componentInChildren.text = I2L.SafeGet(text, text, null);
				if (colors != null)
				{
					componentInChildren.color = colors[0];
					component.color = colors[1];
				}
			}
		}

		// Token: 0x04002EC7 RID: 11975
		[SerializeField]
		private GameObject refItemImage;

		// Token: 0x04002EC8 RID: 11976
		[SerializeField]
		private GameObject refItemText;

		// Token: 0x04002EC9 RID: 11977
		[SerializeField]
		private GameObject refItemSpace;

		// Token: 0x04002ECA RID: 11978
		[SerializeField]
		private GameObject refGroupImage;

		// Token: 0x04002ECB RID: 11979
		[SerializeField]
		private GameObject refGroupText;

		// Token: 0x04002ECC RID: 11980
		[SerializeField]
		private GameObject refGroupSpace;

		// Token: 0x04002ECD RID: 11981
		[SerializeField]
		private GameObject refGroup;

		// Token: 0x04002ECE RID: 11982
		private List<Transform> listGroups = new List<Transform>();

		// Token: 0x04002ECF RID: 11983
		private List<GuideDisplayInfo> infos;
	}
}
