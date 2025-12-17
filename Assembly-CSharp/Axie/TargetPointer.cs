using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020007AB RID: 1963
	public class TargetPointer : MonoBehaviour
	{
		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06005AF6 RID: 23286 RVA: 0x0009B211 File Offset: 0x00099411
		private bool mobileMode
		{
			get
			{
				return UserSettings.MobileInput;
			}
		}

		// Token: 0x06005AF7 RID: 23287 RVA: 0x000A6283 File Offset: 0x000A4483
		private void Awake()
		{
			this.RegisterCardBattleListener(CardBattleEventID.PointerTargeting, delegate(object p)
			{
				this.targeting = (bool)p;
			});
		}

		// Token: 0x06005AF8 RID: 23288 RVA: 0x000A6299 File Offset: 0x000A4499
		private void Start()
		{
			this.InitChildren();
			this.RegisterCardBattleListener(CardBattleEventID.FocusingCard, delegate(object param)
			{
				HideCardParam hideCardParam = param as HideCardParam;
				if (hideCardParam != null && hideCardParam.focusingCard != null)
				{
					this.SetRootPosition(hideCardParam.focusingCard.transform.position);
				}
			});
		}

		// Token: 0x06005AF9 RID: 23289 RVA: 0x000A62B4 File Offset: 0x000A44B4
		private void Update()
		{
			if (!this.GetVisible())
			{
				return;
			}
			if (this.mobileMode)
			{
				if (Input.GetMouseButtonDown(0))
				{
					this.OnTapDown();
					return;
				}
				if (Input.GetMouseButton(0))
				{
					this.OnTapMove(Input.mousePosition);
					return;
				}
				if (Input.GetMouseButtonUp(0))
				{
					this.OnTapUp();
					return;
				}
			}
			else
			{
				this.OnTapMove(Input.mousePosition);
				if (Input.GetMouseButtonUp(0))
				{
					this.OnTapUp();
				}
			}
		}

		// Token: 0x06005AFA RID: 23290 RVA: 0x000A631D File Offset: 0x000A451D
		public void ClearFocus()
		{
			this.targeting = false;
			this.SetFocus(false, null);
		}

		// Token: 0x06005AFB RID: 23291 RVA: 0x000A632E File Offset: 0x000A452E
		public bool GetVisible()
		{
			return this.canvasGroup.blocksRaycasts;
		}

		// Token: 0x06005AFC RID: 23292 RVA: 0x000A633C File Offset: 0x000A453C
		public void SetVisible(bool show)
		{
			if (show)
			{
				if (!this.GetVisible())
				{
					this.PostCardBattleEvent(CardBattleEventID.ActiveSelectFighter, false);
					this.line.enabled = true;
					this.canvasGroup.blocksRaycasts = true;
					return;
				}
			}
			else if (this.GetVisible())
			{
				this.PostCardBattleEvent(CardBattleEventID.ActiveSelectFighter, true);
				this.line.enabled = false;
				this.canvasGroup.blocksRaycasts = false;
			}
		}

		// Token: 0x06005AFD RID: 23293 RVA: 0x000A63AC File Offset: 0x000A45AC
		private void SetRootPosition(Vector3 position)
		{
			foreach (RectTransform rectTransform in this.children)
			{
				rectTransform.position = Vector3.zero;
			}
			position.z = 0f;
			this.root.position = position;
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x000A641C File Offset: 0x000A461C
		private void SetFocus(bool focus, MonoBehaviour figure = null)
		{
			if (figure == null && this.focusedObject != null)
			{
				Action<MonoBehaviour> onPointerForcus = this.OnPointerForcus;
				if (onPointerForcus != null)
				{
					onPointerForcus(null);
				}
			}
			this.focusedObject = figure;
			this.focused = focus;
			foreach (Image image in this.childrenImages)
			{
				image.color = (this.focused ? Color.gray : Color.white);
			}
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x000A64B8 File Offset: 0x000A46B8
		private void InitChildren()
		{
			this.root.SetAsFirstSibling();
			this.children.Add(this.root);
			this.childrenImages.Add(this.root.GetComponentInChildren<Image>());
			float num = 1f;
			while (this.children.Count < this.childCount - 1)
			{
				num += 0.08f;
				RectTransform rectTransform = UnityEngine.Object.Instantiate<RectTransform>(this.root, this.root.transform.parent);
				rectTransform.transform.localScale = Vector3.one * num;
				this.children.Add(rectTransform);
				this.childrenImages.Add(rectTransform.GetComponentInChildren<Image>());
			}
			this.children.Add(this.target);
			this.childrenImages.Add(this.target.GetComponentInChildren<Image>());
			this.target.SetAsLastSibling();
		}

		// Token: 0x06005B00 RID: 23296 RVA: 0x000A65A0 File Offset: 0x000A47A0
		private Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
		{
			float num = 1f - t;
			float num2 = t * t;
			float num3 = num * num;
			float d = num3 * num;
			float d2 = num2 * t;
			return d * p0 + 3f * num3 * t * p1 + 3f * num * num2 * p2 + d2 * p3;
		}

		// Token: 0x06005B01 RID: 23297 RVA: 0x000A6600 File Offset: 0x000A4800
		private void UpdateBezier()
		{
			List<Vector3> points = this.getPoints();
			float num = 0f;
			for (int i = 0; i < this.children.Count; i++)
			{
				float num2 = (float)i - num;
				this.children[i].transform.position = this.CalculateCubicBezierPoint(num2 / (float)this.children.Count, points[0], points[1], points[2], points[3]);
			}
			for (int j = 0; j < this.children.Count - 1; j++)
			{
				this.children[j].transform.LookAt(this.children[j + 1].transform.position);
			}
			this.children[this.children.Count - 1].transform.localRotation = this.children[this.children.Count - 2].transform.localRotation;
			this.line.positionCount = this.children.Count;
			this.line.SetPositions((from x in this.children
			select x.position).ToArray<Vector3>());
		}

		// Token: 0x06005B02 RID: 23298 RVA: 0x000A675C File Offset: 0x000A495C
		private List<Vector3> getPoints()
		{
			List<Vector3> list = new List<Vector3>();
			list.Add(this.root.transform.position);
			Vector3 position = this.target.transform.position;
			position.x = this.root.transform.position.x;
			list.Add(position);
			Vector3 vector = (position + this.target.transform.position) / 2f;
			if (vector.y > 0f)
			{
				vector.y *= this.deltaY;
			}
			list.Add(vector);
			list.Add(this.target.transform.position);
			return list;
		}

		// Token: 0x06005B03 RID: 23299 RVA: 0x000A6814 File Offset: 0x000A4A14
		private void OnTapUp()
		{
			this.SetVisible(false);
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x000A6820 File Offset: 0x000A4A20
		private void OnTapMove(Vector3 mousePosition)
		{
			Vector3 position;
			RectTransformUtility.ScreenPointToWorldPointInRectangle(this.holderRect, mousePosition, Camera.main, out position);
			this.target.transform.position = position;
			this.UpdateBezier();
			if (this.target.transform.position.y < this.root.transform.position.y)
			{
				this.SetVisible(false);
				return;
			}
			bool focus = false;
			MonoBehaviour figure = null;
			Vector2 tapPosition = Utils.GetTapPosition();
			Ray ray = Camera.main.ScreenPointToRay(tapPosition);
			if (HttpConstants.Current.battle.useNewPointerLogic)
			{
				RaycastHit2D[] array = Physics2D.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity);
				if (array.Length == 0)
				{
					goto IL_242;
				}
				Vector2 hitPosition = array[0].point;
				List<ValueTuple<RaycastHit2D, MonoBehaviour>> list;
				using (GenericPool<List<ValueTuple<RaycastHit2D, MonoBehaviour>>>.Get(out list))
				{
					list.Clear();
					foreach (RaycastHit2D item in array)
					{
						if (!(item.collider == null))
						{
							MonoBehaviour monoBehaviour = item.collider.transform.GetComponentInParent(this.targetingType) as MonoBehaviour;
							if (this.ShouldTargetFigure(monoBehaviour))
							{
								list.Add(new ValueTuple<RaycastHit2D, MonoBehaviour>(item, monoBehaviour));
							}
						}
					}
					if (list.Count >= 2)
					{
						list.Sort(delegate([TupleElementNames(new string[]
						{
							"hit",
							"obj"
						})] ValueTuple<RaycastHit2D, MonoBehaviour> item1, [TupleElementNames(new string[]
						{
							"hit",
							"obj"
						})] ValueTuple<RaycastHit2D, MonoBehaviour> item2)
						{
							float num = Vector2.Distance(item1.Item1.collider.offset + item1.Item2.transform.position, hitPosition);
							float value = Vector2.Distance(item2.Item1.collider.offset + item2.Item2.transform.position, hitPosition);
							return num.CompareTo(value);
						});
					}
					if (list.Count > 0)
					{
						this.OnPointerForcus(list[0].Item2);
						focus = true;
						figure = list[0].Item2;
					}
					goto IL_242;
				}
			}
			RaycastHit2D raycastHit2D = Physics2D.Raycast(ray.origin, ray.direction, float.PositiveInfinity);
			if (raycastHit2D.collider != null)
			{
				Component componentInParent = raycastHit2D.collider.transform.GetComponentInParent(this.targetingType);
				if (componentInParent != null && this.ShouldTargetFigure(componentInParent as MonoBehaviour))
				{
					this.OnPointerForcus(componentInParent as MonoBehaviour);
					focus = true;
					figure = (componentInParent as MonoBehaviour);
				}
			}
			IL_242:
			this.SetFocus(focus, figure);
		}

		// Token: 0x06005B05 RID: 23301 RVA: 0x000A6814 File Offset: 0x000A4A14
		private void OnTapDown()
		{
			this.SetVisible(false);
		}

		// Token: 0x04001B78 RID: 7032
		public LineRenderer line;

		// Token: 0x04001B79 RID: 7033
		public CanvasGroup canvasGroup;

		// Token: 0x04001B7A RID: 7034
		public RectTransform holderRect;

		// Token: 0x04001B7B RID: 7035
		public RectTransform root;

		// Token: 0x04001B7C RID: 7036
		public RectTransform target;

		// Token: 0x04001B7D RID: 7037
		public int childCount = 20;

		// Token: 0x04001B7E RID: 7038
		public bool focused;

		// Token: 0x04001B7F RID: 7039
		public bool targeting;

		// Token: 0x04001B80 RID: 7040
		public MonoBehaviour focusedObject;

		// Token: 0x04001B81 RID: 7041
		public float deltaY = 1.5f;

		// Token: 0x04001B82 RID: 7042
		private readonly List<RectTransform> children = new List<RectTransform>();

		// Token: 0x04001B83 RID: 7043
		private readonly List<Image> childrenImages = new List<Image>();

		// Token: 0x04001B84 RID: 7044
		public Action<MonoBehaviour> OnPointerForcus;

		// Token: 0x04001B85 RID: 7045
		public Func<MonoBehaviour, bool> ShouldTargetFigure = (MonoBehaviour f) => true;

		// Token: 0x04001B86 RID: 7046
		public Type targetingType = typeof(MonoBehaviour);
	}
}
