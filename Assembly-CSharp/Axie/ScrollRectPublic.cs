using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011FC RID: 4604
	[AddComponentMenu("UI/Scroll Rect Public", 37)]
	[RequireComponent(typeof(RectTransform))]
	[SelectionBase]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class ScrollRectPublic : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
	{
		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x060088B7 RID: 34999 RVA: 0x0013E127 File Offset: 0x0013C327
		// (set) Token: 0x060088B8 RID: 35000 RVA: 0x0013E12F File Offset: 0x0013C32F
		public RectTransform content
		{
			get
			{
				return this.m_Content;
			}
			set
			{
				this.m_Content = value;
			}
		}

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x060088B9 RID: 35001 RVA: 0x0013E138 File Offset: 0x0013C338
		// (set) Token: 0x060088BA RID: 35002 RVA: 0x0013E140 File Offset: 0x0013C340
		public bool horizontal
		{
			get
			{
				return this.m_Horizontal;
			}
			set
			{
				this.m_Horizontal = value;
			}
		}

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x060088BB RID: 35003 RVA: 0x0013E149 File Offset: 0x0013C349
		// (set) Token: 0x060088BC RID: 35004 RVA: 0x0013E151 File Offset: 0x0013C351
		public bool vertical
		{
			get
			{
				return this.m_Vertical;
			}
			set
			{
				this.m_Vertical = value;
			}
		}

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x060088BD RID: 35005 RVA: 0x0013E15A File Offset: 0x0013C35A
		// (set) Token: 0x060088BE RID: 35006 RVA: 0x0013E162 File Offset: 0x0013C362
		public ScrollRectPublic.MovementType movementType
		{
			get
			{
				return this.m_MovementType;
			}
			set
			{
				this.m_MovementType = value;
			}
		}

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x060088BF RID: 35007 RVA: 0x0013E16B File Offset: 0x0013C36B
		// (set) Token: 0x060088C0 RID: 35008 RVA: 0x0013E173 File Offset: 0x0013C373
		public float elasticity
		{
			get
			{
				return this.m_Elasticity;
			}
			set
			{
				this.m_Elasticity = value;
			}
		}

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x060088C1 RID: 35009 RVA: 0x0013E17C File Offset: 0x0013C37C
		// (set) Token: 0x060088C2 RID: 35010 RVA: 0x0013E184 File Offset: 0x0013C384
		public bool inertia
		{
			get
			{
				return this.m_Inertia;
			}
			set
			{
				this.m_Inertia = value;
			}
		}

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x060088C3 RID: 35011 RVA: 0x0013E18D File Offset: 0x0013C38D
		// (set) Token: 0x060088C4 RID: 35012 RVA: 0x0013E195 File Offset: 0x0013C395
		public float decelerationRate
		{
			get
			{
				return this.m_DecelerationRate;
			}
			set
			{
				this.m_DecelerationRate = value;
			}
		}

		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x060088C5 RID: 35013 RVA: 0x0013E19E File Offset: 0x0013C39E
		// (set) Token: 0x060088C6 RID: 35014 RVA: 0x0013E1A6 File Offset: 0x0013C3A6
		public float scrollSensitivity
		{
			get
			{
				return this.m_ScrollSensitivity;
			}
			set
			{
				this.m_ScrollSensitivity = value;
			}
		}

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x060088C7 RID: 35015 RVA: 0x0013E1AF File Offset: 0x0013C3AF
		// (set) Token: 0x060088C8 RID: 35016 RVA: 0x0013E1B7 File Offset: 0x0013C3B7
		public RectTransform viewport
		{
			get
			{
				return this.m_Viewport;
			}
			set
			{
				this.m_Viewport = value;
				this.SetDirtyCaching();
			}
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x060088C9 RID: 35017 RVA: 0x0013E1C6 File Offset: 0x0013C3C6
		// (set) Token: 0x060088CA RID: 35018 RVA: 0x0013E1D0 File Offset: 0x0013C3D0
		public Scrollbar horizontalScrollbar
		{
			get
			{
				return this.m_HorizontalScrollbar;
			}
			set
			{
				if (this.m_HorizontalScrollbar)
				{
					this.m_HorizontalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
				}
				this.m_HorizontalScrollbar = value;
				if (this.m_HorizontalScrollbar)
				{
					this.m_HorizontalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
				}
				this.SetDirtyCaching();
			}
		}

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x060088CB RID: 35019 RVA: 0x0013E23C File Offset: 0x0013C43C
		// (set) Token: 0x060088CC RID: 35020 RVA: 0x0013E244 File Offset: 0x0013C444
		public Scrollbar verticalScrollbar
		{
			get
			{
				return this.m_VerticalScrollbar;
			}
			set
			{
				if (this.m_VerticalScrollbar)
				{
					this.m_VerticalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
				}
				this.m_VerticalScrollbar = value;
				if (this.m_VerticalScrollbar)
				{
					this.m_VerticalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
				}
				this.SetDirtyCaching();
			}
		}

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x060088CD RID: 35021 RVA: 0x0013E2B0 File Offset: 0x0013C4B0
		// (set) Token: 0x060088CE RID: 35022 RVA: 0x0013E2B8 File Offset: 0x0013C4B8
		public ScrollRectPublic.ScrollbarVisibility horizontalScrollbarVisibility
		{
			get
			{
				return this.m_HorizontalScrollbarVisibility;
			}
			set
			{
				this.m_HorizontalScrollbarVisibility = value;
				this.SetDirtyCaching();
			}
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x060088CF RID: 35023 RVA: 0x0013E2C7 File Offset: 0x0013C4C7
		// (set) Token: 0x060088D0 RID: 35024 RVA: 0x0013E2CF File Offset: 0x0013C4CF
		public ScrollRectPublic.ScrollbarVisibility verticalScrollbarVisibility
		{
			get
			{
				return this.m_VerticalScrollbarVisibility;
			}
			set
			{
				this.m_VerticalScrollbarVisibility = value;
				this.SetDirtyCaching();
			}
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x060088D1 RID: 35025 RVA: 0x0013E2DE File Offset: 0x0013C4DE
		// (set) Token: 0x060088D2 RID: 35026 RVA: 0x0013E2E6 File Offset: 0x0013C4E6
		public float horizontalScrollbarSpacing
		{
			get
			{
				return this.m_HorizontalScrollbarSpacing;
			}
			set
			{
				this.m_HorizontalScrollbarSpacing = value;
				this.SetDirty();
			}
		}

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x060088D3 RID: 35027 RVA: 0x0013E2F5 File Offset: 0x0013C4F5
		// (set) Token: 0x060088D4 RID: 35028 RVA: 0x0013E2FD File Offset: 0x0013C4FD
		public float verticalScrollbarSpacing
		{
			get
			{
				return this.m_VerticalScrollbarSpacing;
			}
			set
			{
				this.m_VerticalScrollbarSpacing = value;
				this.SetDirty();
			}
		}

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x060088D5 RID: 35029 RVA: 0x0013E30C File Offset: 0x0013C50C
		// (set) Token: 0x060088D6 RID: 35030 RVA: 0x0013E314 File Offset: 0x0013C514
		public ScrollRectPublic.ScrollRectEvent onValueChanged
		{
			get
			{
				return this.m_OnValueChanged;
			}
			set
			{
				this.m_OnValueChanged = value;
			}
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x060088D7 RID: 35031 RVA: 0x0013E320 File Offset: 0x0013C520
		protected RectTransform viewRect
		{
			get
			{
				if (this.m_ViewRect == null)
				{
					this.m_ViewRect = this.m_Viewport;
				}
				if (this.m_ViewRect == null)
				{
					this.m_ViewRect = (RectTransform)base.transform;
				}
				return this.m_ViewRect;
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x060088D8 RID: 35032 RVA: 0x0013E36C File Offset: 0x0013C56C
		// (set) Token: 0x060088D9 RID: 35033 RVA: 0x0013E374 File Offset: 0x0013C574
		public Vector2 velocity
		{
			get
			{
				return this.m_Velocity;
			}
			set
			{
				this.m_Velocity = value;
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x060088DA RID: 35034 RVA: 0x0013E37D File Offset: 0x0013C57D
		protected RectTransform rectTransform
		{
			get
			{
				if (this.m_Rect == null)
				{
					this.m_Rect = base.GetComponent<RectTransform>();
				}
				return this.m_Rect;
			}
		}

		// Token: 0x060088DB RID: 35035 RVA: 0x0013E3A0 File Offset: 0x0013C5A0
		protected ScrollRectPublic()
		{
		}

		// Token: 0x060088DC RID: 35036 RVA: 0x0013E428 File Offset: 0x0013C628
		public virtual void Rebuild(CanvasUpdate executing)
		{
			if (executing == CanvasUpdate.Prelayout)
			{
				this.UpdateCachedData();
			}
			if (executing == CanvasUpdate.PostLayout)
			{
				this.UpdateBounds();
				this.UpdateScrollbars(Vector2.zero);
				this.UpdatePrevData();
				this.m_HasRebuiltLayout = true;
			}
		}

		// Token: 0x060088DD RID: 35037 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x060088DE RID: 35038 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x060088DF RID: 35039 RVA: 0x0013E458 File Offset: 0x0013C658
		private void UpdateCachedData()
		{
			Transform transform = base.transform;
			this.m_HorizontalScrollbarRect = ((this.m_HorizontalScrollbar == null) ? null : (this.m_HorizontalScrollbar.transform as RectTransform));
			this.m_VerticalScrollbarRect = ((this.m_VerticalScrollbar == null) ? null : (this.m_VerticalScrollbar.transform as RectTransform));
			bool flag = this.viewRect.parent == transform;
			bool flag2 = !this.m_HorizontalScrollbarRect || this.m_HorizontalScrollbarRect.parent == transform;
			bool flag3 = !this.m_VerticalScrollbarRect || this.m_VerticalScrollbarRect.parent == transform;
			bool flag4 = flag && flag2 && flag3;
			this.m_HSliderExpand = (flag4 && this.m_HorizontalScrollbarRect && this.horizontalScrollbarVisibility == ScrollRectPublic.ScrollbarVisibility.AutoHideAndExpandViewport);
			this.m_VSliderExpand = (flag4 && this.m_VerticalScrollbarRect && this.verticalScrollbarVisibility == ScrollRectPublic.ScrollbarVisibility.AutoHideAndExpandViewport);
			this.m_HSliderHeight = ((this.m_HorizontalScrollbarRect == null) ? 0f : this.m_HorizontalScrollbarRect.rect.height);
			this.m_VSliderWidth = ((this.m_VerticalScrollbarRect == null) ? 0f : this.m_VerticalScrollbarRect.rect.width);
		}

		// Token: 0x060088E0 RID: 35040 RVA: 0x0013E5B8 File Offset: 0x0013C7B8
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this.m_HorizontalScrollbar)
			{
				this.m_HorizontalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
			}
			if (this.m_VerticalScrollbar)
			{
				this.m_VerticalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
			}
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			this.SetDirty();
		}

		// Token: 0x060088E1 RID: 35041 RVA: 0x0013E62C File Offset: 0x0013C82C
		protected override void OnDisable()
		{
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if (this.m_HorizontalScrollbar)
			{
				this.m_HorizontalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
			}
			if (this.m_VerticalScrollbar)
			{
				this.m_VerticalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
			}
			this.m_Dragging = false;
			this.m_Scrolling = false;
			this.m_HasRebuiltLayout = false;
			this.m_Tracker.Clear();
			this.m_Velocity = Vector2.zero;
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x060088E2 RID: 35042 RVA: 0x0013E6CD File Offset: 0x0013C8CD
		public override bool IsActive()
		{
			return base.IsActive() && this.m_Content != null;
		}

		// Token: 0x060088E3 RID: 35043 RVA: 0x0013E6E5 File Offset: 0x0013C8E5
		protected void EnsureLayoutHasRebuilt()
		{
			if (!this.m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
			{
				Canvas.ForceUpdateCanvases();
			}
		}

		// Token: 0x060088E4 RID: 35044 RVA: 0x0013E6FB File Offset: 0x0013C8FB
		public virtual void StopMovement()
		{
			this.m_Velocity = Vector2.zero;
		}

		// Token: 0x060088E5 RID: 35045 RVA: 0x0013E708 File Offset: 0x0013C908
		public virtual void OnScroll(PointerEventData data)
		{
			if (!this.IsActive())
			{
				return;
			}
			this.EnsureLayoutHasRebuilt();
			this.UpdateBounds();
			Vector2 scrollDelta = data.scrollDelta;
			scrollDelta.y *= -1f;
			if (this.vertical && !this.horizontal)
			{
				if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
				{
					scrollDelta.y = scrollDelta.x;
				}
				scrollDelta.x = 0f;
			}
			if (this.horizontal && !this.vertical)
			{
				if (Mathf.Abs(scrollDelta.y) > Mathf.Abs(scrollDelta.x))
				{
					scrollDelta.x = scrollDelta.y;
				}
				scrollDelta.y = 0f;
			}
			if (data.IsScrolling())
			{
				this.m_Scrolling = true;
			}
			Vector2 vector = this.m_Content.anchoredPosition;
			vector += scrollDelta * this.m_ScrollSensitivity;
			if (this.m_MovementType == ScrollRectPublic.MovementType.Clamped)
			{
				vector += this.CalculateOffset(vector - this.m_Content.anchoredPosition);
			}
			this.SetContentAnchoredPosition(vector);
			this.UpdateBounds();
		}

		// Token: 0x060088E6 RID: 35046 RVA: 0x0013E825 File Offset: 0x0013CA25
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.m_Velocity = Vector2.zero;
		}

		// Token: 0x060088E7 RID: 35047 RVA: 0x0013E83C File Offset: 0x0013CA3C
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			if (!this.IsActive())
			{
				return;
			}
			this.UpdateBounds();
			this.m_PointerStartLocalCursor = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewRect, eventData.position, eventData.pressEventCamera, out this.m_PointerStartLocalCursor);
			this.m_ContentStartPosition = this.m_Content.anchoredPosition;
			this.m_Dragging = true;
		}

		// Token: 0x060088E8 RID: 35048 RVA: 0x0013E8A2 File Offset: 0x0013CAA2
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.m_Dragging = false;
		}

		// Token: 0x060088E9 RID: 35049 RVA: 0x0013E8B4 File Offset: 0x0013CAB4
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!this.m_Dragging)
			{
				return;
			}
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			if (!this.IsActive())
			{
				return;
			}
			Vector2 a;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewRect, eventData.position, eventData.pressEventCamera, out a))
			{
				return;
			}
			this.UpdateBounds();
			Vector2 b = a - this.m_PointerStartLocalCursor;
			Vector2 vector = this.m_ContentStartPosition + b;
			Vector2 vector2 = this.CalculateOffset(vector - this.m_Content.anchoredPosition);
			vector += vector2;
			if (this.m_MovementType == ScrollRectPublic.MovementType.Elastic)
			{
				if (vector2.x != 0f)
				{
					vector.x -= ScrollRectPublic.RubberDelta(vector2.x, this.m_ViewBounds.size.x);
				}
				if (vector2.y != 0f)
				{
					vector.y -= ScrollRectPublic.RubberDelta(vector2.y, this.m_ViewBounds.size.y);
				}
			}
			this.SetContentAnchoredPosition(vector);
		}

		// Token: 0x060088EA RID: 35050 RVA: 0x0013E9B4 File Offset: 0x0013CBB4
		protected virtual void SetContentAnchoredPosition(Vector2 position)
		{
			if (!this.m_Horizontal)
			{
				position.x = this.m_Content.anchoredPosition.x;
			}
			if (!this.m_Vertical)
			{
				position.y = this.m_Content.anchoredPosition.y;
			}
			if (position != this.m_Content.anchoredPosition)
			{
				this.m_Content.anchoredPosition = position;
				this.UpdateBounds();
			}
		}

		// Token: 0x060088EB RID: 35051 RVA: 0x0013EA24 File Offset: 0x0013CC24
		protected virtual void LateUpdate()
		{
			if (!this.m_Content)
			{
				return;
			}
			this.EnsureLayoutHasRebuilt();
			this.UpdateBounds();
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			Vector2 vector = this.CalculateOffset(Vector2.zero);
			if (unscaledDeltaTime > 0f)
			{
				if (!this.m_Dragging && (vector != Vector2.zero || this.m_Velocity != Vector2.zero))
				{
					Vector2 vector2 = this.m_Content.anchoredPosition;
					for (int i = 0; i < 2; i++)
					{
						if (this.m_MovementType == ScrollRectPublic.MovementType.Elastic && vector[i] != 0f)
						{
							float num = this.m_Velocity[i];
							float num2 = this.m_Elasticity;
							if (this.m_Scrolling)
							{
								num2 *= 3f;
							}
							vector2[i] = Mathf.SmoothDamp(this.m_Content.anchoredPosition[i], this.m_Content.anchoredPosition[i] + vector[i], ref num, num2, float.PositiveInfinity, unscaledDeltaTime);
							if (Mathf.Abs(num) < 1f)
							{
								num = 0f;
							}
							this.m_Velocity[i] = num;
						}
						else if (this.m_Inertia)
						{
							ref Vector2 ptr = ref this.m_Velocity;
							int index = i;
							ptr[index] *= Mathf.Pow(this.m_DecelerationRate, unscaledDeltaTime);
							if (Mathf.Abs(this.m_Velocity[i]) < 1f)
							{
								this.m_Velocity[i] = 0f;
							}
							ptr = ref vector2;
							index = i;
							ptr[index] += this.m_Velocity[i] * unscaledDeltaTime;
						}
						else
						{
							this.m_Velocity[i] = 0f;
						}
					}
					if (this.m_MovementType == ScrollRectPublic.MovementType.Clamped)
					{
						vector = this.CalculateOffset(vector2 - this.m_Content.anchoredPosition);
						vector2 += vector;
					}
					this.SetContentAnchoredPosition(vector2);
				}
				if (this.m_Dragging && this.m_Inertia)
				{
					Vector3 b = (this.m_Content.anchoredPosition - this.m_PrevPosition) / unscaledDeltaTime;
					this.m_Velocity = Vector3.Lerp(this.m_Velocity, b, unscaledDeltaTime * 10f);
				}
			}
			if (this.m_ViewBounds != this.m_PrevViewBounds || this.m_ContentBounds != this.m_PrevContentBounds || this.m_Content.anchoredPosition != this.m_PrevPosition)
			{
				this.UpdateScrollbars(vector);
				UISystemProfilerApi.AddMarker("ScrollRect.value", this);
				this.m_OnValueChanged.Invoke(this.normalizedPosition);
				this.UpdatePrevData();
			}
			this.UpdateScrollbarVisibility();
			this.m_Scrolling = false;
		}

		// Token: 0x060088EC RID: 35052 RVA: 0x0013ECFC File Offset: 0x0013CEFC
		protected void UpdatePrevData()
		{
			if (this.m_Content == null)
			{
				this.m_PrevPosition = Vector2.zero;
			}
			else
			{
				this.m_PrevPosition = this.m_Content.anchoredPosition;
			}
			this.m_PrevViewBounds = this.m_ViewBounds;
			this.m_PrevContentBounds = this.m_ContentBounds;
		}

		// Token: 0x060088ED RID: 35053 RVA: 0x0013ED50 File Offset: 0x0013CF50
		protected void UpdateScrollbars(Vector2 offset)
		{
			if (this.m_HorizontalScrollbar)
			{
				if (this.m_ContentBounds.size.x > 0f)
				{
					this.m_HorizontalScrollbar.size = Mathf.Clamp01((this.m_ViewBounds.size.x - Mathf.Abs(offset.x)) / this.m_ContentBounds.size.x);
				}
				else
				{
					this.m_HorizontalScrollbar.size = 1f;
				}
				this.m_HorizontalScrollbar.value = this.horizontalNormalizedPosition;
			}
			if (this.m_VerticalScrollbar)
			{
				if (this.m_ContentBounds.size.y > 0f)
				{
					this.m_VerticalScrollbar.size = Mathf.Clamp01((this.m_ViewBounds.size.y - Mathf.Abs(offset.y)) / this.m_ContentBounds.size.y);
				}
				else
				{
					this.m_VerticalScrollbar.size = 1f;
				}
				this.m_VerticalScrollbar.value = this.verticalNormalizedPosition;
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x060088EE RID: 35054 RVA: 0x0013EE65 File Offset: 0x0013D065
		// (set) Token: 0x060088EF RID: 35055 RVA: 0x0013EE78 File Offset: 0x0013D078
		public Vector2 normalizedPosition
		{
			get
			{
				return new Vector2(this.horizontalNormalizedPosition, this.verticalNormalizedPosition);
			}
			set
			{
				this.SetNormalizedPosition(value.x, 0);
				this.SetNormalizedPosition(value.y, 1);
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x060088F0 RID: 35056 RVA: 0x0013EE94 File Offset: 0x0013D094
		// (set) Token: 0x060088F1 RID: 35057 RVA: 0x0013EF5B File Offset: 0x0013D15B
		public float horizontalNormalizedPosition
		{
			get
			{
				this.UpdateBounds();
				if (this.m_ContentBounds.size.x <= this.m_ViewBounds.size.x || Mathf.Approximately(this.m_ContentBounds.size.x, this.m_ViewBounds.size.x))
				{
					return (float)((this.m_ViewBounds.min.x > this.m_ContentBounds.min.x) ? 1 : 0);
				}
				return (this.m_ViewBounds.min.x - this.m_ContentBounds.min.x) / (this.m_ContentBounds.size.x - this.m_ViewBounds.size.x);
			}
			set
			{
				this.SetNormalizedPosition(value, 0);
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x060088F2 RID: 35058 RVA: 0x0013EF68 File Offset: 0x0013D168
		// (set) Token: 0x060088F3 RID: 35059 RVA: 0x0013F02F File Offset: 0x0013D22F
		public float verticalNormalizedPosition
		{
			get
			{
				this.UpdateBounds();
				if (this.m_ContentBounds.size.y <= this.m_ViewBounds.size.y || Mathf.Approximately(this.m_ContentBounds.size.y, this.m_ViewBounds.size.y))
				{
					return (float)((this.m_ViewBounds.min.y > this.m_ContentBounds.min.y) ? 1 : 0);
				}
				return (this.m_ViewBounds.min.y - this.m_ContentBounds.min.y) / (this.m_ContentBounds.size.y - this.m_ViewBounds.size.y);
			}
			set
			{
				this.SetNormalizedPosition(value, 1);
			}
		}

		// Token: 0x060088F4 RID: 35060 RVA: 0x0013EF5B File Offset: 0x0013D15B
		protected void SetHorizontalNormalizedPosition(float value)
		{
			this.SetNormalizedPosition(value, 0);
		}

		// Token: 0x060088F5 RID: 35061 RVA: 0x0013F02F File Offset: 0x0013D22F
		protected void SetVerticalNormalizedPosition(float value)
		{
			this.SetNormalizedPosition(value, 1);
		}

		// Token: 0x060088F6 RID: 35062 RVA: 0x0013F03C File Offset: 0x0013D23C
		protected virtual void SetNormalizedPosition(float value, int axis)
		{
			this.EnsureLayoutHasRebuilt();
			this.UpdateBounds();
			float num = this.m_ContentBounds.size[axis] - this.m_ViewBounds.size[axis];
			float num2 = this.m_ViewBounds.min[axis] - value * num;
			float num3 = this.m_Content.anchoredPosition[axis] + num2 - this.m_ContentBounds.min[axis];
			Vector3 v = this.m_Content.anchoredPosition;
			if (Mathf.Abs(v[axis] - num3) > 0.01f)
			{
				v[axis] = num3;
				this.m_Content.anchoredPosition = v;
				this.m_Velocity[axis] = 0f;
				this.UpdateBounds();
			}
		}

		// Token: 0x060088F7 RID: 35063 RVA: 0x0013F121 File Offset: 0x0013D321
		protected static float RubberDelta(float overStretching, float viewSize)
		{
			return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
		}

		// Token: 0x060088F8 RID: 35064 RVA: 0x0013F14C File Offset: 0x0013D34C
		protected override void OnRectTransformDimensionsChange()
		{
			this.SetDirty();
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x060088F9 RID: 35065 RVA: 0x0013F154 File Offset: 0x0013D354
		protected bool hScrollingNeeded
		{
			get
			{
				return !Application.isPlaying || this.m_ContentBounds.size.x > this.m_ViewBounds.size.x + 0.01f;
			}
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x060088FA RID: 35066 RVA: 0x0013F187 File Offset: 0x0013D387
		protected bool vScrollingNeeded
		{
			get
			{
				return !Application.isPlaying || this.m_ContentBounds.size.y > this.m_ViewBounds.size.y + 0.01f;
			}
		}

		// Token: 0x060088FB RID: 35067 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x060088FC RID: 35068 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x060088FD RID: 35069 RVA: 0x0013F1BA File Offset: 0x0013D3BA
		public virtual float minWidth
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x060088FE RID: 35070 RVA: 0x0013F1BA File Offset: 0x0013D3BA
		public virtual float preferredWidth
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x060088FF RID: 35071 RVA: 0x0013F1BA File Offset: 0x0013D3BA
		public virtual float flexibleWidth
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06008900 RID: 35072 RVA: 0x0013F1BA File Offset: 0x0013D3BA
		public virtual float minHeight
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06008901 RID: 35073 RVA: 0x0013F1BA File Offset: 0x0013D3BA
		public virtual float preferredHeight
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06008902 RID: 35074 RVA: 0x0013F1BA File Offset: 0x0013D3BA
		public virtual float flexibleHeight
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06008903 RID: 35075 RVA: 0x0013F1C1 File Offset: 0x0013D3C1
		public virtual int layoutPriority
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06008904 RID: 35076 RVA: 0x0013F1C4 File Offset: 0x0013D3C4
		public virtual void SetLayoutHorizontal()
		{
			this.m_Tracker.Clear();
			this.UpdateCachedData();
			if (this.m_HSliderExpand || this.m_VSliderExpand)
			{
				this.m_Tracker.Add(this, this.viewRect, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaX | DrivenTransformProperties.SizeDeltaY);
				this.viewRect.anchorMin = Vector2.zero;
				this.viewRect.anchorMax = Vector2.one;
				this.viewRect.sizeDelta = Vector2.zero;
				this.viewRect.anchoredPosition = Vector2.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content);
				this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
				this.m_ContentBounds = this.GetBounds();
			}
			if (this.m_VSliderExpand && this.vScrollingNeeded)
			{
				this.viewRect.sizeDelta = new Vector2(-(this.m_VSliderWidth + this.m_VerticalScrollbarSpacing), this.viewRect.sizeDelta.y);
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content);
				this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
				this.m_ContentBounds = this.GetBounds();
			}
			if (this.m_HSliderExpand && this.hScrollingNeeded)
			{
				this.viewRect.sizeDelta = new Vector2(this.viewRect.sizeDelta.x, -(this.m_HSliderHeight + this.m_HorizontalScrollbarSpacing));
				this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
				this.m_ContentBounds = this.GetBounds();
			}
			if (this.m_VSliderExpand && this.vScrollingNeeded && this.viewRect.sizeDelta.x == 0f && this.viewRect.sizeDelta.y < 0f)
			{
				this.viewRect.sizeDelta = new Vector2(-(this.m_VSliderWidth + this.m_VerticalScrollbarSpacing), this.viewRect.sizeDelta.y);
			}
		}

		// Token: 0x06008905 RID: 35077 RVA: 0x0013F428 File Offset: 0x0013D628
		public virtual void SetLayoutVertical()
		{
			this.UpdateScrollbarLayout();
			this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
			this.m_ContentBounds = this.GetBounds();
		}

		// Token: 0x06008906 RID: 35078 RVA: 0x0013F482 File Offset: 0x0013D682
		private void UpdateScrollbarVisibility()
		{
			ScrollRectPublic.UpdateOneScrollbarVisibility(this.vScrollingNeeded, this.m_Vertical, this.m_VerticalScrollbarVisibility, this.m_VerticalScrollbar);
			ScrollRectPublic.UpdateOneScrollbarVisibility(this.hScrollingNeeded, this.m_Horizontal, this.m_HorizontalScrollbarVisibility, this.m_HorizontalScrollbar);
		}

		// Token: 0x06008907 RID: 35079 RVA: 0x0013F4C0 File Offset: 0x0013D6C0
		protected static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollRectPublic.ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar)
		{
			if (scrollbar)
			{
				if (scrollbarVisibility == ScrollRectPublic.ScrollbarVisibility.Permanent)
				{
					if (scrollbar.gameObject.activeSelf != xAxisEnabled)
					{
						scrollbar.gameObject.SetActive(xAxisEnabled);
						return;
					}
				}
				else if (scrollbar.gameObject.activeSelf != xScrollingNeeded)
				{
					scrollbar.gameObject.SetActive(xScrollingNeeded);
				}
			}
		}

		// Token: 0x06008908 RID: 35080 RVA: 0x0013F510 File Offset: 0x0013D710
		private void UpdateScrollbarLayout()
		{
			if (this.m_VSliderExpand && this.m_HorizontalScrollbar)
			{
				this.m_Tracker.Add(this, this.m_HorizontalScrollbarRect, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.SizeDeltaX);
				this.m_HorizontalScrollbarRect.anchorMin = new Vector2(0f, this.m_HorizontalScrollbarRect.anchorMin.y);
				this.m_HorizontalScrollbarRect.anchorMax = new Vector2(1f, this.m_HorizontalScrollbarRect.anchorMax.y);
				this.m_HorizontalScrollbarRect.anchoredPosition = new Vector2(0f, this.m_HorizontalScrollbarRect.anchoredPosition.y);
				if (this.vScrollingNeeded)
				{
					this.m_HorizontalScrollbarRect.sizeDelta = new Vector2(-(this.m_VSliderWidth + this.m_VerticalScrollbarSpacing), this.m_HorizontalScrollbarRect.sizeDelta.y);
				}
				else
				{
					this.m_HorizontalScrollbarRect.sizeDelta = new Vector2(0f, this.m_HorizontalScrollbarRect.sizeDelta.y);
				}
			}
			if (this.m_HSliderExpand && this.m_VerticalScrollbar)
			{
				this.m_Tracker.Add(this, this.m_VerticalScrollbarRect, DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaY);
				this.m_VerticalScrollbarRect.anchorMin = new Vector2(this.m_VerticalScrollbarRect.anchorMin.x, 0f);
				this.m_VerticalScrollbarRect.anchorMax = new Vector2(this.m_VerticalScrollbarRect.anchorMax.x, 1f);
				this.m_VerticalScrollbarRect.anchoredPosition = new Vector2(this.m_VerticalScrollbarRect.anchoredPosition.x, 0f);
				if (this.hScrollingNeeded)
				{
					this.m_VerticalScrollbarRect.sizeDelta = new Vector2(this.m_VerticalScrollbarRect.sizeDelta.x, -(this.m_HSliderHeight + this.m_HorizontalScrollbarSpacing));
					return;
				}
				this.m_VerticalScrollbarRect.sizeDelta = new Vector2(this.m_VerticalScrollbarRect.sizeDelta.x, 0f);
			}
		}

		// Token: 0x06008909 RID: 35081 RVA: 0x0013F718 File Offset: 0x0013D918
		protected void UpdateBounds()
		{
			this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
			this.m_ContentBounds = this.GetBounds();
			if (this.m_Content == null)
			{
				return;
			}
			Vector3 size = this.m_ContentBounds.size;
			Vector3 center = this.m_ContentBounds.center;
			Vector2 pivot = this.m_Content.pivot;
			ScrollRectPublic.AdjustBounds(ref this.m_ViewBounds, ref pivot, ref size, ref center);
			this.m_ContentBounds.size = size;
			this.m_ContentBounds.center = center;
			if (this.movementType == ScrollRectPublic.MovementType.Clamped)
			{
				Vector2 zero = Vector2.zero;
				if (this.m_ViewBounds.max.x > this.m_ContentBounds.max.x)
				{
					zero.x = Math.Min(this.m_ViewBounds.min.x - this.m_ContentBounds.min.x, this.m_ViewBounds.max.x - this.m_ContentBounds.max.x);
				}
				else if (this.m_ViewBounds.min.x < this.m_ContentBounds.min.x)
				{
					zero.x = Math.Max(this.m_ViewBounds.min.x - this.m_ContentBounds.min.x, this.m_ViewBounds.max.x - this.m_ContentBounds.max.x);
				}
				if (this.m_ViewBounds.min.y < this.m_ContentBounds.min.y)
				{
					zero.y = Math.Max(this.m_ViewBounds.min.y - this.m_ContentBounds.min.y, this.m_ViewBounds.max.y - this.m_ContentBounds.max.y);
				}
				else if (this.m_ViewBounds.max.y > this.m_ContentBounds.max.y)
				{
					zero.y = Math.Min(this.m_ViewBounds.min.y - this.m_ContentBounds.min.y, this.m_ViewBounds.max.y - this.m_ContentBounds.max.y);
				}
				if (zero.sqrMagnitude > 1E-45f)
				{
					center = this.m_Content.anchoredPosition + zero;
					if (!this.m_Horizontal)
					{
						center.x = this.m_Content.anchoredPosition.x;
					}
					if (!this.m_Vertical)
					{
						center.y = this.m_Content.anchoredPosition.y;
					}
					ScrollRectPublic.AdjustBounds(ref this.m_ViewBounds, ref pivot, ref size, ref center);
				}
			}
		}

		// Token: 0x0600890A RID: 35082 RVA: 0x0013FA14 File Offset: 0x0013DC14
		internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos)
		{
			Vector3 vector = viewBounds.size - contentSize;
			if (vector.x > 0f)
			{
				contentPos.x -= vector.x * (contentPivot.x - 0.5f);
				contentSize.x = viewBounds.size.x;
			}
			if (vector.y > 0f)
			{
				contentPos.y -= vector.y * (contentPivot.y - 0.5f);
				contentSize.y = viewBounds.size.y;
			}
		}

		// Token: 0x0600890B RID: 35083 RVA: 0x0013FAAC File Offset: 0x0013DCAC
		protected Bounds GetBounds()
		{
			if (this.m_Content == null)
			{
				return default(Bounds);
			}
			this.m_Content.GetWorldCorners(this.m_Corners);
			Matrix4x4 worldToLocalMatrix = this.viewRect.worldToLocalMatrix;
			return ScrollRectPublic.InternalGetBounds(this.m_Corners, ref worldToLocalMatrix);
		}

		// Token: 0x0600890C RID: 35084 RVA: 0x0013FAFC File Offset: 0x0013DCFC
		internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix)
		{
			Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			for (int i = 0; i < 4; i++)
			{
				Vector3 lhs = viewWorldToLocalMatrix.MultiplyPoint3x4(corners[i]);
				vector = Vector3.Min(lhs, vector);
				vector2 = Vector3.Max(lhs, vector2);
			}
			Bounds result = new Bounds(vector, Vector3.zero);
			result.Encapsulate(vector2);
			return result;
		}

		// Token: 0x0600890D RID: 35085 RVA: 0x0013FB73 File Offset: 0x0013DD73
		protected Vector2 CalculateOffset(Vector2 delta)
		{
			return ScrollRectPublic.InternalCalculateOffset(ref this.m_ViewBounds, ref this.m_ContentBounds, this.m_Horizontal, this.m_Vertical, this.m_MovementType, ref delta);
		}

		// Token: 0x0600890E RID: 35086 RVA: 0x0013FB9C File Offset: 0x0013DD9C
		internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, ScrollRectPublic.MovementType movementType, ref Vector2 delta)
		{
			Vector2 zero = Vector2.zero;
			if (movementType == ScrollRectPublic.MovementType.Unrestricted)
			{
				return zero;
			}
			Vector2 vector = contentBounds.min;
			Vector2 vector2 = contentBounds.max;
			if (horizontal)
			{
				vector.x += delta.x;
				vector2.x += delta.x;
				float num = viewBounds.max.x - vector2.x;
				float num2 = viewBounds.min.x - vector.x;
				if (num2 < -0.001f)
				{
					zero.x = num2;
				}
				else if (num > 0.001f)
				{
					zero.x = num;
				}
			}
			if (vertical)
			{
				vector.y += delta.y;
				vector2.y += delta.y;
				float num3 = viewBounds.max.y - vector2.y;
				float num4 = viewBounds.min.y - vector.y;
				if (num3 > 0.001f)
				{
					zero.y = num3;
				}
				else if (num4 < -0.001f)
				{
					zero.y = num4;
				}
			}
			return zero;
		}

		// Token: 0x0600890F RID: 35087 RVA: 0x0013FCB5 File Offset: 0x0013DEB5
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
		}

		// Token: 0x06008910 RID: 35088 RVA: 0x0013FCCB File Offset: 0x0013DECB
		protected void SetDirtyCaching()
		{
			if (!this.IsActive())
			{
				return;
			}
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			this.m_ViewRect = null;
		}

		// Token: 0x06008911 RID: 35089 RVA: 0x0013FCEE File Offset: 0x0013DEEE
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x040040C9 RID: 16585
		[SerializeField]
		protected RectTransform m_Content;

		// Token: 0x040040CA RID: 16586
		[SerializeField]
		protected bool m_Horizontal = true;

		// Token: 0x040040CB RID: 16587
		[SerializeField]
		protected bool m_Vertical = true;

		// Token: 0x040040CC RID: 16588
		[SerializeField]
		protected ScrollRectPublic.MovementType m_MovementType = ScrollRectPublic.MovementType.Elastic;

		// Token: 0x040040CD RID: 16589
		[SerializeField]
		protected float m_Elasticity = 0.1f;

		// Token: 0x040040CE RID: 16590
		[SerializeField]
		protected bool m_Inertia = true;

		// Token: 0x040040CF RID: 16591
		[SerializeField]
		protected float m_DecelerationRate = 0.135f;

		// Token: 0x040040D0 RID: 16592
		[SerializeField]
		protected float m_ScrollSensitivity = 1f;

		// Token: 0x040040D1 RID: 16593
		[SerializeField]
		protected RectTransform m_Viewport;

		// Token: 0x040040D2 RID: 16594
		[SerializeField]
		protected Scrollbar m_HorizontalScrollbar;

		// Token: 0x040040D3 RID: 16595
		[SerializeField]
		protected Scrollbar m_VerticalScrollbar;

		// Token: 0x040040D4 RID: 16596
		[SerializeField]
		protected ScrollRectPublic.ScrollbarVisibility m_HorizontalScrollbarVisibility;

		// Token: 0x040040D5 RID: 16597
		[SerializeField]
		protected ScrollRectPublic.ScrollbarVisibility m_VerticalScrollbarVisibility;

		// Token: 0x040040D6 RID: 16598
		[SerializeField]
		protected float m_HorizontalScrollbarSpacing;

		// Token: 0x040040D7 RID: 16599
		[SerializeField]
		protected float m_VerticalScrollbarSpacing;

		// Token: 0x040040D8 RID: 16600
		[SerializeField]
		protected ScrollRectPublic.ScrollRectEvent m_OnValueChanged = new ScrollRectPublic.ScrollRectEvent();

		// Token: 0x040040D9 RID: 16601
		protected Vector2 m_PointerStartLocalCursor = Vector2.zero;

		// Token: 0x040040DA RID: 16602
		protected Vector2 m_ContentStartPosition = Vector2.zero;

		// Token: 0x040040DB RID: 16603
		protected RectTransform m_ViewRect;

		// Token: 0x040040DC RID: 16604
		protected Bounds m_ContentBounds;

		// Token: 0x040040DD RID: 16605
		protected Bounds m_ViewBounds;

		// Token: 0x040040DE RID: 16606
		protected Vector2 m_Velocity;

		// Token: 0x040040DF RID: 16607
		protected bool m_Dragging;

		// Token: 0x040040E0 RID: 16608
		protected bool m_Scrolling;

		// Token: 0x040040E1 RID: 16609
		protected Vector2 m_PrevPosition = Vector2.zero;

		// Token: 0x040040E2 RID: 16610
		protected Bounds m_PrevContentBounds;

		// Token: 0x040040E3 RID: 16611
		protected Bounds m_PrevViewBounds;

		// Token: 0x040040E4 RID: 16612
		[NonSerialized]
		protected bool m_HasRebuiltLayout;

		// Token: 0x040040E5 RID: 16613
		protected bool m_HSliderExpand;

		// Token: 0x040040E6 RID: 16614
		protected bool m_VSliderExpand;

		// Token: 0x040040E7 RID: 16615
		protected float m_HSliderHeight;

		// Token: 0x040040E8 RID: 16616
		protected float m_VSliderWidth;

		// Token: 0x040040E9 RID: 16617
		[NonSerialized]
		protected RectTransform m_Rect;

		// Token: 0x040040EA RID: 16618
		protected RectTransform m_HorizontalScrollbarRect;

		// Token: 0x040040EB RID: 16619
		protected RectTransform m_VerticalScrollbarRect;

		// Token: 0x040040EC RID: 16620
		protected DrivenRectTransformTracker m_Tracker;

		// Token: 0x040040ED RID: 16621
		protected readonly Vector3[] m_Corners = new Vector3[4];

		// Token: 0x020011FD RID: 4605
		public enum MovementType
		{
			// Token: 0x040040EF RID: 16623
			Unrestricted,
			// Token: 0x040040F0 RID: 16624
			Elastic,
			// Token: 0x040040F1 RID: 16625
			Clamped
		}

		// Token: 0x020011FE RID: 4606
		public enum ScrollbarVisibility
		{
			// Token: 0x040040F3 RID: 16627
			Permanent,
			// Token: 0x040040F4 RID: 16628
			AutoHide,
			// Token: 0x040040F5 RID: 16629
			AutoHideAndExpandViewport
		}

		// Token: 0x020011FF RID: 4607
		[Serializable]
		public class ScrollRectEvent : UnityEvent<Vector2>
		{
		}
	}
}
