using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Steit.Builtins
{
	// Token: 0x020001F0 RID: 496
	public class Maybe<T> : IEnumState, IState
	{
		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00023809 File Offset: 0x00021A09
		public bool IsSome
		{
			get
			{
				return this.SomeVariant != null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00023814 File Offset: 0x00021A14
		public bool IsNone
		{
			get
			{
				return this.NoneVariant != null;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00023820 File Offset: 0x00021A20
		public T ValueOrDefault
		{
			get
			{
				if (this.SomeVariant == null)
				{
					return default(T);
				}
				return this.SomeVariant.F0;
			}
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0002384C File Offset: 0x00021A4C
		public bool Is(T val)
		{
			if (this.SomeVariant != null)
			{
				T f = this.SomeVariant.F0;
				return f.Equals(val);
			}
			return false;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00023884 File Offset: 0x00021A84
		public bool Is(Maybe<T> other)
		{
			if (this.IsSome == other.IsSome)
			{
				T valueOrDefault = this.ValueOrDefault;
				return valueOrDefault.Equals(other.ValueOrDefault);
			}
			return false;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000238C0 File Offset: 0x00021AC0
		public Maybe(Path path = null)
		{
			StateFactory.ValidateType(typeof(T));
			this.Path = (path ?? Path.Root);
			this.Tag = 0U;
			this.Variant = new Maybe<T>.None(this.Path.GetNested(0U));
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00023910 File Offset: 0x00021B10
		[JsonIgnore]
		public Maybe<T>.None NoneVariant
		{
			get
			{
				return this.Variant as Maybe<T>.None;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0002391D File Offset: 0x00021B1D
		[JsonIgnore]
		public Maybe<T>.Some SomeVariant
		{
			get
			{
				return this.Variant as Maybe<T>.Some;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0002392A File Offset: 0x00021B2A
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00023932 File Offset: 0x00021B32
		[JsonIgnore]
		public Path Path { get; set; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0002393B File Offset: 0x00021B3B
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00023943 File Offset: 0x00021B43
		public uint Tag { get; set; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0002394C File Offset: 0x00021B4C
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x00023954 File Offset: 0x00021B54
		public IState Variant { get; set; }

		// Token: 0x06000C85 RID: 3205 RVA: 0x00023960 File Offset: 0x00021B60
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 1U)
			{
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0002398D File Offset: 0x00021B8D
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x000239A0 File Offset: 0x00021BA0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, Maybe<T>.None.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, Maybe<T>.Some.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000C8B RID: 3211 RVA: 0x000239F4 File Offset: 0x00021BF4
		// (remove) Token: 0x06000C8C RID: 3212 RVA: 0x00023A28 File Offset: 0x00021C28
		public static event EventHandler<VariantUpdateEventArgs<Maybe<T>>> OnUpdate;

		// Token: 0x06000C8D RID: 3213 RVA: 0x00023A5B File Offset: 0x00021C5B
		public static void ClearUpdateHandlers()
		{
			Maybe<T>.OnUpdate = null;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00023A63 File Offset: 0x00021C63
		public static Maybe<T> Deserialize(IReader reader, Path path = null)
		{
			Maybe<T> maybe = new Maybe<T>(path);
			maybe.Replace(reader, false);
			return maybe;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00023A74 File Offset: 0x00021C74
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Maybe<T>> e = new VariantUpdateEventArgs<Maybe<T>>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Maybe<T>>> onUpdate = Maybe<T>.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000771 RID: 1905
		public const uint NoneTag = 0U;

		// Token: 0x04000772 RID: 1906
		public const uint SomeTag = 1U;

		// Token: 0x020001F1 RID: 497
		public class Some : IState
		{
			// Token: 0x06000C90 RID: 3216 RVA: 0x00023AB9 File Offset: 0x00021CB9
			public Some() : this(null)
			{
			}

			// Token: 0x06000C91 RID: 3217 RVA: 0x00023AC2 File Offset: 0x00021CC2
			internal Some(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = StateFactory.Construct<T>(this.Path.GetNested(0U));
			}

			// Token: 0x1700045E RID: 1118
			// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00023AF1 File Offset: 0x00021CF1
			// (set) Token: 0x06000C93 RID: 3219 RVA: 0x00023AF9 File Offset: 0x00021CF9
			public T F0 { get; private set; }

			// Token: 0x1700045F RID: 1119
			// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00023B02 File Offset: 0x00021D02
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000C95 RID: 3221 RVA: 0x00023B0C File Offset: 0x00021D0C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(StateFactory.IsStateType(typeof(T)) ? WireType.Sized : WireType.Varint);
				}
				return null;
			}

			// Token: 0x06000C96 RID: 3222 RVA: 0x00023B40 File Offset: 0x00021D40
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0 as IState;
				}
				return null;
			}

			// Token: 0x06000C97 RID: 3223 RVA: 0x00023B57 File Offset: 0x00021D57
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<T>(0U, StateFactory.Deserialize<T>(reader, this.Path, 0U), this.F0, Maybe<T>.Some.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000C98 RID: 3224 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000C99 RID: 3225 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000C9A RID: 3226 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x1400000D RID: 13
			// (add) Token: 0x06000C9B RID: 3227 RVA: 0x00023B8C File Offset: 0x00021D8C
			// (remove) Token: 0x06000C9C RID: 3228 RVA: 0x00023BC0 File Offset: 0x00021DC0
			public static event EventHandler<FieldUpdateEventArgs<T, Maybe<T>.Some>> OnF0Update;

			// Token: 0x06000C9D RID: 3229 RVA: 0x00023BF3 File Offset: 0x00021DF3
			public static void ClearF0UpdateHandlers()
			{
				Maybe<T>.Some.OnF0Update = null;
			}

			// Token: 0x06000C9E RID: 3230 RVA: 0x00023BF3 File Offset: 0x00021DF3
			public static void ClearUpdateHandlers()
			{
				Maybe<T>.Some.OnF0Update = null;
			}

			// Token: 0x06000C9F RID: 3231 RVA: 0x00023BFB File Offset: 0x00021DFB
			internal static Maybe<T>.Some Deserialize(IReader reader, Path path = null)
			{
				Maybe<T>.Some some = new Maybe<T>.Some(path);
				some.Replace(reader, false);
				return some;
			}

			// Token: 0x06000CA0 RID: 3232 RVA: 0x00023C0C File Offset: 0x00021E0C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Maybe<T>.Some>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Maybe<T>.Some> e = new FieldUpdateEventArgs<TValue, Maybe<T>.Some>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020001F2 RID: 498
		public class None : IState
		{
			// Token: 0x06000CA1 RID: 3233 RVA: 0x00023C35 File Offset: 0x00021E35
			public None() : this(null)
			{
			}

			// Token: 0x06000CA2 RID: 3234 RVA: 0x00023C3E File Offset: 0x00021E3E
			internal None(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x17000460 RID: 1120
			// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x00023C56 File Offset: 0x00021E56
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000CA4 RID: 3236 RVA: 0x00023C60 File Offset: 0x00021E60
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06000CA5 RID: 3237 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06000CA6 RID: 3238 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06000CA7 RID: 3239 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000CA8 RID: 3240 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000CA9 RID: 3241 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000CAA RID: 3242 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06000CAB RID: 3243 RVA: 0x00023C7F File Offset: 0x00021E7F
			internal static Maybe<T>.None Deserialize(IReader reader, Path path = null)
			{
				Maybe<T>.None none = new Maybe<T>.None(path);
				none.Replace(reader, false);
				return none;
			}

			// Token: 0x06000CAC RID: 3244 RVA: 0x00023C90 File Offset: 0x00021E90
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Maybe<T>.None>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Maybe<T>.None> e = new FieldUpdateEventArgs<TValue, Maybe<T>.None>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
