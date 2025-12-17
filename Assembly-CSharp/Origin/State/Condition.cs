using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200042C RID: 1068
	public sealed class Condition : IEnumState, IState
	{
		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060032F0 RID: 13040 RVA: 0x0005E535 File Offset: 0x0005C735
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x0005E53D File Offset: 0x0005C73D
		// (set) Token: 0x060032F2 RID: 13042 RVA: 0x0005E545 File Offset: 0x0005C745
		public uint Tag { get; set; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x0005E54E File Offset: 0x0005C74E
		// (set) Token: 0x060032F4 RID: 13044 RVA: 0x0005E556 File Offset: 0x0005C756
		public IState Variant { get; set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x0005E55F File Offset: 0x0005C75F
		[JsonIgnore]
		public Condition.Basic BasicVariant
		{
			get
			{
				return this.Variant as Condition.Basic;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060032F6 RID: 13046 RVA: 0x0005E56C File Offset: 0x0005C76C
		[JsonIgnore]
		public Condition.HpInterval HpIntervalVariant
		{
			get
			{
				return this.Variant as Condition.HpInterval;
			}
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x0005E579 File Offset: 0x0005C779
		public Condition(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x0005E584 File Offset: 0x0005C784
		public Condition(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new Condition.Basic(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new Condition.Basic(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new Condition.HpInterval(this.Path.GetNested(1U));
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x0005E5FE File Offset: 0x0005C7FE
		public static Condition NewBasic(Path path = null)
		{
			return new Condition(path, 0U);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x0005E607 File Offset: 0x0005C807
		public static Condition NewHpInterval(Path path = null)
		{
			return new Condition(path, 1U);
		}

		// Token: 0x1400021E RID: 542
		// (add) Token: 0x060032FB RID: 13051 RVA: 0x0005E610 File Offset: 0x0005C810
		// (remove) Token: 0x060032FC RID: 13052 RVA: 0x0005E644 File Offset: 0x0005C844
		public static event EventHandler<VariantUpdateEventArgs<Condition>> OnUpdate;

		// Token: 0x060032FD RID: 13053 RVA: 0x0005E677 File Offset: 0x0005C877
		public static void ClearUpdateHandlers()
		{
			Condition.OnUpdate = null;
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x0005E67F File Offset: 0x0005C87F
		public static Condition Deserialize(IReader reader, Path path = null)
		{
			Condition condition = new Condition(path);
			condition.Replace(reader, false);
			return condition;
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x0005E690 File Offset: 0x0005C890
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

		// Token: 0x06003300 RID: 13056 RVA: 0x0005E6BD File Offset: 0x0005C8BD
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x0005E6D0 File Offset: 0x0005C8D0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, Condition.Basic.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, Condition.HpInterval.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x0005E724 File Offset: 0x0005C924
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Condition> e = new VariantUpdateEventArgs<Condition>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Condition>> onUpdate = Condition.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001132 RID: 4402
		public const uint BasicTag = 0U;

		// Token: 0x04001133 RID: 4403
		public const uint HpIntervalTag = 1U;

		// Token: 0x0200042D RID: 1069
		public sealed class Basic : IState
		{
			// Token: 0x17000AD9 RID: 2777
			// (get) Token: 0x06003306 RID: 13062 RVA: 0x0005E769 File Offset: 0x0005C969
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003307 RID: 13063 RVA: 0x0005E771 File Offset: 0x0005C971
			internal Basic(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003308 RID: 13064 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003309 RID: 13065 RVA: 0x0005E789 File Offset: 0x0005C989
			internal static Condition.Basic Deserialize(IReader reader, Path path = null)
			{
				Condition.Basic basic = new Condition.Basic(path);
				basic.Replace(reader, false);
				return basic;
			}

			// Token: 0x0600330A RID: 13066 RVA: 0x0005E79C File Offset: 0x0005C99C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600330B RID: 13067 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600330C RID: 13068 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600330D RID: 13069 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600330E RID: 13070 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600330F RID: 13071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003310 RID: 13072 RVA: 0x0005E7B4 File Offset: 0x0005C9B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Condition.Basic>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Condition.Basic> e = new FieldUpdateEventArgs<TValue, Condition.Basic>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200042E RID: 1070
		public sealed class HpInterval : IState
		{
			// Token: 0x17000ADA RID: 2778
			// (get) Token: 0x06003311 RID: 13073 RVA: 0x0005E7DD File Offset: 0x0005C9DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000ADB RID: 2779
			// (get) Token: 0x06003312 RID: 13074 RVA: 0x0005E7E5 File Offset: 0x0005C9E5
			// (set) Token: 0x06003313 RID: 13075 RVA: 0x0005E7ED File Offset: 0x0005C9ED
			public uint MinHp { get; set; }

			// Token: 0x17000ADC RID: 2780
			// (get) Token: 0x06003314 RID: 13076 RVA: 0x0005E7F6 File Offset: 0x0005C9F6
			// (set) Token: 0x06003315 RID: 13077 RVA: 0x0005E7FE File Offset: 0x0005C9FE
			public uint MaxHp { get; set; }

			// Token: 0x06003316 RID: 13078 RVA: 0x0005E807 File Offset: 0x0005CA07
			internal HpInterval(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400021F RID: 543
			// (add) Token: 0x06003317 RID: 13079 RVA: 0x0005E820 File Offset: 0x0005CA20
			// (remove) Token: 0x06003318 RID: 13080 RVA: 0x0005E854 File Offset: 0x0005CA54
			public static event EventHandler<FieldUpdateEventArgs<uint, Condition.HpInterval>> OnMinHpUpdate;

			// Token: 0x14000220 RID: 544
			// (add) Token: 0x06003319 RID: 13081 RVA: 0x0005E888 File Offset: 0x0005CA88
			// (remove) Token: 0x0600331A RID: 13082 RVA: 0x0005E8BC File Offset: 0x0005CABC
			public static event EventHandler<FieldUpdateEventArgs<uint, Condition.HpInterval>> OnMaxHpUpdate;

			// Token: 0x0600331B RID: 13083 RVA: 0x0005E8EF File Offset: 0x0005CAEF
			public static void ClearMinHpUpdateHandlers()
			{
				Condition.HpInterval.OnMinHpUpdate = null;
			}

			// Token: 0x0600331C RID: 13084 RVA: 0x0005E8F7 File Offset: 0x0005CAF7
			public static void ClearMaxHpUpdateHandlers()
			{
				Condition.HpInterval.OnMaxHpUpdate = null;
			}

			// Token: 0x0600331D RID: 13085 RVA: 0x0005E8FF File Offset: 0x0005CAFF
			public static void ClearUpdateHandlers()
			{
				Condition.HpInterval.OnMinHpUpdate = null;
				Condition.HpInterval.OnMaxHpUpdate = null;
			}

			// Token: 0x0600331E RID: 13086 RVA: 0x0005E90D File Offset: 0x0005CB0D
			internal static Condition.HpInterval Deserialize(IReader reader, Path path = null)
			{
				Condition.HpInterval hpInterval = new Condition.HpInterval(path);
				hpInterval.Replace(reader, false);
				return hpInterval;
			}

			// Token: 0x0600331F RID: 13087 RVA: 0x0005E920 File Offset: 0x0005CB20
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				if (tag != 1U)
				{
					return null;
				}
				return new WireType?(WireType.Varint);
			}

			// Token: 0x06003320 RID: 13088 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003321 RID: 13089 RVA: 0x0005E950 File Offset: 0x0005CB50
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.MinHp = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.MinHp, Condition.HpInterval.OnMinHpUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.MaxHp = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.MaxHp, Condition.HpInterval.OnMaxHpUpdate, shouldNotify);
			}

			// Token: 0x06003322 RID: 13090 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003323 RID: 13091 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003324 RID: 13092 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003325 RID: 13093 RVA: 0x0005E9B0 File Offset: 0x0005CBB0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Condition.HpInterval>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Condition.HpInterval> e = new FieldUpdateEventArgs<TValue, Condition.HpInterval>(tag, newValue, oldValue, this);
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
