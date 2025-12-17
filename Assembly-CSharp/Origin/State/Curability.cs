using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200042F RID: 1071
	public sealed class Curability : IEnumState, IState
	{
		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06003326 RID: 13094 RVA: 0x0005E9D9 File Offset: 0x0005CBD9
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06003327 RID: 13095 RVA: 0x0005E9E1 File Offset: 0x0005CBE1
		// (set) Token: 0x06003328 RID: 13096 RVA: 0x0005E9E9 File Offset: 0x0005CBE9
		public uint Tag { get; set; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x0005E9F2 File Offset: 0x0005CBF2
		// (set) Token: 0x0600332A RID: 13098 RVA: 0x0005E9FA File Offset: 0x0005CBFA
		public IState Variant { get; set; }

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x0005EA03 File Offset: 0x0005CC03
		[JsonIgnore]
		public Curability.Curable CurableVariant
		{
			get
			{
				return this.Variant as Curability.Curable;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x0600332C RID: 13100 RVA: 0x0005EA10 File Offset: 0x0005CC10
		[JsonIgnore]
		public Curability.Incurable IncurableVariant
		{
			get
			{
				return this.Variant as Curability.Incurable;
			}
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x0005EA1D File Offset: 0x0005CC1D
		public Curability(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x0005EA28 File Offset: 0x0005CC28
		public Curability(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new Curability.Curable(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new Curability.Curable(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new Curability.Incurable(this.Path.GetNested(1U));
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x0005EAA2 File Offset: 0x0005CCA2
		public static Curability NewCurable(Path path = null)
		{
			return new Curability(path, 0U);
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x0005EAAB File Offset: 0x0005CCAB
		public static Curability NewIncurable(Path path = null)
		{
			return new Curability(path, 1U);
		}

		// Token: 0x14000221 RID: 545
		// (add) Token: 0x06003331 RID: 13105 RVA: 0x0005EAB4 File Offset: 0x0005CCB4
		// (remove) Token: 0x06003332 RID: 13106 RVA: 0x0005EAE8 File Offset: 0x0005CCE8
		public static event EventHandler<VariantUpdateEventArgs<Curability>> OnUpdate;

		// Token: 0x06003333 RID: 13107 RVA: 0x0005EB1B File Offset: 0x0005CD1B
		public static void ClearUpdateHandlers()
		{
			Curability.OnUpdate = null;
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x0005EB23 File Offset: 0x0005CD23
		public static Curability Deserialize(IReader reader, Path path = null)
		{
			Curability curability = new Curability(path);
			curability.Replace(reader, false);
			return curability;
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x0005EB34 File Offset: 0x0005CD34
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

		// Token: 0x06003336 RID: 13110 RVA: 0x0005EB61 File Offset: 0x0005CD61
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x0005EB74 File Offset: 0x0005CD74
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, Curability.Curable.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, Curability.Incurable.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0005EBC8 File Offset: 0x0005CDC8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Curability> e = new VariantUpdateEventArgs<Curability>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Curability>> onUpdate = Curability.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0400113E RID: 4414
		public const uint CurableTag = 0U;

		// Token: 0x0400113F RID: 4415
		public const uint IncurableTag = 1U;

		// Token: 0x02000430 RID: 1072
		public sealed class Curable : IState
		{
			// Token: 0x17000AE2 RID: 2786
			// (get) Token: 0x0600333C RID: 13116 RVA: 0x0005EC0D File Offset: 0x0005CE0D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600333D RID: 13117 RVA: 0x0005EC15 File Offset: 0x0005CE15
			internal Curable(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600333E RID: 13118 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600333F RID: 13119 RVA: 0x0005EC2D File Offset: 0x0005CE2D
			internal static Curability.Curable Deserialize(IReader reader, Path path = null)
			{
				Curability.Curable curable = new Curability.Curable(path);
				curable.Replace(reader, false);
				return curable;
			}

			// Token: 0x06003340 RID: 13120 RVA: 0x0005EC40 File Offset: 0x0005CE40
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003341 RID: 13121 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003342 RID: 13122 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003343 RID: 13123 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003344 RID: 13124 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003345 RID: 13125 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003346 RID: 13126 RVA: 0x0005EC58 File Offset: 0x0005CE58
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Curability.Curable>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Curability.Curable> e = new FieldUpdateEventArgs<TValue, Curability.Curable>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000431 RID: 1073
		public sealed class Incurable : IState
		{
			// Token: 0x17000AE3 RID: 2787
			// (get) Token: 0x06003347 RID: 13127 RVA: 0x0005EC81 File Offset: 0x0005CE81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003348 RID: 13128 RVA: 0x0005EC89 File Offset: 0x0005CE89
			internal Incurable(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003349 RID: 13129 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600334A RID: 13130 RVA: 0x0005ECA1 File Offset: 0x0005CEA1
			internal static Curability.Incurable Deserialize(IReader reader, Path path = null)
			{
				Curability.Incurable incurable = new Curability.Incurable(path);
				incurable.Replace(reader, false);
				return incurable;
			}

			// Token: 0x0600334B RID: 13131 RVA: 0x0005ECB4 File Offset: 0x0005CEB4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600334C RID: 13132 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600334D RID: 13133 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600334E RID: 13134 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600334F RID: 13135 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003350 RID: 13136 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003351 RID: 13137 RVA: 0x0005ECCC File Offset: 0x0005CECC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Curability.Incurable>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Curability.Incurable> e = new FieldUpdateEventArgs<TValue, Curability.Incurable>(tag, newValue, oldValue, this);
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
