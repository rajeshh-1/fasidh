using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020010A4 RID: 4260
	public class TooltipLayout : MonoBehaviour
	{
		// Token: 0x060082DE RID: 33502 RVA: 0x0012C59C File Offset: 0x0012A79C
		private void Awake()
		{
			this._tooltipView = base.GetComponent<TooltipView>();
			if (Application.isMobilePlatform)
			{
				this._stickToEdge = true;
			}
			else
			{
				this._stickToEdge = HttpConstants.Current.common.tooltipStickToEdgeForPC;
			}
			this._anchor.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._stickToEdge ? 10f : this.CURSOR_WIDTH);
		}

		// Token: 0x060082DF RID: 33503 RVA: 0x0012C5FC File Offset: 0x0012A7FC
		private void Start()
		{
			this._mainCamera = Camera.main;
			Canvas componentInParent = base.GetComponentInParent<Canvas>();
			this._tooltipCamera = componentInParent.worldCamera;
			this._screenSize = this.GetSizeInScreen(this._fullScreen, this._tooltipCamera);
			this.SetRootContent(this._multiColumn);
		}

		// Token: 0x060082E0 RID: 33504 RVA: 0x0012C64C File Offset: 0x0012A84C
		private void Update()
		{
			if (this._stickToEdge)
			{
				return;
			}
			if (this.Source == null || !this._tooltipView.IsShowing)
			{
				return;
			}
			Vector2 vector = Input.mousePosition;
			Vector2 vector2;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this._fullScreen, vector, this._mainCamera, out vector2) && (!Mathf.Approximately(this._mouseLocalPos.x, vector2.x) || !Mathf.Approximately(this._mouseLocalPos.y, vector2.y)))
			{
				this._mouseLocalPos.x = vector2.x;
				this._mouseLocalPos.y = vector2.y;
				this._mouseScreenPos.x = vector.x;
				this._mouseScreenPos.y = vector.y;
				this._anchor.localPosition = this._mouseLocalPos;
				this.CheckBoundary(this._content, this._mouseScreenPos);
			}
		}

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x060082E1 RID: 33505 RVA: 0x0012C739 File Offset: 0x0012A939
		// (set) Token: 0x060082E2 RID: 33506 RVA: 0x0012C741 File Offset: 0x0012A941
		public TooltipSource Source { get; set; }

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x060082E3 RID: 33507 RVA: 0x0012C74A File Offset: 0x0012A94A
		// (set) Token: 0x060082E4 RID: 33508 RVA: 0x0012C752 File Offset: 0x0012A952
		public bool PrefferedSingleColumn
		{
			get
			{
				return this._prefferedSingleColumn;
			}
			set
			{
				this._prefferedSingleColumn = value;
			}
		}

		// Token: 0x060082E5 RID: 33509 RVA: 0x0012C75B File Offset: 0x0012A95B
		public void SetWidth(float width)
		{
			this._cardRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			this._tipRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
		}

		// Token: 0x060082E6 RID: 33510 RVA: 0x0012C778 File Offset: 0x0012A978
		public void SetSide(TooltipSide side)
		{
			this._side = ((side == TooltipSide.Auto) ? TooltipSide.Left : side);
			if (side == TooltipSide.Right)
			{
				this._content.pivot = this.PIVOT_LEFT;
				this._singleColumn.anchorMin = (this._singleColumn.anchorMax = this.ANCHOR_LEFT);
				this._multiColumn.anchorMin = (this._multiColumn.anchorMax = this.ANCHOR_LEFT);
				this._singleColumnLayout.childAlignment = TextAnchor.UpperLeft;
				return;
			}
			this._content.pivot = this.PIVOT_RIGHT;
			this._singleColumn.anchorMin = (this._singleColumn.anchorMax = this.ANCHOR_RIGHT);
			this._multiColumn.anchorMin = (this._multiColumn.anchorMax = this.ANCHOR_RIGHT);
			this._singleColumnLayout.childAlignment = TextAnchor.UpperRight;
		}

		// Token: 0x060082E7 RID: 33511 RVA: 0x0012C84D File Offset: 0x0012AA4D
		public void SetOrder(TooltipOrder order)
		{
			this._order = order;
			if (this._order == TooltipOrder.Text_Card)
			{
				this._tipRoot.SetAsFirstSibling();
				return;
			}
			this._cardRoot.SetAsFirstSibling();
		}

		// Token: 0x060082E8 RID: 33512 RVA: 0x0012C878 File Offset: 0x0012AA78
		public void SetupLayout()
		{
			if (this._prefferedSingleColumn)
			{
				if (this.CanShowSingleColumn())
				{
					this.SetRootContent(this._singleColumn);
				}
				else
				{
					this.SetRootContent(this._multiColumn);
				}
			}
			if (this._stickToEdge)
			{
				this.StickToEdge(this._side, 0f);
				Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(this._tooltipCamera, this._anchor.position);
				this.RebuildLayout_ForChildren(this._content, delegate
				{
					this.CheckBoundary(this._content, screenPoint);
				});
				return;
			}
			this.RebuildLayout_ForChildren(this._content, delegate
			{
				this.CheckBoundary(this._content, this._mouseScreenPos);
			});
		}

		// Token: 0x060082E9 RID: 33513 RVA: 0x0012C924 File Offset: 0x0012AB24
		private void StickToEdge(TooltipSide side, float adjustedY = 0f)
		{
			if (this.Source == null)
			{
				return;
			}
			RectTransform rectTransform = this.Source.RectTransform;
			Rect rect = rectTransform.rect;
			Vector2 vector = this.GetSizeInScreen(rectTransform, this._mainCamera);
			vector /= 2f;
			vector.x = ((side == TooltipSide.Left) ? (-vector.x) : vector.x);
			vector.y += adjustedY;
			Vector3 worldPoint = rectTransform.TransformPoint(rect.center);
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(this._mainCamera, worldPoint) + vector;
			Vector2 v;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this._fullScreen, screenPoint, this._mainCamera, out v))
			{
				this._anchor.localPosition = v;
			}
		}

		// Token: 0x060082EA RID: 33514 RVA: 0x0012C9E4 File Offset: 0x0012ABE4
		private Vector2 GetSizeInScreen(RectTransform content, Camera cam)
		{
			Vector3[] array = new Vector3[4];
			Vector2[] array2 = new Vector2[4];
			content.GetWorldCorners(array);
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 worldPoint = array[i];
				array2[i] = RectTransformUtility.WorldToScreenPoint(cam, worldPoint);
			}
			float num = Mathf.Min(new float[]
			{
				array2[0].y,
				array2[1].y,
				array2[2].y,
				array2[3].y
			});
			float num2 = Mathf.Min(new float[]
			{
				array2[0].x,
				array2[1].x,
				array2[2].x,
				array2[3].x
			});
			float num3 = Mathf.Max(new float[]
			{
				array2[0].y,
				array2[1].y,
				array2[2].y,
				array2[3].y
			});
			float x = Mathf.Max(new float[]
			{
				array2[0].x,
				array2[1].x,
				array2[2].x,
				array2[3].x
			}) - num2;
			float y = num3 - num;
			return new Vector2(x, y);
		}

		// Token: 0x060082EB RID: 33515 RVA: 0x0012CB64 File Offset: 0x0012AD64
		private bool IsOutOfScreen(RectTransform content, Vector2 pos, ref TooltipLayout.BoundaryData data)
		{
			Vector2 sizeInScreen = this.GetSizeInScreen(content, this._tooltipCamera);
			data.offsetLeft = pos.x - sizeInScreen.x - this.SCREEN_PADDING_H;
			data.intersectLeft = (data.offsetLeft < 0f);
			data.offsetRight = pos.x + sizeInScreen.x + this.SCREEN_PADDING_H - this._screenSize.x;
			data.intersectRight = (data.offsetRight > 0f);
			data.offsetBottom = pos.y - sizeInScreen.y / 2f - this.SCREEN_PADDING_V;
			data.intersectBottom = (data.offsetBottom < 0f);
			data.offsetTop = pos.y + sizeInScreen.y / 2f + this.SCREEN_PADDING_V - this._screenSize.y;
			data.intersectTop = (data.offsetTop > 0f);
			return data.intersectLeft || data.intersectRight || data.intersectTop || data.intersectBottom;
		}

		// Token: 0x060082EC RID: 33516 RVA: 0x0012CC88 File Offset: 0x0012AE88
		private void CheckBoundary(RectTransform content, Vector2 screenPosition)
		{
			if (this.IsOutOfScreen(content, screenPosition, ref this._boundaryData))
			{
				float adjustedY = 0f;
				if (this._boundaryData.intersectTop || this._boundaryData.intersectBottom)
				{
					float y = this._boundaryData.intersectTop ? (screenPosition.y - this._boundaryData.offsetTop) : (screenPosition.y - this._boundaryData.offsetBottom);
					Vector2 vector = new Vector2(screenPosition.x, y);
					adjustedY = vector.y - screenPosition.y;
					Vector2 v;
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this._fullScreen, vector, this._tooltipCamera, out v))
					{
						this._anchor.localPosition = v;
					}
				}
				if (this._side == TooltipSide.Right && this._boundaryData.intersectRight)
				{
					this.SetSide(TooltipSide.Left);
					if (this._stickToEdge)
					{
						this.StickToEdge(this._side, adjustedY);
						return;
					}
				}
				else if (this._side == TooltipSide.Left && this._boundaryData.intersectLeft)
				{
					this.SetSide(TooltipSide.Right);
					if (this._stickToEdge)
					{
						this.StickToEdge(this._side, adjustedY);
					}
				}
			}
		}

		// Token: 0x060082ED RID: 33517 RVA: 0x0012CDA4 File Offset: 0x0012AFA4
		private void SetRootContent(RectTransform content)
		{
			this._content = content;
			this._tipRoot.SetParent(this._content, false);
			this._cardRoot.SetParent(this._content, false);
			this.SetOrder(this._order);
			this.RebuildLayout_ForChildren(this._content, null);
		}

		// Token: 0x060082EE RID: 33518 RVA: 0x0012CDF8 File Offset: 0x0012AFF8
		private bool CanShowSingleColumn()
		{
			if (this._tipRoot.gameObject.activeInHierarchy && this._cardRoot.gameObject.activeInHierarchy)
			{
				ref Vector2 size = this._tipRoot.rect.size;
				Vector2 size2 = this._cardRoot.rect.size;
				return size.y <= size2.y && size2.y * 2f < this._screenSize.y - this.SCREEN_PADDING_V;
			}
			return false;
		}

		// Token: 0x04003C17 RID: 15383
		[SerializeField]
		private RectTransform _fullScreen;

		// Token: 0x04003C18 RID: 15384
		[SerializeField]
		private RectTransform _tipRoot;

		// Token: 0x04003C19 RID: 15385
		[SerializeField]
		private RectTransform _cardRoot;

		// Token: 0x04003C1A RID: 15386
		[SerializeField]
		private RectTransform _singleColumn;

		// Token: 0x04003C1B RID: 15387
		[SerializeField]
		private RectTransform _multiColumn;

		// Token: 0x04003C1C RID: 15388
		[SerializeField]
		private RectTransform _anchor;

		// Token: 0x04003C1D RID: 15389
		[SerializeField]
		private VerticalLayoutGroup _singleColumnLayout;

		// Token: 0x04003C1E RID: 15390
		private bool _stickToEdge;

		// Token: 0x04003C1F RID: 15391
		private TooltipView _tooltipView;

		// Token: 0x04003C20 RID: 15392
		private Camera _mainCamera;

		// Token: 0x04003C21 RID: 15393
		private Camera _tooltipCamera;

		// Token: 0x04003C22 RID: 15394
		private Vector3 _mouseLocalPos = Vector3.zero;

		// Token: 0x04003C23 RID: 15395
		private Vector2 _mouseScreenPos = Vector2.zero;

		// Token: 0x04003C24 RID: 15396
		private TooltipSide _side = TooltipSide.Left;

		// Token: 0x04003C25 RID: 15397
		private TooltipOrder _order;

		// Token: 0x04003C26 RID: 15398
		private bool _prefferedSingleColumn;

		// Token: 0x04003C27 RID: 15399
		private RectTransform _content;

		// Token: 0x04003C28 RID: 15400
		private Vector2 _screenSize = Vector2.one;

		// Token: 0x04003C29 RID: 15401
		private TooltipLayout.BoundaryData _boundaryData = new TooltipLayout.BoundaryData();

		// Token: 0x04003C2A RID: 15402
		private Vector2 PIVOT_LEFT = new Vector2(0f, 0.5f);

		// Token: 0x04003C2B RID: 15403
		private Vector2 PIVOT_RIGHT = new Vector2(1f, 0.5f);

		// Token: 0x04003C2C RID: 15404
		private Vector2 ANCHOR_LEFT = new Vector2(1f, 0.5f);

		// Token: 0x04003C2D RID: 15405
		private Vector2 ANCHOR_RIGHT = new Vector2(0f, 0.5f);

		// Token: 0x04003C2E RID: 15406
		private float SCREEN_PADDING_V = 60f;

		// Token: 0x04003C2F RID: 15407
		private float SCREEN_PADDING_H = 30f;

		// Token: 0x04003C30 RID: 15408
		private float CURSOR_WIDTH = 80f;

		// Token: 0x020010A5 RID: 4261
		private class BoundaryData
		{
			// Token: 0x04003C32 RID: 15410
			public bool intersectLeft;

			// Token: 0x04003C33 RID: 15411
			public float offsetLeft;

			// Token: 0x04003C34 RID: 15412
			public bool intersectRight;

			// Token: 0x04003C35 RID: 15413
			public float offsetRight;

			// Token: 0x04003C36 RID: 15414
			public bool intersectTop;

			// Token: 0x04003C37 RID: 15415
			public float offsetTop;

			// Token: 0x04003C38 RID: 15416
			public bool intersectBottom;

			// Token: 0x04003C39 RID: 15417
			public float offsetBottom;
		}
	}
}
