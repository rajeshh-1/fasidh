using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B41 RID: 2881
	public class CarouselPaginator : MonoBehaviour
	{
		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06006A9B RID: 27291 RVA: 0x000DFAEB File Offset: 0x000DDCEB
		// (set) Token: 0x06006A9C RID: 27292 RVA: 0x000DFAF3 File Offset: 0x000DDCF3
		public int totalPage { get; private set; }

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06006A9D RID: 27293 RVA: 0x000DFAFC File Offset: 0x000DDCFC
		// (set) Token: 0x06006A9E RID: 27294 RVA: 0x000DFB04 File Offset: 0x000DDD04
		public int currentPage { get; private set; }

		// Token: 0x06006A9F RID: 27295 RVA: 0x000DFB0D File Offset: 0x000DDD0D
		private void Start()
		{
			this.indicatorPrefab.SafeActive(false);
		}

		// Token: 0x06006AA0 RID: 27296 RVA: 0x000DFB1C File Offset: 0x000DDD1C
		public void SetTotalPage(int total)
		{
			this.totalPage = total;
			if (total == this.indicators.Count)
			{
				return;
			}
			this.indicators.ForEach(delegate(PageIndicator indicator)
			{
				UnityEngine.Object.Destroy(indicator.gameObject);
			});
			this.indicators.Clear();
			for (int i = 0; i < total; i++)
			{
				PageIndicator pageIndicator = UnityEngine.Object.Instantiate<PageIndicator>(this.indicatorPrefab, base.transform);
				pageIndicator.gameObject.SetActive(true);
				this.indicators.Add(pageIndicator);
			}
		}

		// Token: 0x06006AA1 RID: 27297 RVA: 0x000DFBAC File Offset: 0x000DDDAC
		public void SetPage(int page)
		{
			this.currentPage = Mathf.Clamp(page, 0, this.totalPage - 1);
			for (int i = 0; i < this.totalPage; i++)
			{
				this.indicators[i].SetActive(this.currentPage == i);
			}
		}

		// Token: 0x06006AA2 RID: 27298 RVA: 0x000DFBFC File Offset: 0x000DDDFC
		public void NextPage(bool nofity = false)
		{
			int page = (this.currentPage + 1) % this.totalPage;
			this.SetPage(page);
			if (nofity)
			{
				Action<CarouselPaginator> action = this.onPageChanged;
				if (action == null)
				{
					return;
				}
				action(this);
			}
		}

		// Token: 0x06006AA3 RID: 27299 RVA: 0x000DFC34 File Offset: 0x000DDE34
		public void PrevPage(bool notify = false)
		{
			int page = (this.currentPage - 1 + this.totalPage) % this.totalPage;
			this.SetPage(page);
			if (notify)
			{
				Action<CarouselPaginator> action = this.onPageChanged;
				if (action == null)
				{
					return;
				}
				action(this);
			}
		}

		// Token: 0x04002ACA RID: 10954
		public Action<CarouselPaginator> onPageChanged;

		// Token: 0x04002ACB RID: 10955
		[SerializeField]
		private PageIndicator indicatorPrefab;

		// Token: 0x04002ACC RID: 10956
		[SerializeField]
		private List<PageIndicator> indicators = new List<PageIndicator>();
	}
}
