using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000435 RID: 1077
	public sealed class EnergyCost : IEnumState, IState
	{
		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600337E RID: 13182 RVA: 0x0005F011 File Offset: 0x0005D211
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x0005F019 File Offset: 0x0005D219
		// (set) Token: 0x06003380 RID: 13184 RVA: 0x0005F021 File Offset: 0x0005D221
		public uint Tag { get; set; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06003381 RID: 13185 RVA: 0x0005F02A File Offset: 0x0005D22A
		// (set) Token: 0x06003382 RID: 13186 RVA: 0x0005F032 File Offset: 0x0005D232
		public IState Variant { get; set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06003383 RID: 13187 RVA: 0x0005F03B File Offset: 0x0005D23B
		[JsonIgnore]
		public EnergyCost.Number NumberVariant
		{
			get
			{
				return this.Variant as EnergyCost.Number;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06003384 RID: 13188 RVA: 0x0005F048 File Offset: 0x0005D248
		[JsonIgnore]
		public EnergyCost.X XVariant
		{
			get
			{
				return this.Variant as EnergyCost.X;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06003385 RID: 13189 RVA: 0x0005F055 File Offset: 0x0005D255
		[JsonIgnore]
		public EnergyCost.None NoneVariant
		{
			get
			{
				return this.Variant as EnergyCost.None;
			}
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x0005F062 File Offset: 0x0005D262
		public EnergyCost(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x0005F06C File Offset: 0x0005D26C
		public EnergyCost(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new EnergyCost.Number(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new EnergyCost.X(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new EnergyCost.None(this.Path.GetNested(2U));
				return;
			default:
				this.Variant = new EnergyCost.Number(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x0005F109 File Offset: 0x0005D309
		public static EnergyCost NewNumber(Path path = null)
		{
			return new EnergyCost(path, 0U);
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x0005F112 File Offset: 0x0005D312
		public static EnergyCost NewX(Path path = null)
		{
			return new EnergyCost(path, 1U);
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x0005F11B File Offset: 0x0005D31B
		public static EnergyCost NewNone(Path path = null)
		{
			return new EnergyCost(path, 2U);
		}

		// Token: 0x14000223 RID: 547
		// (add) Token: 0x0600338B RID: 13195 RVA: 0x0005F124 File Offset: 0x0005D324
		// (remove) Token: 0x0600338C RID: 13196 RVA: 0x0005F158 File Offset: 0x0005D358
		public static event EventHandler<VariantUpdateEventArgs<EnergyCost>> OnUpdate;

		// Token: 0x0600338D RID: 13197 RVA: 0x0005F18B File Offset: 0x0005D38B
		public static void ClearUpdateHandlers()
		{
			EnergyCost.OnUpdate = null;
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x0005F193 File Offset: 0x0005D393
		public static EnergyCost Deserialize(IReader reader, Path path = null)
		{
			EnergyCost energyCost = new EnergyCost(path);
			energyCost.Replace(reader, false);
			return energyCost;
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x0005F1A4 File Offset: 0x0005D3A4
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x0005F1E3 File Offset: 0x0005D3E3
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x0005F1F8 File Offset: 0x0005D3F8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, EnergyCost.Number.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, EnergyCost.X.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, EnergyCost.None.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x0005F274 File Offset: 0x0005D474
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<EnergyCost> e = new VariantUpdateEventArgs<EnergyCost>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<EnergyCost>> onUpdate = EnergyCost.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0400114E RID: 4430
		public const uint NumberTag = 0U;

		// Token: 0x0400114F RID: 4431
		public const uint XTag = 1U;

		// Token: 0x04001150 RID: 4432
		public const uint NoneTag = 2U;

		// Token: 0x02000436 RID: 1078
		public sealed class Number : IState
		{
			// Token: 0x17000AF1 RID: 2801
			// (get) Token: 0x06003396 RID: 13206 RVA: 0x0005F2B9 File Offset: 0x0005D4B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000AF2 RID: 2802
			// (get) Token: 0x06003397 RID: 13207 RVA: 0x0005F2C1 File Offset: 0x0005D4C1
			// (set) Token: 0x06003398 RID: 13208 RVA: 0x0005F2C9 File Offset: 0x0005D4C9
			public byte Energy { get; set; }

			// Token: 0x06003399 RID: 13209 RVA: 0x0005F2D2 File Offset: 0x0005D4D2
			internal Number(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000224 RID: 548
			// (add) Token: 0x0600339A RID: 13210 RVA: 0x0005F2EC File Offset: 0x0005D4EC
			// (remove) Token: 0x0600339B RID: 13211 RVA: 0x0005F320 File Offset: 0x0005D520
			public static event EventHandler<FieldUpdateEventArgs<byte, EnergyCost.Number>> OnEnergyUpdate;

			// Token: 0x0600339C RID: 13212 RVA: 0x0005F353 File Offset: 0x0005D553
			public static void ClearEnergyUpdateHandlers()
			{
				EnergyCost.Number.OnEnergyUpdate = null;
			}

			// Token: 0x0600339D RID: 13213 RVA: 0x0005F353 File Offset: 0x0005D553
			public static void ClearUpdateHandlers()
			{
				EnergyCost.Number.OnEnergyUpdate = null;
			}

			// Token: 0x0600339E RID: 13214 RVA: 0x0005F35B File Offset: 0x0005D55B
			internal static EnergyCost.Number Deserialize(IReader reader, Path path = null)
			{
				EnergyCost.Number number = new EnergyCost.Number(path);
				number.Replace(reader, false);
				return number;
			}

			// Token: 0x0600339F RID: 13215 RVA: 0x0005F36C File Offset: 0x0005D56C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060033A0 RID: 13216 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060033A1 RID: 13217 RVA: 0x0005F38C File Offset: 0x0005D58C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Energy = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.Energy, EnergyCost.Number.OnEnergyUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060033A2 RID: 13218 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033A3 RID: 13219 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033A4 RID: 13220 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033A5 RID: 13221 RVA: 0x0005F3BC File Offset: 0x0005D5BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, EnergyCost.Number>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, EnergyCost.Number> e = new FieldUpdateEventArgs<TValue, EnergyCost.Number>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000437 RID: 1079
		public sealed class X : IState
		{
			// Token: 0x17000AF3 RID: 2803
			// (get) Token: 0x060033A6 RID: 13222 RVA: 0x0005F3E5 File Offset: 0x0005D5E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060033A7 RID: 13223 RVA: 0x0005F3ED File Offset: 0x0005D5ED
			internal X(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060033A8 RID: 13224 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060033A9 RID: 13225 RVA: 0x0005F405 File Offset: 0x0005D605
			internal static EnergyCost.X Deserialize(IReader reader, Path path = null)
			{
				EnergyCost.X x = new EnergyCost.X(path);
				x.Replace(reader, false);
				return x;
			}

			// Token: 0x060033AA RID: 13226 RVA: 0x0005F418 File Offset: 0x0005D618
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060033AB RID: 13227 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060033AC RID: 13228 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060033AD RID: 13229 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033AE RID: 13230 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033AF RID: 13231 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033B0 RID: 13232 RVA: 0x0005F430 File Offset: 0x0005D630
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, EnergyCost.X>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, EnergyCost.X> e = new FieldUpdateEventArgs<TValue, EnergyCost.X>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000438 RID: 1080
		public sealed class None : IState
		{
			// Token: 0x17000AF4 RID: 2804
			// (get) Token: 0x060033B1 RID: 13233 RVA: 0x0005F459 File Offset: 0x0005D659
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060033B2 RID: 13234 RVA: 0x0005F461 File Offset: 0x0005D661
			internal None(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060033B3 RID: 13235 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060033B4 RID: 13236 RVA: 0x0005F479 File Offset: 0x0005D679
			internal static EnergyCost.None Deserialize(IReader reader, Path path = null)
			{
				EnergyCost.None none = new EnergyCost.None(path);
				none.Replace(reader, false);
				return none;
			}

			// Token: 0x060033B5 RID: 13237 RVA: 0x0005F48C File Offset: 0x0005D68C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060033B6 RID: 13238 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060033B7 RID: 13239 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060033B8 RID: 13240 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033B9 RID: 13241 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033BA RID: 13242 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060033BB RID: 13243 RVA: 0x0005F4A4 File Offset: 0x0005D6A4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, EnergyCost.None>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, EnergyCost.None> e = new FieldUpdateEventArgs<TValue, EnergyCost.None>(tag, newValue, oldValue, this);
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
