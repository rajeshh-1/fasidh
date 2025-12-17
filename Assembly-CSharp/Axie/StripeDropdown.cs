using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200093A RID: 2362
	[RequireComponent(typeof(TMP_Dropdown))]
	public class StripeDropdown : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x0600623E RID: 25150 RVA: 0x000C13E5 File Offset: 0x000BF5E5
		// (set) Token: 0x0600623F RID: 25151 RVA: 0x000C13F2 File Offset: 0x000BF5F2
		public int value
		{
			get
			{
				return this.dropdown.value;
			}
			set
			{
				this.dropdown.value = value;
			}
		}

		// Token: 0x06006240 RID: 25152 RVA: 0x000C1400 File Offset: 0x000BF600
		public void SetOptions(List<TMP_Dropdown.OptionData> options)
		{
			this.dropdown.ClearOptions();
			List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
			for (int i = 0; i < options.Count; i++)
			{
				list.Add(new TMP_Dropdown.OptionData(options[i].text, (i % 2 == 0) ? this.evenSprite : this.oddSprite));
			}
			this.dropdown.AddOptions(list);
			this.dropdown.RefreshShownValue();
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06006241 RID: 25153 RVA: 0x000C1470 File Offset: 0x000BF670
		public int TotalOptions
		{
			get
			{
				return this.dropdown.options.Count;
			}
		}

		// Token: 0x06006242 RID: 25154 RVA: 0x000C1482 File Offset: 0x000BF682
		protected virtual void OnDropdownReady()
		{
			this.ResizeDropdown();
			this.DoScrollToCurrent();
			base.StartCoroutine(this.DropdownListWatchdog());
		}

		// Token: 0x06006243 RID: 25155 RVA: 0x000C149D File Offset: 0x000BF69D
		private IEnumerator DropdownListWatchdog()
		{
			if (this.dropdownListRect == null)
			{
				yield break;
			}
			yield return new WaitUntil(() => this.dropdownListRect == null);
			this.OnDropdownCanceled();
			yield break;
		}

		// Token: 0x06006244 RID: 25156 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnDropdownCanceled()
		{
		}

		// Token: 0x06006245 RID: 25157 RVA: 0x000C14AC File Offset: 0x000BF6AC
		public void OnPointerClick(PointerEventData eventData)
		{
			if (!this.dropdown.interactable)
			{
				return;
			}
			if (this.dropdownListRect == null)
			{
				base.StartCoroutine(this.FindDropdownList(delegate(bool isFound)
				{
					this.OnDropdownReady();
				}));
				return;
			}
			this.OnDropdownReady();
		}

		// Token: 0x06006246 RID: 25158 RVA: 0x000C14EA File Offset: 0x000BF6EA
		private IEnumerator FindDropdownList(Action<bool> onComplete)
		{
			yield return new WaitForEndOfFrame();
			Transform transform = this.dropdownRect.FindChildByRecursion("Dropdown List");
			if (transform != null)
			{
				this.dropdownListRect = transform.GetComponent<RectTransform>();
			}
			if (onComplete != null)
			{
				onComplete(this.dropdownListRect != null);
			}
			yield break;
		}

		// Token: 0x06006247 RID: 25159 RVA: 0x000C1500 File Offset: 0x000BF700
		private void ResizeDropdown()
		{
			int count = this.dropdown.options.Count;
			float y;
			if (count >= this.maxItemShow)
			{
				y = (float)this.maxItemShow * this.itemRect.rect.size.y;
			}
			else
			{
				y = (float)count * this.itemRect.rect.size.y;
			}
			this.dropdownListRect.sizeDelta = new Vector2(this.dropdownListRect.sizeDelta.x, y);
		}

		// Token: 0x06006248 RID: 25160 RVA: 0x000C1588 File Offset: 0x000BF788
		private void DoScrollToCurrent()
		{
			ScrollRect component = this.dropdownListRect.GetComponent<ScrollRect>();
			float verticalNormalizedPosition = 1f - (float)this.dropdown.value / (float)(this.dropdown.options.Count - 1);
			if (component != null)
			{
				component.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}

		// Token: 0x040022CB RID: 8907
		public TMP_Dropdown dropdown;

		// Token: 0x040022CC RID: 8908
		public Sprite evenSprite;

		// Token: 0x040022CD RID: 8909
		public Sprite oddSprite;

		// Token: 0x040022CE RID: 8910
		[SerializeField]
		private RectTransform dropdownRect;

		// Token: 0x040022CF RID: 8911
		protected RectTransform dropdownListRect;

		// Token: 0x040022D0 RID: 8912
		[SerializeField]
		private RectTransform itemRect;

		// Token: 0x040022D1 RID: 8913
		[SerializeField]
		private int maxItemShow;

		// Token: 0x040022D2 RID: 8914
		private const float baseScrollDuration = 0.4f;
	}
}
