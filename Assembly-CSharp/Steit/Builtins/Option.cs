using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;

namespace Steit.Builtins
{
	// Token: 0x020001F3 RID: 499
	public class Option<T> : IState
	{
		// Token: 0x06000CAD RID: 3245 RVA: 0x00023CBC File Offset: 0x00021EBC
		public bool Is(T val)
		{
			if (this.IsSome)
			{
				T valueOrDefault = this.ValueOrDefault;
				return valueOrDefault.Equals(val);
			}
			return false;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00023CED File Offset: 0x00021EED
		public Option(Path path = null)
		{
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00023D05 File Offset: 0x00021F05
		public Option(Path path, T value) : this(path)
		{
			this.IsSome = true;
			this.ValueOrDefault = value;
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x00023D1C File Offset: 0x00021F1C
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x00023D24 File Offset: 0x00021F24
		public bool IsSome { get; set; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00023D2D File Offset: 0x00021F2D
		[JsonIgnore]
		public bool IsNone
		{
			get
			{
				return !this.IsSome;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x00023D38 File Offset: 0x00021F38
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x00023D40 File Offset: 0x00021F40
		public T ValueOrDefault { get; set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x00023D49 File Offset: 0x00021F49
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x00023D51 File Offset: 0x00021F51
		[JsonIgnore]
		public Path Path { get; set; }

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00023D5C File Offset: 0x00021F5C
		public WireType? GetWireType(uint tag)
		{
			return null;
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0001F930 File Offset: 0x0001DB30
		public IState GetNested(uint tag)
		{
			return null;
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00023D72 File Offset: 0x00021F72
		public static Option<T> None(Path path = null)
		{
			return new Option<T>(path);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00023D7A File Offset: 0x00021F7A
		public static Option<T> Some(Path path, T value)
		{
			return new Option<T>(path, value);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00023D83 File Offset: 0x00021F83
		public static Option<T> Deserialize(IReader reader, Path path = null)
		{
			if (!reader.EndOfStream())
			{
				return Option<T>.Some(path, StateFactory.DeserializeNested<T>(reader, path, 0U));
			}
			return Option<T>.None(path);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00023DA2 File Offset: 0x00021FA2
		public override string ToString()
		{
			if (this.IsSome)
			{
				return string.Format("Some({0})", this.ValueOrDefault);
			}
			return "None";
		}
	}
}
