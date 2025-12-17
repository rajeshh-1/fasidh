using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using Spine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000A2 RID: 162
public static class GeneralExtensions
{
	// Token: 0x06000313 RID: 787 RVA: 0x0000C138 File Offset: 0x0000A338
	public static bool IsEquals(this AxieAccessory self, AxieAccessory other)
	{
		long num = (self != null) ? self.axieId : 0L;
		long num2 = (other != null) ? other.axieId : 0L;
		int num3 = (self != null && self.accessories != null) ? self.accessories.Count : 0;
		int num4 = (other != null && other.accessories != null) ? other.accessories.Count : 0;
		if (num != num2 || num3 != num4)
		{
			return false;
		}
		IDictionary<string, string> self2 = ((self != null) ? self.Meta : null) ?? null;
		Dictionary<string, string> other2 = ((other != null) ? other.Meta : null) ?? null;
		return self2.IsValueEquals(other2);
	}

	// Token: 0x06000314 RID: 788 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
	public static int Compare(this IRankTier self, IRankTier other)
	{
		if (self.rank == other.rank)
		{
			if (self.tier == other.tier)
			{
				return 0;
			}
			if (self.tier < other.tier)
			{
				return 1;
			}
			return -1;
		}
		else
		{
			if (self.rank > other.rank)
			{
				return 1;
			}
			return -1;
		}
	}

	// Token: 0x06000315 RID: 789 RVA: 0x0000C216 File Offset: 0x0000A416
	public static string rank2L(this IRankTier self)
	{
		return I2L.SafeGet(string.Format("Ranking/rank.name.{0}", self.rank), string.Format("Ranking/rank.name.{0}", self.rank), null);
	}

	// Token: 0x06000316 RID: 790 RVA: 0x0000C248 File Offset: 0x0000A448
	public static string rank2L(this SeasonRank self)
	{
		return I2L.SafeGet("Ranking/rank.name." + self.ToString(), "Ranking/rank.name." + self.ToString(), null);
	}

	// Token: 0x06000317 RID: 791 RVA: 0x0000C27E File Offset: 0x0000A47E
	public static string rankTier2L(this IRankTier self)
	{
		if (self.tier == 0)
		{
			return self.rank2L();
		}
		return self.rank2L() + " " + self.tier.ToRoman();
	}

	// Token: 0x06000318 RID: 792 RVA: 0x0000C2AC File Offset: 0x0000A4AC
	public static void SafePlayAnimation(this Spine.AnimationState state, int trackIndex, bool loop, params string[] anims)
	{
		foreach (string animationName in anims)
		{
			if (state.Data.SkeletonData.FindAnimation(animationName) != null)
			{
				state.SetAnimation(trackIndex, animationName, loop);
				return;
			}
		}
	}

	// Token: 0x06000319 RID: 793 RVA: 0x0000C2EB File Offset: 0x0000A4EB
	public static void SafeInteractable(this Selectable selectable, bool interactable)
	{
		if (selectable != null)
		{
			selectable.interactable = interactable;
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x0000C2FD File Offset: 0x0000A4FD
	public static bool IsNull(this GameObject go)
	{
		return go == null;
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0000C30B File Offset: 0x0000A50B
	public static bool IsNull(this Component component)
	{
		return component == null || component.gameObject == null;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x0000C329 File Offset: 0x0000A529
	public static void SafeValue(this Slider s, float val)
	{
		if (s != null)
		{
			s.value = val;
		}
	}

	// Token: 0x0600031D RID: 797 RVA: 0x0000C33B File Offset: 0x0000A53B
	public static void SafeEnable(this Behaviour mono, bool enable)
	{
		if (mono != null)
		{
			mono.enabled = enable;
		}
	}

	// Token: 0x0600031E RID: 798 RVA: 0x0000C34D File Offset: 0x0000A54D
	public static T GetOrAddComponent<T>(this Component self) where T : Component
	{
		T result;
		if ((result = self.GetComponent<T>()) == null)
		{
			result = self.gameObject.AddComponent<T>();
		}
		return result;
	}

	// Token: 0x0600031F RID: 799 RVA: 0x0000C34D File Offset: 0x0000A54D
	public static T GetOrAddComponent<T>(this RectTransform self) where T : Component
	{
		T result;
		if ((result = self.GetComponent<T>()) == null)
		{
			result = self.gameObject.AddComponent<T>();
		}
		return result;
	}

	// Token: 0x06000320 RID: 800 RVA: 0x0000C34D File Offset: 0x0000A54D
	public static T GetOrAddComponent<T>(this Transform self) where T : Component
	{
		T result;
		if ((result = self.GetComponent<T>()) == null)
		{
			result = self.gameObject.AddComponent<T>();
		}
		return result;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x0000C369 File Offset: 0x0000A569
	public static T GetOrAddComponent<T>(this GameObject self) where T : Component
	{
		T result;
		if ((result = self.GetComponent<T>()) == null)
		{
			result = self.AddComponent<T>();
		}
		return result;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x0000C380 File Offset: 0x0000A580
	public static T SafeGetComponent<T>(this Component self) where T : Component
	{
		if (!(self != null))
		{
			return default(T);
		}
		return self.GetComponent<T>();
	}

	// Token: 0x06000323 RID: 803 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
	public static T SafeGetComponent<T>(this RectTransform self) where T : Component
	{
		if (!(self != null))
		{
			return default(T);
		}
		return self.GetComponent<T>();
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0000C3D0 File Offset: 0x0000A5D0
	public static T SafeGetComponent<T>(this Transform self) where T : Component
	{
		if (!(self != null))
		{
			return default(T);
		}
		return self.GetComponent<T>();
	}

	// Token: 0x06000325 RID: 805 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
	public static T SafeGetComponent<T>(this GameObject self) where T : Component
	{
		if (!(self != null))
		{
			return default(T);
		}
		return self.GetComponent<T>();
	}

	// Token: 0x06000326 RID: 806 RVA: 0x0000C41E File Offset: 0x0000A61E
	public static bool GetComponent<T>(this Component self, out T t) where T : Component
	{
		t = default(T);
		return self != null && self.gameObject.GetComponent(out t);
	}

	// Token: 0x06000327 RID: 807 RVA: 0x0000C440 File Offset: 0x0000A640
	public static bool GetComponent<T>(this GameObject self, out T t) where T : Component
	{
		t = ((self != null) ? self.GetComponent<T>() : default(T));
		return t != null;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x0000C47E File Offset: 0x0000A67E
	public static bool GetComponentInChildren<T>(this Component self, out T t) where T : Component
	{
		t = default(T);
		return self != null && self.gameObject.GetComponentInChildren(out t);
	}

	// Token: 0x06000329 RID: 809 RVA: 0x0000C4A0 File Offset: 0x0000A6A0
	public static bool GetComponentInChildren<T>(this GameObject self, out T t) where T : Component
	{
		t = ((self != null) ? self.GetComponentInChildren<T>() : default(T));
		return t != null;
	}

	// Token: 0x0600032A RID: 810 RVA: 0x0000C4DE File Offset: 0x0000A6DE
	public static void SafeActive(this Component mono, bool active)
	{
		if (mono != null && mono.gameObject != null)
		{
			mono.gameObject.SetActive(active);
		}
	}

	// Token: 0x0600032B RID: 811 RVA: 0x0000C4DE File Offset: 0x0000A6DE
	public static void SafeActive(this RectTransform trans, bool active)
	{
		if (trans != null && trans.gameObject != null)
		{
			trans.gameObject.SetActive(active);
		}
	}

	// Token: 0x0600032C RID: 812 RVA: 0x0000C4DE File Offset: 0x0000A6DE
	public static void SafeActive(this Transform trans, bool active)
	{
		if (trans != null && trans.gameObject != null)
		{
			trans.gameObject.SetActive(active);
		}
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0000C503 File Offset: 0x0000A703
	public static void SafeActive(this GameObject gameObject, bool active)
	{
		if (gameObject != null)
		{
			gameObject.SetActive(active);
		}
	}

	// Token: 0x0600032E RID: 814 RVA: 0x0000C515 File Offset: 0x0000A715
	public static void SafeParent(this RectTransform trans, Transform parent)
	{
		if (trans != null)
		{
			trans.SetParent(parent);
		}
	}

	// Token: 0x0600032F RID: 815 RVA: 0x0000C527 File Offset: 0x0000A727
	public static void SafeParent(this GameObject gameObject, Transform parent)
	{
		if (gameObject != null)
		{
			gameObject.transform.SetParent(parent);
		}
	}

	// Token: 0x06000330 RID: 816 RVA: 0x0000C515 File Offset: 0x0000A715
	public static void SafeParent(this Transform trans, Transform parent)
	{
		if (trans != null)
		{
			trans.SetParent(parent);
		}
	}

	// Token: 0x06000331 RID: 817 RVA: 0x0000C53E File Offset: 0x0000A73E
	public static string Format(this int self)
	{
		return self.ToString("N0");
	}

	// Token: 0x06000332 RID: 818 RVA: 0x0000C54C File Offset: 0x0000A74C
	public static string Format(this long self)
	{
		return self.ToString("N0");
	}

	// Token: 0x06000333 RID: 819 RVA: 0x0000C55A File Offset: 0x0000A75A
	public static string Format(this ulong self)
	{
		return self.ToString("N0");
	}

	// Token: 0x06000334 RID: 820 RVA: 0x0000C568 File Offset: 0x0000A768
	public static string Format(this float self)
	{
		return self.ToString("N2");
	}

	// Token: 0x06000335 RID: 821 RVA: 0x0000C576 File Offset: 0x0000A776
	public static string Format(this double self)
	{
		return self.ToString("N2");
	}

	// Token: 0x06000336 RID: 822 RVA: 0x0000C584 File Offset: 0x0000A784
	public static string Format(this decimal self)
	{
		return self.ToString("N2");
	}

	// Token: 0x06000337 RID: 823 RVA: 0x0000C594 File Offset: 0x0000A794
	private static bool TryFormatNumber(this object self, out string result)
	{
		if (self is sbyte)
		{
			sbyte b = (sbyte)self;
			result = ((long)b).Format();
			return true;
		}
		if (self is byte)
		{
			byte b2 = (byte)self;
			result = ((long)((ulong)b2)).Format();
			return true;
		}
		if (self is short)
		{
			short num = (short)self;
			result = ((long)num).Format();
			return true;
		}
		if (self is ushort)
		{
			ushort num2 = (ushort)self;
			result = ((long)((ulong)num2)).Format();
			return true;
		}
		if (self is int)
		{
			int num3 = (int)self;
			result = ((long)num3).Format();
			return true;
		}
		if (self is uint)
		{
			uint num4 = (uint)self;
			result = ((long)((ulong)num4)).Format();
			return true;
		}
		if (self is long)
		{
			long self2 = (long)self;
			result = self2.Format();
			return true;
		}
		if (self is ulong)
		{
			ulong self3 = (ulong)self;
			result = self3.Format();
			return true;
		}
		if (self is float)
		{
			float self4 = (float)self;
			result = self4.Format();
			return true;
		}
		if (self is double)
		{
			double self5 = (double)self;
			result = self5.Format();
			return true;
		}
		if (self is decimal)
		{
			decimal self6 = (decimal)self;
			result = self6.Format();
			return true;
		}
		result = null;
		return false;
	}

	// Token: 0x06000338 RID: 824 RVA: 0x0000C6CC File Offset: 0x0000A8CC
	public static void SafeText(this TMP_InputField tmp, object text)
	{
		if (tmp == null)
		{
			return;
		}
		string text2;
		if (text.TryFormatNumber(out text2))
		{
			tmp.text = text2;
			return;
		}
		tmp.text = (((text != null) ? text.ToString() : null) ?? "");
	}

	// Token: 0x06000339 RID: 825 RVA: 0x0000C710 File Offset: 0x0000A910
	public static void SafeText(this TMP_Text tmp, object text)
	{
		if (tmp == null)
		{
			return;
		}
		string text2;
		if (text.TryFormatNumber(out text2))
		{
			tmp.text = text2;
			return;
		}
		tmp.text = (((text != null) ? text.ToString() : null) ?? "");
	}

	// Token: 0x0600033A RID: 826 RVA: 0x0000C754 File Offset: 0x0000A954
	public static void SafeText(this Text tmp, object text)
	{
		if (tmp == null)
		{
			return;
		}
		string text2;
		if (text.TryFormatNumber(out text2))
		{
			tmp.text = text2;
			return;
		}
		tmp.text = (((text != null) ? text.ToString() : null) ?? "");
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0000C798 File Offset: 0x0000A998
	public static void SafeSprite(this Image image, Sprite sprite)
	{
		if (image != null)
		{
			image.sprite = sprite;
		}
	}

	// Token: 0x0600033C RID: 828 RVA: 0x0000C7AA File Offset: 0x0000A9AA
	public static void SafeTexture(this RawImage rawImage, Texture texture)
	{
		if (rawImage != null)
		{
			rawImage.texture = texture;
		}
	}

	// Token: 0x0600033D RID: 829 RVA: 0x0000C7AA File Offset: 0x0000A9AA
	public static void SafeTexture(this RawImage rawImage, Texture2D texture)
	{
		if (rawImage != null)
		{
			rawImage.texture = texture;
		}
	}

	// Token: 0x0600033E RID: 830 RVA: 0x0000C7BC File Offset: 0x0000A9BC
	public static void SafeColor(this Graphic graphic, Color color)
	{
		if (graphic != null)
		{
			graphic.color = color;
		}
	}

	// Token: 0x0600033F RID: 831 RVA: 0x0000C7D0 File Offset: 0x0000A9D0
	public static void SafeAlpha(this Graphic graphic, float alpha)
	{
		if (graphic != null)
		{
			Color color = graphic.color;
			color.a = alpha;
			graphic.color = color;
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x0000C7FC File Offset: 0x0000A9FC
	public static void AddIfNotExist<T1, T2>(this Dictionary<T1, T2> dictionary, T1 key, T2 value)
	{
		if (!dictionary.ContainsKey(key))
		{
			dictionary.Add(key, value);
		}
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0000C80F File Offset: 0x0000AA0F
	public static void SafeSet<T1, T2>(this Dictionary<T1, T2> dictionary, T1 key, T2 value)
	{
		if (!dictionary.ContainsKey(key))
		{
			dictionary.Add(key, value);
			return;
		}
		dictionary[key] = value;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0000C82B File Offset: 0x0000AA2B
	public static HashSet<T> ToHashSet<T>(this IEnumerable<T> source)
	{
		return new HashSet<T>(source);
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0000C834 File Offset: 0x0000AA34
	public static bool IsSameData<T>(this List<T> list, List<T> other) where T : IUserData
	{
		if (list.Count != other.Count)
		{
			return false;
		}
		list.Sort((T x, T y) => string.Compare(x.Id, y.Id, StringComparison.Ordinal));
		other.Sort((T x, T y) => string.Compare(x.Id, y.Id, StringComparison.Ordinal));
		for (int i = 0; i < list.Count; i++)
		{
			T t = list[i];
			if (!t.Equals(other[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
	public static bool IsSame<T>(this List<T> list, List<T> other)
	{
		if (list.Count != other.Count)
		{
			return false;
		}
		list.Sort();
		other.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			T t = list[i];
			if (t.Equals(other[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0000C934 File Offset: 0x0000AB34
	public static void AddIfNotExist<T>(this List<T> list, T item)
	{
		if (!list.Contains(item))
		{
			list.Add(item);
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0000C948 File Offset: 0x0000AB48
	public static void Upsert<T>(this List<T> list, T item, Func<T, object> compareGetter)
	{
		int num = -1;
		if (compareGetter != null)
		{
			T t = list.FirstOrDefault((T x) => compareGetter(x).Equals(compareGetter(item)));
			if (t != null)
			{
				num = list.IndexOf(t);
			}
		}
		else
		{
			num = list.IndexOf(item);
		}
		if (num >= 0)
		{
			list[num] = item;
			return;
		}
		list.Add(item);
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
	public static bool AddIfNotExist<T>(this List<T> list, T item, Func<T, object> compareGetter)
	{
		if (list == null || item == null)
		{
			return false;
		}
		if (!((compareGetter != null) ? list.Any((T x) => compareGetter(x).Equals(compareGetter(item))) : list.Contains(item)))
		{
			list.Add(item);
			return true;
		}
		return false;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0000CA30 File Offset: 0x0000AC30
	public static T FindMax<T>(this IEnumerable<T> list, Func<T, int> compareGetter)
	{
		if (list == null)
		{
			return default(T);
		}
		if (compareGetter == null)
		{
			return default(T);
		}
		int num = int.MinValue;
		T result = default(T);
		foreach (T t in list)
		{
			int num2 = compareGetter(t);
			if (num2 > num)
			{
				result = t;
				num = num2;
			}
		}
		return result;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
	public static bool IsNullOrEmpty<T>(this T[] array)
	{
		return array == null || array.Length == 0;
	}

	// Token: 0x0600034A RID: 842 RVA: 0x0000CABC File Offset: 0x0000ACBC
	public static bool IsNullOrEmpty<T>(this List<T> list)
	{
		return list == null || list.Count == 0;
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0000CACC File Offset: 0x0000ACCC
	public static bool HasAnyElement<T>(this List<T> list)
	{
		return list != null && list.Count > 0;
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0000CADC File Offset: 0x0000ACDC
	public static bool IsNullOrEmpty<X, Y>(this IDictionary<X, Y> dictionary)
	{
		return dictionary == null || dictionary.Count == 0;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x0000CAEC File Offset: 0x0000ACEC
	public static bool IsNullOrEmpty<T>(this Queue<T> queue)
	{
		return queue == null || queue.Count == 0;
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0000CAFC File Offset: 0x0000ACFC
	public static T2 SafeGet<T1, T2>(this IDictionary<T1, T2> dictionary, T1 key, T2 defaultValue = default(T2))
	{
		if (!dictionary.ContainsKey(key))
		{
			return defaultValue;
		}
		return dictionary[key];
	}

	// Token: 0x0600034F RID: 847 RVA: 0x0000CB10 File Offset: 0x0000AD10
	public static bool IsValueEquals(this IDictionary<string, string> self, IDictionary<string, string> other)
	{
		if (self == null && other == null)
		{
			return true;
		}
		if (self == null || other == null)
		{
			return false;
		}
		if (self.Count != other.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> keyValuePair in self)
		{
			if (!other.ContainsKey(keyValuePair.Key))
			{
				return false;
			}
			if (keyValuePair.Value != other[keyValuePair.Key])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x0000CBA8 File Offset: 0x0000ADA8
	public static T SafeGet<T>(this List<T> ts, int index)
	{
		if (ts == null || ts.Count == 0)
		{
			return default(T);
		}
		if (index < 0 || index >= ts.Count)
		{
			return default(T);
		}
		return ts[index];
	}

	// Token: 0x06000351 RID: 849 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
	public static T SafeGet<T>(this T[] ts, int index)
	{
		if (ts == null || ts.Length == 0)
		{
			return default(T);
		}
		if (index < 0 || index >= ts.Length)
		{
			return default(T);
		}
		return ts[index];
	}

	// Token: 0x06000352 RID: 850 RVA: 0x0000CC21 File Offset: 0x0000AE21
	public static bool TryGet<T>(this List<T> list, int index, out T t)
	{
		t = default(T);
		if (list == null || index < 0 || index >= list.Count)
		{
			return false;
		}
		t = list[index];
		return t != null;
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0000CC57 File Offset: 0x0000AE57
	public static List<T> Shuffle<T>(this List<T> ts)
	{
		ts.Sort((T x, T y) => UnityEngine.Random.Range(0, 3) - 1);
		return ts;
	}

	// Token: 0x06000354 RID: 852 RVA: 0x0000CC80 File Offset: 0x0000AE80
	public static IEnumerable<T> ForEach<T>(this IEnumerable<T> source, Action<T> action)
	{
		if (source == null)
		{
			return null;
		}
		foreach (T obj in source)
		{
			if (action != null)
			{
				action(obj);
			}
		}
		return source;
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0000CCD4 File Offset: 0x0000AED4
	public static IEnumerable<T> ForEach<T>(this IEnumerable<T> source, Action<T, int> action)
	{
		if (source == null)
		{
			return null;
		}
		int num = 0;
		foreach (T arg in source)
		{
			if (action != null)
			{
				action(arg, num++);
			}
		}
		return source;
	}

	// Token: 0x06000356 RID: 854 RVA: 0x0000CD2C File Offset: 0x0000AF2C
	public static Rect GetRect(this Transform transform)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			return rectTransform.rect;
		}
		Debug.LogError("GetRect(). transform must be a RectTransform");
		return Rect.zero;
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0000CD59 File Offset: 0x0000AF59
	public static Rect GetRect(this MonoBehaviour behavior)
	{
		if (behavior != null)
		{
			return ((RectTransform)behavior.transform).rect;
		}
		Debug.LogError("GetRect(). MonoBehaviour is null");
		return Rect.zero;
	}

	// Token: 0x06000358 RID: 856 RVA: 0x0000CD84 File Offset: 0x0000AF84
	public static void SetWidth(this Transform transform, float width)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			return;
		}
		Debug.LogError("SetWidth(). transform must be a RectTransform");
	}

	// Token: 0x06000359 RID: 857 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
	public static void SetAnchoredPositionX(this Transform transform, float posX)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x = posX;
			rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x0600035A RID: 858 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
	public static void SetAnchoredPosition(this Transform transform, float posX, float posY)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.anchoredPosition = new Vector2(posX, posY);
		}
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0000CE04 File Offset: 0x0000B004
	public static void SafeAspecRatio(this AspectRatioFitter fitter, Sprite sprite)
	{
		if (fitter != null && sprite != null)
		{
			fitter.aspectRatio = sprite.bounds.size.x / sprite.bounds.size.y;
		}
	}
}
