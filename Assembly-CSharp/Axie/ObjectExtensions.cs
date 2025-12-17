using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001221 RID: 4641
	public static class ObjectExtensions
	{
		// Token: 0x060089DB RID: 35291 RVA: 0x00142DD7 File Offset: 0x00140FD7
		public static GameObject CreateInstance(this RectTransform rectTransformRef, Transform parent, bool worldPositionStays)
		{
			return UnityEngine.Object.Instantiate<GameObject>(rectTransformRef.gameObject, parent, worldPositionStays);
		}

		// Token: 0x060089DC RID: 35292 RVA: 0x00142DE6 File Offset: 0x00140FE6
		public static GameObject CreateInstance(this GameObject objectRef, Transform parent, bool worldPositionStays)
		{
			return UnityEngine.Object.Instantiate<GameObject>(objectRef, parent, worldPositionStays);
		}

		// Token: 0x060089DD RID: 35293 RVA: 0x00142DF0 File Offset: 0x00140FF0
		public static T CreateInstance<T>(this GameObject objectRef, Transform parent, bool worldPositionStays, bool active = true) where T : Component
		{
			GameObject gameObject = objectRef.CreateInstance(parent, worldPositionStays);
			if (gameObject != null)
			{
				gameObject.SetActive(active);
				return gameObject.GetComponent<T>();
			}
			return default(T);
		}

		// Token: 0x060089DE RID: 35294 RVA: 0x00142E28 File Offset: 0x00141028
		public static ValueTuple<T1, T2> CreateInstance<T1, T2>(this GameObject objectRef, Transform parent, bool worldPositionStays, bool active = true) where T1 : Component where T2 : Component
		{
			GameObject gameObject = objectRef.CreateInstance(parent, worldPositionStays);
			T1 item = default(T1);
			T2 item2 = default(T2);
			if (gameObject != null)
			{
				gameObject.SetActive(active);
				item = gameObject.GetComponent<T1>();
				item2 = gameObject.GetComponent<T2>();
			}
			return new ValueTuple<T1, T2>(item, item2);
		}

		// Token: 0x060089DF RID: 35295 RVA: 0x00142E74 File Offset: 0x00141074
		public static ValueTuple<T1, T2, T3> CreateInstance<T1, T2, T3>(this GameObject objectRef, Transform parent, bool worldPositionStays, bool active = true) where T1 : Component where T2 : Component where T3 : Component
		{
			GameObject gameObject = objectRef.CreateInstance(parent, worldPositionStays);
			T1 item = default(T1);
			T2 item2 = default(T2);
			T3 item3 = default(T3);
			if (gameObject != null)
			{
				gameObject.SetActive(active);
				item = gameObject.GetComponent<T1>();
				item2 = gameObject.GetComponent<T2>();
				item3 = gameObject.GetComponent<T3>();
			}
			return new ValueTuple<T1, T2, T3>(item, item2, item3);
		}

		// Token: 0x060089E0 RID: 35296 RVA: 0x00142ECF File Offset: 0x001410CF
		public static T CreateInstance<T>(this T monoBehaviour, Transform parent, bool worldPositionStays, bool active = true) where T : Component
		{
			return monoBehaviour.gameObject.CreateInstance(parent, worldPositionStays, active);
		}

		// Token: 0x060089E1 RID: 35297 RVA: 0x00142EE4 File Offset: 0x001410E4
		public static void DestroyChildren<T>(this List<T> list) where T : Component
		{
			if (list == null)
			{
				return;
			}
			foreach (T t in list)
			{
				UnityEngine.Object.Destroy(t.gameObject);
			}
			list.Clear();
		}

		// Token: 0x060089E2 RID: 35298 RVA: 0x00142F44 File Offset: 0x00141144
		public static void DestroyChildren<T>(this List<T> list, Action<T> destroyCallback)
		{
			if (list == null)
			{
				return;
			}
			foreach (T obj in list)
			{
				if (destroyCallback != null)
				{
					destroyCallback(obj);
				}
			}
			list.Clear();
		}

		// Token: 0x060089E3 RID: 35299 RVA: 0x00142FA0 File Offset: 0x001411A0
		public static void Set<T>(this List<T> list, IEnumerable<T> collection)
		{
			list.Clear();
			list.AddRange(collection);
		}

		// Token: 0x060089E4 RID: 35300 RVA: 0x00142FB0 File Offset: 0x001411B0
		public static void SetEnable(this Button button, bool enable)
		{
			if (button != null)
			{
				button.enabled = enable;
				UIGrayScale component = button.GetComponent<UIGrayScale>();
				if (component != null)
				{
					component.SetGrayscaleForce((float)(enable ? 0 : 1));
				}
			}
		}

		// Token: 0x060089E5 RID: 35301 RVA: 0x00142FEC File Offset: 0x001411EC
		public static void SetGrayscale(this Button button, float percent)
		{
			if (button != null)
			{
				UIGrayScale component = button.GetComponent<UIGrayScale>();
				if (component != null)
				{
					component.SetGrayscaleForce(percent);
				}
			}
		}

		// Token: 0x060089E6 RID: 35302 RVA: 0x0014301C File Offset: 0x0014121C
		public static void SetSpriteFromMasterAssetDB(this Image image, string spriteName)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(spriteName, delegate(string s, Sprite spr)
			{
				if (spr == null)
				{
					Log.Error("null sprite: " + spriteName, null);
				}
				image.sprite = spr;
			}, null);
		}

		// Token: 0x060089E7 RID: 35303 RVA: 0x0014305A File Offset: 0x0014125A
		public static void AddClickListener(this Button button, UnityAction call)
		{
			if (button != null)
			{
				button.onClick.AddListener(call);
			}
		}

		// Token: 0x060089E8 RID: 35304 RVA: 0x00143071 File Offset: 0x00141271
		public static void SetClickListener(this Button button, UnityAction call)
		{
			if (button != null)
			{
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(call);
			}
		}
	}
}
