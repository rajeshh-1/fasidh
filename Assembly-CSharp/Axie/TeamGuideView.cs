using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000C95 RID: 3221
	public class TeamGuideView : BaseUIView
	{
		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x06007179 RID: 29049 RVA: 0x000A825B File Offset: 0x000A645B
		private DataSystem DataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x0600717A RID: 29050 RVA: 0x000F754B File Offset: 0x000F574B
		private void Awake()
		{
			this.refItem.gameObject.SetActive(false);
		}

		// Token: 0x0600717B RID: 29051 RVA: 0x000F7560 File Offset: 0x000F5760
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.txtTitle.text = I2L.SafeGet("team_guide", "Team Guide", null);
			this.guideList.SafeActive(true);
			this.guideInfo.SafeActive(false);
			this.itemViews.DestroyChildren<TeamGuideItemView>();
			List<GuideInfo> list = this.DataSystem.Get<GuideInfos>(null).ToList<GuideInfo>();
			list.Sort((GuideInfo a, GuideInfo b) => a.displayOrder.CompareTo(b.displayOrder));
			foreach (GuideInfo info in list)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.refItem, this.refItem.transform.parent, false);
				TeamGuideItemView component = gameObject.GetComponent<TeamGuideItemView>();
				gameObject.SafeActive(true);
				component.SetInfo(info);
				component.OnClicked.AddListener(new UnityAction<GuideInfo>(this.OnItemClicked));
				this.itemViews.Add(component);
			}
		}

		// Token: 0x0600717C RID: 29052 RVA: 0x000F7674 File Offset: 0x000F5874
		private void OnItemClicked(GuideInfo info)
		{
			this.guideList.SafeActive(false);
			this.guideInfo.SafeActive(true);
			List<GuideDisplayInfo> data = (from x in this.DataSystem.Get<GuideDisplayInfos>(null)
			where x.guideId == info.guideId
			select x).ToList<GuideDisplayInfo>();
			this.guideInfo.SetData(data);
		}

		// Token: 0x0600717D RID: 29053 RVA: 0x000F76D5 File Offset: 0x000F58D5
		public void OnClick_Close()
		{
			if (this.guideInfo.gameObject.activeSelf)
			{
				this.guideInfo.SafeActive(false);
				this.guideList.SafeActive(true);
				return;
			}
			this.Hide();
		}

		// Token: 0x04002F1B RID: 12059
		[SerializeField]
		private TextMeshProUGUI txtTitle;

		// Token: 0x04002F1C RID: 12060
		[SerializeField]
		private GameObject refItem;

		// Token: 0x04002F1D RID: 12061
		[SerializeField]
		private Transform guideList;

		// Token: 0x04002F1E RID: 12062
		[SerializeField]
		private GuideInfoView guideInfo;

		// Token: 0x04002F1F RID: 12063
		private List<TeamGuideItemView> itemViews = new List<TeamGuideItemView>();
	}
}
