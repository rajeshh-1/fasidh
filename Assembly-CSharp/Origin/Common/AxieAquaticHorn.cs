using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000474 RID: 1140
	public sealed class AxieAquaticHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06003799 RID: 14233 RVA: 0x00064A4D File Offset: 0x00062C4D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x0600379A RID: 14234 RVA: 0x00064A55 File Offset: 0x00062C55
		// (set) Token: 0x0600379B RID: 14235 RVA: 0x00064A5D File Offset: 0x00062C5D
		public uint Tag { get; set; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x0600379C RID: 14236 RVA: 0x00064A66 File Offset: 0x00062C66
		// (set) Token: 0x0600379D RID: 14237 RVA: 0x00064A6E File Offset: 0x00062C6E
		public IState Variant { get; set; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x00064A77 File Offset: 0x00062C77
		[JsonIgnore]
		public AxieAquaticHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.Unknown;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x0600379F RID: 14239 RVA: 0x00064A84 File Offset: 0x00062C84
		[JsonIgnore]
		public AxieAquaticHorn.Babylonia BabyloniaVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.Babylonia;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x00064A91 File Offset: 0x00062C91
		[JsonIgnore]
		public AxieAquaticHorn.TealShell TealShellVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.TealShell;
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060037A1 RID: 14241 RVA: 0x00064A9E File Offset: 0x00062C9E
		[JsonIgnore]
		public AxieAquaticHorn.Clamshell ClamshellVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.Clamshell;
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x060037A2 RID: 14242 RVA: 0x00064AAB File Offset: 0x00062CAB
		[JsonIgnore]
		public AxieAquaticHorn.Anemone AnemoneVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.Anemone;
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060037A3 RID: 14243 RVA: 0x00064AB8 File Offset: 0x00062CB8
		[JsonIgnore]
		public AxieAquaticHorn.Oranda OrandaVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.Oranda;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060037A4 RID: 14244 RVA: 0x00064AC5 File Offset: 0x00062CC5
		[JsonIgnore]
		public AxieAquaticHorn.ShoalStar ShoalStarVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.ShoalStar;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060037A5 RID: 14245 RVA: 0x00064AD2 File Offset: 0x00062CD2
		[JsonIgnore]
		public AxieAquaticHorn.Jellytacle JellytacleVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.Jellytacle;
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060037A6 RID: 14246 RVA: 0x00064ADF File Offset: 0x00062CDF
		[JsonIgnore]
		public AxieAquaticHorn.DarkseaJellyfish DarkseaJellyfishVariant
		{
			get
			{
				return this.Variant as AxieAquaticHorn.DarkseaJellyfish;
			}
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x00064AEC File Offset: 0x00062CEC
		public AxieAquaticHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x00064AF8 File Offset: 0x00062CF8
		public AxieAquaticHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieAquaticHorn.Jellytacle(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieAquaticHorn.Babylonia(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieAquaticHorn.DarkseaJellyfish(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieAquaticHorn.TealShell(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieAquaticHorn.Clamshell(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieAquaticHorn.Anemone(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieAquaticHorn.Oranda(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieAquaticHorn.ShoalStar(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieAquaticHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x00064C52 File Offset: 0x00062E52
		public static AxieAquaticHorn NewUnknown(Path path = null)
		{
			return new AxieAquaticHorn(path, 0U);
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x00064C5B File Offset: 0x00062E5B
		public static AxieAquaticHorn NewBabylonia(Path path = null)
		{
			return new AxieAquaticHorn(path, 2U);
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x00064C64 File Offset: 0x00062E64
		public static AxieAquaticHorn NewTealShell(Path path = null)
		{
			return new AxieAquaticHorn(path, 4U);
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x00064C6D File Offset: 0x00062E6D
		public static AxieAquaticHorn NewClamshell(Path path = null)
		{
			return new AxieAquaticHorn(path, 6U);
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x00064C76 File Offset: 0x00062E76
		public static AxieAquaticHorn NewAnemone(Path path = null)
		{
			return new AxieAquaticHorn(path, 8U);
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x00064C7F File Offset: 0x00062E7F
		public static AxieAquaticHorn NewOranda(Path path = null)
		{
			return new AxieAquaticHorn(path, 10U);
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x00064C89 File Offset: 0x00062E89
		public static AxieAquaticHorn NewShoalStar(Path path = null)
		{
			return new AxieAquaticHorn(path, 12U);
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x00064C93 File Offset: 0x00062E93
		public static AxieAquaticHorn NewJellytacle(Path path = null)
		{
			return new AxieAquaticHorn(path, 1U);
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x00064C9C File Offset: 0x00062E9C
		public static AxieAquaticHorn NewDarkseaJellyfish(Path path = null)
		{
			return new AxieAquaticHorn(path, 3U);
		}

		// Token: 0x14000252 RID: 594
		// (add) Token: 0x060037B2 RID: 14258 RVA: 0x00064CA8 File Offset: 0x00062EA8
		// (remove) Token: 0x060037B3 RID: 14259 RVA: 0x00064CDC File Offset: 0x00062EDC
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticHorn>> OnUpdate;

		// Token: 0x060037B4 RID: 14260 RVA: 0x00064D0F File Offset: 0x00062F0F
		public static void ClearUpdateHandlers()
		{
			AxieAquaticHorn.OnUpdate = null;
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x00064D17 File Offset: 0x00062F17
		public static AxieAquaticHorn Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticHorn axieAquaticHorn = new AxieAquaticHorn(path);
			axieAquaticHorn.Replace(reader, false);
			return axieAquaticHorn;
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x00064D28 File Offset: 0x00062F28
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
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x00064DB9 File Offset: 0x00062FB9
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x00064DCC File Offset: 0x00062FCC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieAquaticHorn.Jellytacle.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticHorn.Babylonia.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieAquaticHorn.DarkseaJellyfish.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticHorn.TealShell.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieAquaticHorn.Clamshell.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieAquaticHorn.Anemone.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieAquaticHorn.Oranda.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieAquaticHorn.ShoalStar.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x00064F20 File Offset: 0x00063120
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticHorn> e = new VariantUpdateEventArgs<AxieAquaticHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticHorn>> onUpdate = AxieAquaticHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x00064F6D File Offset: 0x0006316D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001224 RID: 4644
		public const uint UnknownTag = 0U;

		// Token: 0x04001225 RID: 4645
		public const uint BabyloniaTag = 2U;

		// Token: 0x04001226 RID: 4646
		public const uint TealShellTag = 4U;

		// Token: 0x04001227 RID: 4647
		public const uint ClamshellTag = 6U;

		// Token: 0x04001228 RID: 4648
		public const uint AnemoneTag = 8U;

		// Token: 0x04001229 RID: 4649
		public const uint OrandaTag = 10U;

		// Token: 0x0400122A RID: 4650
		public const uint ShoalStarTag = 12U;

		// Token: 0x0400122B RID: 4651
		public const uint JellytacleTag = 1U;

		// Token: 0x0400122C RID: 4652
		public const uint DarkseaJellyfishTag = 3U;

		// Token: 0x02000475 RID: 1141
		public sealed class Unknown : IState
		{
			// Token: 0x17000B9E RID: 2974
			// (get) Token: 0x060037C0 RID: 14272 RVA: 0x00064F75 File Offset: 0x00063175
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060037C1 RID: 14273 RVA: 0x00064F7D File Offset: 0x0006317D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060037C2 RID: 14274 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060037C3 RID: 14275 RVA: 0x00064F95 File Offset: 0x00063195
			internal static AxieAquaticHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.Unknown unknown = new AxieAquaticHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060037C4 RID: 14276 RVA: 0x00064FA8 File Offset: 0x000631A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060037C5 RID: 14277 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060037C6 RID: 14278 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060037C7 RID: 14279 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037C8 RID: 14280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037C9 RID: 14281 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037CA RID: 14282 RVA: 0x00064FC0 File Offset: 0x000631C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000476 RID: 1142
		public sealed class Babylonia : IState
		{
			// Token: 0x17000B9F RID: 2975
			// (get) Token: 0x060037CB RID: 14283 RVA: 0x00064FE9 File Offset: 0x000631E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060037CC RID: 14284 RVA: 0x00064FF1 File Offset: 0x000631F1
			internal Babylonia(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060037CD RID: 14285 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060037CE RID: 14286 RVA: 0x00065009 File Offset: 0x00063209
			internal static AxieAquaticHorn.Babylonia Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.Babylonia babylonia = new AxieAquaticHorn.Babylonia(path);
				babylonia.Replace(reader, false);
				return babylonia;
			}

			// Token: 0x060037CF RID: 14287 RVA: 0x0006501C File Offset: 0x0006321C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060037D0 RID: 14288 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060037D1 RID: 14289 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060037D2 RID: 14290 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037D3 RID: 14291 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037D4 RID: 14292 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037D5 RID: 14293 RVA: 0x00065034 File Offset: 0x00063234
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.Babylonia>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.Babylonia> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.Babylonia>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000477 RID: 1143
		public sealed class TealShell : IState
		{
			// Token: 0x17000BA0 RID: 2976
			// (get) Token: 0x060037D6 RID: 14294 RVA: 0x0006505D File Offset: 0x0006325D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060037D7 RID: 14295 RVA: 0x00065065 File Offset: 0x00063265
			internal TealShell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060037D8 RID: 14296 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060037D9 RID: 14297 RVA: 0x0006507D File Offset: 0x0006327D
			internal static AxieAquaticHorn.TealShell Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.TealShell tealShell = new AxieAquaticHorn.TealShell(path);
				tealShell.Replace(reader, false);
				return tealShell;
			}

			// Token: 0x060037DA RID: 14298 RVA: 0x00065090 File Offset: 0x00063290
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060037DB RID: 14299 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060037DC RID: 14300 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060037DD RID: 14301 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037DE RID: 14302 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037DF RID: 14303 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037E0 RID: 14304 RVA: 0x000650A8 File Offset: 0x000632A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.TealShell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.TealShell> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.TealShell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000478 RID: 1144
		public sealed class Clamshell : IState
		{
			// Token: 0x17000BA1 RID: 2977
			// (get) Token: 0x060037E1 RID: 14305 RVA: 0x000650D1 File Offset: 0x000632D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060037E2 RID: 14306 RVA: 0x000650D9 File Offset: 0x000632D9
			internal Clamshell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060037E3 RID: 14307 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060037E4 RID: 14308 RVA: 0x000650F1 File Offset: 0x000632F1
			internal static AxieAquaticHorn.Clamshell Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.Clamshell clamshell = new AxieAquaticHorn.Clamshell(path);
				clamshell.Replace(reader, false);
				return clamshell;
			}

			// Token: 0x060037E5 RID: 14309 RVA: 0x00065104 File Offset: 0x00063304
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060037E6 RID: 14310 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060037E7 RID: 14311 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060037E8 RID: 14312 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037E9 RID: 14313 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037EA RID: 14314 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037EB RID: 14315 RVA: 0x0006511C File Offset: 0x0006331C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.Clamshell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.Clamshell> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.Clamshell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000479 RID: 1145
		public sealed class Anemone : IState
		{
			// Token: 0x17000BA2 RID: 2978
			// (get) Token: 0x060037EC RID: 14316 RVA: 0x00065145 File Offset: 0x00063345
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060037ED RID: 14317 RVA: 0x0006514D File Offset: 0x0006334D
			internal Anemone(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060037EE RID: 14318 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060037EF RID: 14319 RVA: 0x00065165 File Offset: 0x00063365
			internal static AxieAquaticHorn.Anemone Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.Anemone anemone = new AxieAquaticHorn.Anemone(path);
				anemone.Replace(reader, false);
				return anemone;
			}

			// Token: 0x060037F0 RID: 14320 RVA: 0x00065178 File Offset: 0x00063378
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060037F1 RID: 14321 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060037F2 RID: 14322 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060037F3 RID: 14323 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037F4 RID: 14324 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037F5 RID: 14325 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037F6 RID: 14326 RVA: 0x00065190 File Offset: 0x00063390
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.Anemone>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.Anemone> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.Anemone>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200047A RID: 1146
		public sealed class Oranda : IState
		{
			// Token: 0x17000BA3 RID: 2979
			// (get) Token: 0x060037F7 RID: 14327 RVA: 0x000651B9 File Offset: 0x000633B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060037F8 RID: 14328 RVA: 0x000651C1 File Offset: 0x000633C1
			internal Oranda(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060037F9 RID: 14329 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060037FA RID: 14330 RVA: 0x000651D9 File Offset: 0x000633D9
			internal static AxieAquaticHorn.Oranda Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.Oranda oranda = new AxieAquaticHorn.Oranda(path);
				oranda.Replace(reader, false);
				return oranda;
			}

			// Token: 0x060037FB RID: 14331 RVA: 0x000651EC File Offset: 0x000633EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060037FC RID: 14332 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060037FD RID: 14333 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060037FE RID: 14334 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060037FF RID: 14335 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003800 RID: 14336 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003801 RID: 14337 RVA: 0x00065204 File Offset: 0x00063404
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.Oranda>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.Oranda> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.Oranda>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200047B RID: 1147
		public sealed class ShoalStar : IState
		{
			// Token: 0x17000BA4 RID: 2980
			// (get) Token: 0x06003802 RID: 14338 RVA: 0x0006522D File Offset: 0x0006342D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003803 RID: 14339 RVA: 0x00065235 File Offset: 0x00063435
			internal ShoalStar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003804 RID: 14340 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003805 RID: 14341 RVA: 0x0006524D File Offset: 0x0006344D
			internal static AxieAquaticHorn.ShoalStar Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.ShoalStar shoalStar = new AxieAquaticHorn.ShoalStar(path);
				shoalStar.Replace(reader, false);
				return shoalStar;
			}

			// Token: 0x06003806 RID: 14342 RVA: 0x00065260 File Offset: 0x00063460
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003807 RID: 14343 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003808 RID: 14344 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003809 RID: 14345 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600380A RID: 14346 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600380B RID: 14347 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600380C RID: 14348 RVA: 0x00065278 File Offset: 0x00063478
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.ShoalStar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.ShoalStar> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.ShoalStar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200047C RID: 1148
		public sealed class Jellytacle : IState
		{
			// Token: 0x17000BA5 RID: 2981
			// (get) Token: 0x0600380D RID: 14349 RVA: 0x000652A1 File Offset: 0x000634A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600380E RID: 14350 RVA: 0x000652A9 File Offset: 0x000634A9
			internal Jellytacle(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600380F RID: 14351 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003810 RID: 14352 RVA: 0x000652C1 File Offset: 0x000634C1
			internal static AxieAquaticHorn.Jellytacle Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.Jellytacle jellytacle = new AxieAquaticHorn.Jellytacle(path);
				jellytacle.Replace(reader, false);
				return jellytacle;
			}

			// Token: 0x06003811 RID: 14353 RVA: 0x000652D4 File Offset: 0x000634D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003812 RID: 14354 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003813 RID: 14355 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003814 RID: 14356 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003815 RID: 14357 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003816 RID: 14358 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003817 RID: 14359 RVA: 0x000652EC File Offset: 0x000634EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.Jellytacle>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.Jellytacle> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.Jellytacle>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200047D RID: 1149
		public sealed class DarkseaJellyfish : IState
		{
			// Token: 0x17000BA6 RID: 2982
			// (get) Token: 0x06003818 RID: 14360 RVA: 0x00065315 File Offset: 0x00063515
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003819 RID: 14361 RVA: 0x0006531D File Offset: 0x0006351D
			internal DarkseaJellyfish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600381A RID: 14362 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600381B RID: 14363 RVA: 0x00065335 File Offset: 0x00063535
			internal static AxieAquaticHorn.DarkseaJellyfish Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticHorn.DarkseaJellyfish darkseaJellyfish = new AxieAquaticHorn.DarkseaJellyfish(path);
				darkseaJellyfish.Replace(reader, false);
				return darkseaJellyfish;
			}

			// Token: 0x0600381C RID: 14364 RVA: 0x00065348 File Offset: 0x00063548
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600381D RID: 14365 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600381E RID: 14366 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600381F RID: 14367 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003820 RID: 14368 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003821 RID: 14369 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003822 RID: 14370 RVA: 0x00065360 File Offset: 0x00063560
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticHorn.DarkseaJellyfish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticHorn.DarkseaJellyfish> e = new FieldUpdateEventArgs<TValue, AxieAquaticHorn.DarkseaJellyfish>(tag, newValue, oldValue, this);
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
