using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000C2C RID: 3116
	public class PvELoadingView : BaseLoadingView
	{
		// Token: 0x06006F37 RID: 28471 RVA: 0x000EF311 File Offset: 0x000ED511
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (BaseLoadingView.ViewData)initData;
			BaseLoadingView.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.leftTeam : null) != null)
			{
				this.SetLeftTeam(this.viewData.leftTeam);
			}
		}

		// Token: 0x06006F38 RID: 28472 RVA: 0x000EF344 File Offset: 0x000ED544
		public override void SetLeftTeam(TeamData teamData)
		{
			if (teamData == null)
			{
				teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			}
			if (teamData == null)
			{
				return;
			}
			teamData.SortMembers();
			for (int i = 0; i < teamData.fighters.Count; i++)
			{
				TeamMemberData data = teamData.fighters[i];
				this.spineRenderers[i].RenderAsync(data);
			}
			base.StartCoroutine(this.StartPveAnim());
		}

		// Token: 0x06006F39 RID: 28473 RVA: 0x000EF3B8 File Offset: 0x000ED5B8
		public void SetTeamMembers(List<TeamMemberData> fighters)
		{
			fighters.SortDescBy((TeamMemberData e) => e.position);
			this.spineRenderers.ForEach(delegate(SpineRenderer renderer)
			{
				renderer.gameObject.SetActive(false);
			});
			for (int i = 0; i < fighters.Count; i++)
			{
				TeamMemberData data = fighters[i];
				SpineRenderer spineRenderer = this.spineRenderers[i];
				spineRenderer.RenderAsync(data);
				spineRenderer.gameObject.SetActive(true);
			}
			base.StartCoroutine(this.StartPveAnim());
		}

		// Token: 0x06006F3A RID: 28474 RVA: 0x000EF459 File Offset: 0x000ED659
		private IEnumerator StartPveAnim()
		{
			Vector2 vector = new Vector2(0f, 0f);
			this.loadingBgRect.offsetMin = vector;
			this.loadingBgRect.offsetMax = vector;
			this.loadingFgRect.offsetMin = vector;
			this.loadingFgRect.offsetMax = vector;
			this.loadingMgRect.offsetMin = vector;
			this.loadingMgRect.offsetMax = vector;
			yield return new WaitForEndOfFrame();
			float num = this.loadingBgRect.rect.width / 2f;
			this.loadingBgRect.DOAnchorPosX(-num, this.bgMoveDuration, false).SetLoops(-1).SetEase(Ease.Linear);
			this.loadingMgRect.DOAnchorPosX(-num, this.mgMoveDuration, false).SetLoops(-1).SetEase(Ease.Linear);
			this.loadingFgRect.DOAnchorPosX(-num, this.fgMoveDuration, false).SetLoops(-1).SetEase(Ease.Linear);
			using (List<SpineRenderer>.Enumerator enumerator = this.spineRenderers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpineRenderer spineRenderer = enumerator.Current;
					if (spineRenderer != null && spineRenderer.Spine != null && spineRenderer.Spine.AnimationState != null)
					{
						spineRenderer.Spine.AnimationState.SetAnimation(0, "action/run", true);
					}
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x04002DDD RID: 11741
		public List<SpineRenderer> spineRenderers = new List<SpineRenderer>();

		// Token: 0x04002DDE RID: 11742
		[SerializeField]
		private RectTransform loadingBgRect;

		// Token: 0x04002DDF RID: 11743
		[SerializeField]
		private RectTransform loadingMgRect;

		// Token: 0x04002DE0 RID: 11744
		[SerializeField]
		private RectTransform loadingFgRect;

		// Token: 0x04002DE1 RID: 11745
		[SerializeField]
		private float bgMoveDuration;

		// Token: 0x04002DE2 RID: 11746
		[SerializeField]
		private float mgMoveDuration;

		// Token: 0x04002DE3 RID: 11747
		[SerializeField]
		private float fgMoveDuration;
	}
}
