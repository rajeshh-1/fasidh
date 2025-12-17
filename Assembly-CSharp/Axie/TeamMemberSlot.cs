using System;
using Axie.Notice;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C99 RID: 3225
	public class TeamMemberSlot : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x06007188 RID: 29064 RVA: 0x000F79C4 File Offset: 0x000F5BC4
		private void Awake()
		{
			this.startPos = this.pointerHolder.rectTransform.localPosition;
			this.noticeDelegation = base.GetComponentInChildren<NoticeBubble_Delegation>();
			if (this.noticeDelegation != null)
			{
				BoneFollowerGraphic boneFollowerGraphic;
				if (this.noticeDelegation.GetComponent(out boneFollowerGraphic))
				{
					boneFollowerGraphic.skeletonGraphic = base.GetComponentInChildren<SkeletonGraphic>();
				}
				this.noticeDelegation.IsDirty = true;
			}
			this.tooltipAxie = base.GetComponent<TooltipAxieView>();
		}

		// Token: 0x06007189 RID: 29065 RVA: 0x000F7A34 File Offset: 0x000F5C34
		private void Update()
		{
			if (this.holdDown)
			{
				this.holdTime += Time.deltaTime;
				if (this.holdTime >= 1f)
				{
					Action<TeamMemberSlot> onHoldSlot = this.OnHoldSlot;
					if (onHoldSlot != null)
					{
						onHoldSlot(this);
					}
					this.holdDown = false;
				}
			}
			this.delta += this.speed * Time.deltaTime;
			this.swapImg.transform.Rotate(0f, 0f, Time.deltaTime * this.speed * 60f);
			float num = Mathf.Sin(this.delta * 3f);
			this.pointerHolder.rectTransform.localPosition = this.startPos + new Vector3(0f, num * 8f, 0f);
		}

		// Token: 0x0600718A RID: 29066 RVA: 0x000F7B09 File Offset: 0x000F5D09
		public void OnPointerDown(PointerEventData eventData)
		{
			this.holdDown = true;
			this.holdTime = 0f;
		}

		// Token: 0x0600718B RID: 29067 RVA: 0x000F7B1D File Offset: 0x000F5D1D
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.speed = 3f;
		}

		// Token: 0x0600718C RID: 29068 RVA: 0x000F7B2A File Offset: 0x000F5D2A
		public void OnPointerExit(PointerEventData eventData)
		{
			this.speed = 1f;
		}

		// Token: 0x0600718D RID: 29069 RVA: 0x000F7B37 File Offset: 0x000F5D37
		public void OnPointerUp(PointerEventData eventData)
		{
			this.holdDown = false;
			this.holdTime = 0f;
		}

		// Token: 0x0600718E RID: 29070 RVA: 0x000F7B4C File Offset: 0x000F5D4C
		public void SetInfo(TeamMemberData axie)
		{
			this.data = axie;
			if (this.data.IsValid)
			{
				this.avatar.SafeActive(true);
				this.avatar.RenderAsync(this.data);
				if (this.noticeDelegation != null)
				{
					this.noticeDelegation.AxiePackedId = axie.PackedId;
				}
				if (this.tooltipAxie != null)
				{
					this.tooltipAxie.AxieId = axie.PackedId;
				}
				this.morphPetal.SetupIfWarning(axie, true);
				return;
			}
			this.avatar.SafeActive(false);
			this.morphPetal.gameObject.SetActive(false);
			if (this.tooltipAxie != null)
			{
				this.tooltipAxie.AxieId = null;
			}
		}

		// Token: 0x0600718F RID: 29071 RVA: 0x000F7C0D File Offset: 0x000F5E0D
		public void SetHighlight(bool on)
		{
			this.highlighter.SafeActive(on);
		}

		// Token: 0x06007190 RID: 29072 RVA: 0x000F7C1B File Offset: 0x000F5E1B
		public void SetAsTarget(bool isTarget)
		{
			this.swapHolder.SafeActive(isTarget && this.data.IsValid);
			this.pointerHolder.SafeActive(isTarget && !this.data.IsValid);
		}

		// Token: 0x06007191 RID: 29073 RVA: 0x000F7C58 File Offset: 0x000F5E58
		public void Clicked()
		{
			Action<TeamMemberSlot> onClickSlot = this.OnClickSlot;
			if (onClickSlot == null)
			{
				return;
			}
			onClickSlot(this);
		}

		// Token: 0x04002F30 RID: 12080
		private const float speedUp = 3f;

		// Token: 0x04002F31 RID: 12081
		private const float speedRorate = 60f;

		// Token: 0x04002F32 RID: 12082
		private const float speedMove = 3f;

		// Token: 0x04002F33 RID: 12083
		private const float deltaMove = 8f;

		// Token: 0x04002F34 RID: 12084
		public SpineRenderer avatar;

		// Token: 0x04002F35 RID: 12085
		public MetamorphPetalView morphPetal;

		// Token: 0x04002F36 RID: 12086
		public GameObject highlighter;

		// Token: 0x04002F37 RID: 12087
		public Image swapHolder;

		// Token: 0x04002F38 RID: 12088
		public Image swapImg;

		// Token: 0x04002F39 RID: 12089
		public Image pointerHolder;

		// Token: 0x04002F3A RID: 12090
		public TeamMemberData data;

		// Token: 0x04002F3B RID: 12091
		private float delta;

		// Token: 0x04002F3C RID: 12092
		private bool holdDown;

		// Token: 0x04002F3D RID: 12093
		private float holdTime;

		// Token: 0x04002F3E RID: 12094
		public Action<TeamMemberSlot> OnClickSlot;

		// Token: 0x04002F3F RID: 12095
		public Action<TeamMemberSlot> OnHoldSlot;

		// Token: 0x04002F40 RID: 12096
		private float speed = 1f;

		// Token: 0x04002F41 RID: 12097
		private Vector3 startPos;

		// Token: 0x04002F42 RID: 12098
		private NoticeBubble_Delegation noticeDelegation;

		// Token: 0x04002F43 RID: 12099
		private TooltipAxieView tooltipAxie;
	}
}
