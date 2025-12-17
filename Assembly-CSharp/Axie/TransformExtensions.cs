using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200120C RID: 4620
	public static class TransformExtensions
	{
		// Token: 0x0600895C RID: 35164 RVA: 0x00140AD8 File Offset: 0x0013ECD8
		public static void SetFullParent(this RectTransform self)
		{
			self.anchorMin = Vector2.zero;
			self.anchorMax = Vector2.one;
			self.anchoredPosition = Vector2.zero;
			self.pivot = Vector2.one / 2f;
			self.sizeDelta = Vector2.zero;
		}

		// Token: 0x0600895D RID: 35165 RVA: 0x00140B26 File Offset: 0x0013ED26
		public static Canvas GetRootCanvas(this MonoBehaviour monoBehaviour)
		{
			return monoBehaviour.GetComponentsInParent<Canvas>().FirstOrDefault((Canvas x) => x.transform.parent == null);
		}

		// Token: 0x0600895E RID: 35166 RVA: 0x00140B54 File Offset: 0x0013ED54
		public static Vector3 GetNewAnchor(RectTransform rect, Vector2 newPivot)
		{
			Vector3 position = new Vector3(rect.rect.width * newPivot.x - rect.rect.width * rect.pivot.x, rect.rect.height * newPivot.y - rect.rect.height * rect.pivot.y, 0f);
			Vector3 position2 = rect.TransformPoint(position);
			return rect.parent.InverseTransformPoint(position2);
		}

		// Token: 0x0600895F RID: 35167 RVA: 0x00140BE4 File Offset: 0x0013EDE4
		public static void ChangePivot(this RectTransform rect, Vector2 newPivot)
		{
			Vector3 newAnchor = TransformExtensions.GetNewAnchor(rect, newPivot);
			rect.pivot = newPivot;
			rect.anchoredPosition = newAnchor;
		}

		// Token: 0x06008960 RID: 35168 RVA: 0x00140C0C File Offset: 0x0013EE0C
		public static Transform FindChildByRecursion(this Transform aParent, string aName)
		{
			if (aParent == null)
			{
				return null;
			}
			Transform transform = aParent.Find(aName);
			if (transform != null)
			{
				return transform;
			}
			foreach (object obj in aParent)
			{
				transform = ((Transform)obj).FindChildByRecursion(aName);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		// Token: 0x06008961 RID: 35169 RVA: 0x00140C90 File Offset: 0x0013EE90
		public static void ForeachChildren(this Transform transform, Action<Transform> callback)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				list.Add(transform.GetChild(i));
			}
			foreach (Transform obj in list)
			{
				if (callback != null)
				{
					callback(obj);
				}
			}
		}

		// Token: 0x06008962 RID: 35170 RVA: 0x00140D08 File Offset: 0x0013EF08
		public static void ForeachChildrenRecursive(this Transform transform, Action<Transform> callback)
		{
			transform.ForeachChildren(delegate(Transform tran)
			{
				Action<Transform> callback2 = callback;
				if (callback2 != null)
				{
					callback2(tran);
				}
				tran.ForeachChildrenRecursive(callback);
			});
		}

		// Token: 0x06008963 RID: 35171 RVA: 0x00140D34 File Offset: 0x0013EF34
		public static RectTransform ToRectTransform(this Transform transform)
		{
			return (RectTransform)transform;
		}

		// Token: 0x06008964 RID: 35172 RVA: 0x00140D3C File Offset: 0x0013EF3C
		public static void RebuildLayout_ForParents(this MonoBehaviour component, RectTransform rectTransform, Action callback = null)
		{
			TransformExtensions.<>c__DisplayClass8_0 CS$<>8__locals1 = new TransformExtensions.<>c__DisplayClass8_0();
			CS$<>8__locals1.rectTransform = rectTransform;
			CS$<>8__locals1.callback = callback;
			if (component != null && CS$<>8__locals1.rectTransform != null)
			{
				component.StartCoroutine(CS$<>8__locals1.<RebuildLayout_ForParents>g__Rebuild|0());
				return;
			}
			Action callback2 = CS$<>8__locals1.callback;
			if (callback2 == null)
			{
				return;
			}
			callback2();
		}

		// Token: 0x06008965 RID: 35173 RVA: 0x00140D94 File Offset: 0x0013EF94
		public static void RebuildLayout_ForChildrenAsync(this MonoBehaviour component, RectTransform rectTransform)
		{
			TransformExtensions.<RebuildLayout_ForChildrenAsync>d__9 <RebuildLayout_ForChildrenAsync>d__;
			<RebuildLayout_ForChildrenAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RebuildLayout_ForChildrenAsync>d__.component = component;
			<RebuildLayout_ForChildrenAsync>d__.rectTransform = rectTransform;
			<RebuildLayout_ForChildrenAsync>d__.<>1__state = -1;
			<RebuildLayout_ForChildrenAsync>d__.<>t__builder.Start<TransformExtensions.<RebuildLayout_ForChildrenAsync>d__9>(ref <RebuildLayout_ForChildrenAsync>d__);
		}

		// Token: 0x06008966 RID: 35174 RVA: 0x00140DD4 File Offset: 0x0013EFD4
		public static void RebuildLayout_ForChildren(this MonoBehaviour component, RectTransform rectTransform, Action callback = null)
		{
			TransformExtensions.<>c__DisplayClass10_0 CS$<>8__locals1 = new TransformExtensions.<>c__DisplayClass10_0();
			CS$<>8__locals1.rectTransform = rectTransform;
			CS$<>8__locals1.callback = callback;
			if (component != null && CS$<>8__locals1.rectTransform != null && component.gameObject.activeInHierarchy)
			{
				component.StartCoroutine(CS$<>8__locals1.<RebuildLayout_ForChildren>g__Rebuild|0());
				return;
			}
			Action callback2 = CS$<>8__locals1.callback;
			if (callback2 == null)
			{
				return;
			}
			callback2();
		}

		// Token: 0x06008967 RID: 35175 RVA: 0x00140E38 File Offset: 0x0013F038
		public static void RebuildLayout_ForChildren_Immediate(this MonoBehaviour component, RectTransform rectTransform)
		{
			if (component != null && rectTransform != null && component.gameObject.activeInHierarchy)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
				LayoutGroup[] componentsInChildren = rectTransform.GetComponentsInChildren<LayoutGroup>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)componentsInChildren[i].transform);
				}
			}
		}
	}
}
