using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011CE RID: 4558
	public class CarouselScrollView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		// Token: 0x0600878E RID: 34702 RVA: 0x0013B654 File Offset: 0x00139854
		public void LateUpdate()
		{
			if (this.autoMove == MoveDirection.None || this.children.Count <= 1)
			{
				return;
			}
			this.sinceLastMove += Time.deltaTime;
			if (this.sinceLastMove >= this.moveInterval)
			{
				this.sinceLastMove = 0f;
				if (this.autoMove == MoveDirection.Right || this.autoMove == MoveDirection.Up)
				{
					this.NextPage();
					return;
				}
				this.PreviousPage();
			}
		}

		// Token: 0x0600878F RID: 34703 RVA: 0x0013B6C4 File Offset: 0x001398C4
		public void Move(Vector2 delta)
		{
			Vector2 vector = this.m_Content.anchoredPosition + delta;
			Vector2 vector2 = new Vector2((float)Mathf.FloorToInt(vector.x / this.step.x), (float)Mathf.FloorToInt(vector.y / this.step.y));
			if (delta.x > 0f)
			{
				vector2.x += 1f;
			}
			if (delta.y > 0f)
			{
				vector2.y += 1f;
			}
			Vector2 anchoredPosition = this.m_Content.anchoredPosition;
			anchoredPosition.x = vector2.x * this.step.x;
			anchoredPosition.y = vector2.y * this.step.y;
			float num = 0.4f * (anchoredPosition - this.m_Content.anchoredPosition).magnitude / this.step.x;
			Tweener tweener = this.tweener;
			if (tweener != null)
			{
				tweener.Kill(false);
			}
			this.tweener = DOTween.To(() => this.m_Content.anchoredPosition, delegate(Vector2 x)
			{
				this.SetContentAnchoredPosition(x);
				this.UpdateBounds();
			}, anchoredPosition, num).OnComplete(new TweenCallback(this.UpdateIndicator));
			this.sinceLastMove = 0f;
		}

		// Token: 0x06008790 RID: 34704 RVA: 0x0013B812 File Offset: 0x00139A12
		[Button]
		public void NextPage()
		{
			this.Move(-this.step * 0.8f);
		}

		// Token: 0x06008791 RID: 34705 RVA: 0x0013B82F File Offset: 0x00139A2F
		[Button]
		public void PreviousPage()
		{
			this.Move(this.step * 0.8f);
		}

		// Token: 0x06008792 RID: 34706 RVA: 0x0013B847 File Offset: 0x00139A47
		private void Start()
		{
			this.OnTransformChildrenChanged();
		}

		// Token: 0x06008793 RID: 34707 RVA: 0x0013B84F File Offset: 0x00139A4F
		private void OnDisable()
		{
			this.m_Dragging = false;
			this.m_Scrolling = false;
		}

		// Token: 0x06008794 RID: 34708 RVA: 0x0013B860 File Offset: 0x00139A60
		public void OnDrag(PointerEventData eventData)
		{
			if (!this.m_Dragging)
			{
				return;
			}
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			Vector2 a;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_Viewport, eventData.position, eventData.pressEventCamera, out a))
			{
				return;
			}
			Vector2 b = a - this.m_PointerStartLocalCursor;
			Vector2 contentAnchoredPosition = this.m_ContentStartPosition + b;
			this.SetContentAnchoredPosition(contentAnchoredPosition);
			this.UpdateBounds();
		}

		// Token: 0x06008795 RID: 34709 RVA: 0x0013B8C4 File Offset: 0x00139AC4
		public void OnBeginDrag(PointerEventData eventData)
		{
			Vector2 pointerStartLocalCursor;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_Viewport, eventData.position, eventData.pressEventCamera, out pointerStartLocalCursor))
			{
				return;
			}
			this.m_PointerStartLocalCursor = pointerStartLocalCursor;
			this.m_ContentStartPosition = this.m_Content.anchoredPosition;
			this.m_Dragging = true;
		}

		// Token: 0x06008796 RID: 34710 RVA: 0x0013B90C File Offset: 0x00139B0C
		public void OnEndDrag(PointerEventData eventData)
		{
			Vector2 pointerStartLocalCursor;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_Viewport, eventData.position, eventData.pressEventCamera, out pointerStartLocalCursor))
			{
				return;
			}
			this.m_PointerStartLocalCursor = pointerStartLocalCursor;
			this.m_Dragging = false;
			this.Move(eventData.delta.normalized);
		}

		// Token: 0x06008797 RID: 34711 RVA: 0x0013B958 File Offset: 0x00139B58
		private void UpdateIndicator()
		{
			if (this.children.Count == 0)
			{
				return;
			}
			UnityEvent<int> unityEvent = this.onChangeTotalPage;
			if (unityEvent != null)
			{
				unityEvent.Invoke(this.children.Count);
			}
			Transform item = this.GetCurrent().Item1;
			int arg = this.childrenOrigin.IndexOf(item as RectTransform);
			UnityEvent<int> unityEvent2 = this.onChangePage;
			if (unityEvent2 == null)
			{
				return;
			}
			unityEvent2.Invoke(arg);
		}

		// Token: 0x06008798 RID: 34712 RVA: 0x0013B9BE File Offset: 0x00139BBE
		[Button]
		private void UpdateBounds()
		{
			if (this.children.Count == 0)
			{
				return;
			}
			while (this.<UpdateBounds>g__run|29_1())
			{
			}
		}

		// Token: 0x06008799 RID: 34713 RVA: 0x0013B9D8 File Offset: 0x00139BD8
		private void SetContentAnchoredPosition(Vector2 position)
		{
			if (this.children.Count <= 1)
			{
				return;
			}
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
			}
		}

		// Token: 0x0600879A RID: 34714 RVA: 0x0013BA54 File Offset: 0x00139C54
		private void ReloadChildren(List<Transform> list = null)
		{
			if (list == null)
			{
				list = this.GetChildren();
			}
			this.children = (from x in list
			select x as RectTransform).ToList<RectTransform>();
			this.childrenOrigin = new List<RectTransform>(this.children);
			UnityEvent<int> unityEvent = this.onChangeTotalPage;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this.children.Count);
		}

		// Token: 0x0600879B RID: 34715 RVA: 0x0013BAC8 File Offset: 0x00139CC8
		private void OnTransformChildrenChanged()
		{
			this.ReloadChildren(null);
			base.SendMessage("RebuildLayout", Application.isPlaying);
		}

		// Token: 0x0600879C RID: 34716 RVA: 0x0013BAE6 File Offset: 0x00139CE6
		private void Update()
		{
			if (CarouselScrollView.CompareListTransform(this.GetChildren(), this.children))
			{
				return;
			}
			this.OnTransformChildrenChanged();
		}

		// Token: 0x0600879D RID: 34717 RVA: 0x0013BB04 File Offset: 0x00139D04
		private static bool CompareListTransform(IReadOnlyList<Transform> l1, IReadOnlyList<RectTransform> l2)
		{
			if (l1.Count != l2.Count)
			{
				return false;
			}
			for (int i = 0; i < l1.Count; i++)
			{
				if (l1[i].gameObject != l2[i].gameObject)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600879E RID: 34718 RVA: 0x0013BB54 File Offset: 0x00139D54
		private List<Transform> GetChildren()
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < this.m_Content.childCount; i++)
			{
				Transform child = this.m_Content.GetChild(i);
				if (child.gameObject.activeSelf)
				{
					list.Add(child);
				}
			}
			return list;
		}

		// Token: 0x0600879F RID: 34719 RVA: 0x0013BBA0 File Offset: 0x00139DA0
		[Button]
		private void RebuildLayout()
		{
			this.m_Content.anchoredPosition = Vector2.zero;
			if (this.children.Count == 0)
			{
				this.ReloadChildren(null);
			}
			for (int i = 0; i < this.children.Count; i++)
			{
				this.children[i].anchoredPosition = this.offset + (float)i * this.step;
			}
			this.UpdateIndicator();
		}

		// Token: 0x060087A0 RID: 34720 RVA: 0x0013BC18 File Offset: 0x00139E18
		private ValueTuple<Transform, int> GetCurrent()
		{
			float num = float.MaxValue;
			int num2 = -1;
			for (int i = 0; i < this.children.Count; i++)
			{
				RectTransform rectTransform = this.children[i];
				float magnitude = this.<GetCurrent>g__distance|37_0(rectTransform.anchoredPosition).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					num2 = i;
				}
			}
			return new ValueTuple<Transform, int>(this.children[num2], num2);
		}

		// Token: 0x060087A4 RID: 34724 RVA: 0x0013BCFE File Offset: 0x00139EFE
		[CompilerGenerated]
		private Vector2 <UpdateBounds>g__distance|29_0(Vector2 childPos)
		{
			return childPos + this.m_Content.anchoredPosition;
		}

		// Token: 0x060087A5 RID: 34725 RVA: 0x0013BD14 File Offset: 0x00139F14
		[CompilerGenerated]
		private bool <UpdateBounds>g__run|29_1()
		{
			RectTransform rectTransform = this.children[0];
			RectTransform rectTransform2 = this.children[this.children.Count - 1];
			float magnitude = this.<UpdateBounds>g__distance|29_0(rectTransform.anchoredPosition).magnitude;
			float magnitude2 = this.<UpdateBounds>g__distance|29_0(rectTransform2.anchoredPosition).magnitude;
			if (Mathf.Abs(magnitude - magnitude2) < 2f)
			{
				return false;
			}
			if (magnitude > magnitude2)
			{
				Vector2 vector = rectTransform2.anchoredPosition + this.step;
				if (this.<UpdateBounds>g__distance|29_0(vector).magnitude < magnitude)
				{
					this.children.RemoveAt(0);
					this.children.Add(rectTransform);
					rectTransform.SetAsLastSibling();
					rectTransform.anchoredPosition = vector;
					return true;
				}
			}
			else
			{
				Vector2 vector2 = rectTransform.anchoredPosition - this.step;
				if (this.<UpdateBounds>g__distance|29_0(vector2).magnitude < magnitude2)
				{
					this.children.RemoveAt(this.children.Count - 1);
					this.children.Insert(0, rectTransform2);
					rectTransform2.anchoredPosition = vector2;
					rectTransform2.SetAsFirstSibling();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060087A6 RID: 34726 RVA: 0x0013BCFE File Offset: 0x00139EFE
		[CompilerGenerated]
		private Vector2 <GetCurrent>g__distance|37_0(Vector2 childPos)
		{
			return childPos + this.m_Content.anchoredPosition;
		}

		// Token: 0x04004023 RID: 16419
		[Header("Auto Move")]
		public MoveDirection autoMove = MoveDirection.None;

		// Token: 0x04004024 RID: 16420
		public float moveInterval = 5f;

		// Token: 0x04004025 RID: 16421
		private float sinceLastMove;

		// Token: 0x04004026 RID: 16422
		private Tweener tweener;

		// Token: 0x04004027 RID: 16423
		[Header("Layout")]
		public bool m_Horizontal = true;

		// Token: 0x04004028 RID: 16424
		public bool m_Vertical = true;

		// Token: 0x04004029 RID: 16425
		public RectTransform m_Viewport;

		// Token: 0x0400402A RID: 16426
		public RectTransform m_Content;

		// Token: 0x0400402B RID: 16427
		public Vector2 step = new Vector2(200f, 100f);

		// Token: 0x0400402C RID: 16428
		public Vector2 offset;

		// Token: 0x0400402D RID: 16429
		private const float duration = 0.4f;

		// Token: 0x0400402E RID: 16430
		private List<RectTransform> children = new List<RectTransform>();

		// Token: 0x0400402F RID: 16431
		private List<RectTransform> childrenOrigin = new List<RectTransform>();

		// Token: 0x04004030 RID: 16432
		private Vector2 m_PointerStartLocalCursor;

		// Token: 0x04004031 RID: 16433
		private Vector2 m_ContentStartPosition;

		// Token: 0x04004032 RID: 16434
		private bool m_Dragging;

		// Token: 0x04004033 RID: 16435
		private bool m_Scrolling;

		// Token: 0x04004034 RID: 16436
		public UnityEvent<int> onChangeTotalPage;

		// Token: 0x04004035 RID: 16437
		public UnityEvent<int> onChangePage;
	}
}
