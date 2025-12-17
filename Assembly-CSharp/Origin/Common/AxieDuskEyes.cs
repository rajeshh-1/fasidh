using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200057F RID: 1407
	public sealed class AxieDuskEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060046E5 RID: 18149 RVA: 0x00076E71 File Offset: 0x00075071
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060046E6 RID: 18150 RVA: 0x00076E79 File Offset: 0x00075079
		// (set) Token: 0x060046E7 RID: 18151 RVA: 0x00076E81 File Offset: 0x00075081
		public uint Tag { get; set; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060046E8 RID: 18152 RVA: 0x00076E8A File Offset: 0x0007508A
		// (set) Token: 0x060046E9 RID: 18153 RVA: 0x00076E92 File Offset: 0x00075092
		public IState Variant { get; set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060046EA RID: 18154 RVA: 0x00076E9B File Offset: 0x0007509B
		[JsonIgnore]
		public AxieDuskEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDuskEyes.Unknown;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060046EB RID: 18155 RVA: 0x00076EA8 File Offset: 0x000750A8
		[JsonIgnore]
		public AxieDuskEyes.CursedDoll CursedDollVariant
		{
			get
			{
				return this.Variant as AxieDuskEyes.CursedDoll;
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060046EC RID: 18156 RVA: 0x00076EB5 File Offset: 0x000750B5
		[JsonIgnore]
		public AxieDuskEyes.Phantom PhantomVariant
		{
			get
			{
				return this.Variant as AxieDuskEyes.Phantom;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060046ED RID: 18157 RVA: 0x00076EC2 File Offset: 0x000750C2
		[JsonIgnore]
		public AxieDuskEyes.GrandFinale GrandFinaleVariant
		{
			get
			{
				return this.Variant as AxieDuskEyes.GrandFinale;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060046EE RID: 18158 RVA: 0x00076ECF File Offset: 0x000750CF
		[JsonIgnore]
		public AxieDuskEyes.Fulu FuluVariant
		{
			get
			{
				return this.Variant as AxieDuskEyes.Fulu;
			}
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x00076EDC File Offset: 0x000750DC
		public AxieDuskEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060046F0 RID: 18160 RVA: 0x00076EE8 File Offset: 0x000750E8
		public AxieDuskEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDuskEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDuskEyes.CursedDoll(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieDuskEyes.Phantom(this.Path.GetNested(3U));
				return;
			case 5U:
				this.Variant = new AxieDuskEyes.GrandFinale(this.Path.GetNested(5U));
				return;
			case 7U:
				this.Variant = new AxieDuskEyes.Fulu(this.Path.GetNested(7U));
				return;
			}
			this.Variant = new AxieDuskEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x00076FC9 File Offset: 0x000751C9
		public static AxieDuskEyes NewUnknown(Path path = null)
		{
			return new AxieDuskEyes(path, 0U);
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x00076FD2 File Offset: 0x000751D2
		public static AxieDuskEyes NewCursedDoll(Path path = null)
		{
			return new AxieDuskEyes(path, 1U);
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x00076FDB File Offset: 0x000751DB
		public static AxieDuskEyes NewPhantom(Path path = null)
		{
			return new AxieDuskEyes(path, 3U);
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x00076FE4 File Offset: 0x000751E4
		public static AxieDuskEyes NewGrandFinale(Path path = null)
		{
			return new AxieDuskEyes(path, 5U);
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x00076FED File Offset: 0x000751ED
		public static AxieDuskEyes NewFulu(Path path = null)
		{
			return new AxieDuskEyes(path, 7U);
		}

		// Token: 0x14000298 RID: 664
		// (add) Token: 0x060046F6 RID: 18166 RVA: 0x00076FF8 File Offset: 0x000751F8
		// (remove) Token: 0x060046F7 RID: 18167 RVA: 0x0007702C File Offset: 0x0007522C
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskEyes>> OnUpdate;

		// Token: 0x060046F8 RID: 18168 RVA: 0x0007705F File Offset: 0x0007525F
		public static void ClearUpdateHandlers()
		{
			AxieDuskEyes.OnUpdate = null;
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x00077067 File Offset: 0x00075267
		public static AxieDuskEyes Deserialize(IReader reader, Path path = null)
		{
			AxieDuskEyes axieDuskEyes = new AxieDuskEyes(path);
			axieDuskEyes.Replace(reader, false);
			return axieDuskEyes;
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x00077078 File Offset: 0x00075278
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x000770D9 File Offset: 0x000752D9
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x000770EC File Offset: 0x000752EC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDuskEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDuskEyes.CursedDoll.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDuskEyes.Phantom.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieDuskEyes.GrandFinale.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxieDuskEyes.Fulu.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060046FD RID: 18173 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060046FE RID: 18174 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x000771B8 File Offset: 0x000753B8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskEyes> e = new VariantUpdateEventArgs<AxieDuskEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskEyes>> onUpdate = AxieDuskEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004701 RID: 18177 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x06004702 RID: 18178 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x000771FD File Offset: 0x000753FD
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040014C5 RID: 5317
		public const uint UnknownTag = 0U;

		// Token: 0x040014C6 RID: 5318
		public const uint CursedDollTag = 1U;

		// Token: 0x040014C7 RID: 5319
		public const uint PhantomTag = 3U;

		// Token: 0x040014C8 RID: 5320
		public const uint GrandFinaleTag = 5U;

		// Token: 0x040014C9 RID: 5321
		public const uint FuluTag = 7U;

		// Token: 0x02000580 RID: 1408
		public sealed class Unknown : IState
		{
			// Token: 0x17000DF3 RID: 3571
			// (get) Token: 0x06004704 RID: 18180 RVA: 0x00077205 File Offset: 0x00075405
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004705 RID: 18181 RVA: 0x0007720D File Offset: 0x0007540D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004706 RID: 18182 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004707 RID: 18183 RVA: 0x00077225 File Offset: 0x00075425
			internal static AxieDuskEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEyes.Unknown unknown = new AxieDuskEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004708 RID: 18184 RVA: 0x00077238 File Offset: 0x00075438
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004709 RID: 18185 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600470A RID: 18186 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600470B RID: 18187 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600470C RID: 18188 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600470D RID: 18189 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600470E RID: 18190 RVA: 0x00077250 File Offset: 0x00075450
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDuskEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000581 RID: 1409
		public sealed class CursedDoll : IState
		{
			// Token: 0x17000DF4 RID: 3572
			// (get) Token: 0x0600470F RID: 18191 RVA: 0x00077279 File Offset: 0x00075479
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004710 RID: 18192 RVA: 0x00077281 File Offset: 0x00075481
			internal CursedDoll(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004711 RID: 18193 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004712 RID: 18194 RVA: 0x00077299 File Offset: 0x00075499
			internal static AxieDuskEyes.CursedDoll Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEyes.CursedDoll cursedDoll = new AxieDuskEyes.CursedDoll(path);
				cursedDoll.Replace(reader, false);
				return cursedDoll;
			}

			// Token: 0x06004713 RID: 18195 RVA: 0x000772AC File Offset: 0x000754AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004714 RID: 18196 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004715 RID: 18197 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004716 RID: 18198 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004717 RID: 18199 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004718 RID: 18200 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004719 RID: 18201 RVA: 0x000772C4 File Offset: 0x000754C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEyes.CursedDoll>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEyes.CursedDoll> e = new FieldUpdateEventArgs<TValue, AxieDuskEyes.CursedDoll>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000582 RID: 1410
		public sealed class Phantom : IState
		{
			// Token: 0x17000DF5 RID: 3573
			// (get) Token: 0x0600471A RID: 18202 RVA: 0x000772ED File Offset: 0x000754ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600471B RID: 18203 RVA: 0x000772F5 File Offset: 0x000754F5
			internal Phantom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600471C RID: 18204 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600471D RID: 18205 RVA: 0x0007730D File Offset: 0x0007550D
			internal static AxieDuskEyes.Phantom Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEyes.Phantom phantom = new AxieDuskEyes.Phantom(path);
				phantom.Replace(reader, false);
				return phantom;
			}

			// Token: 0x0600471E RID: 18206 RVA: 0x00077320 File Offset: 0x00075520
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600471F RID: 18207 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004720 RID: 18208 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004721 RID: 18209 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004722 RID: 18210 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004723 RID: 18211 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004724 RID: 18212 RVA: 0x00077338 File Offset: 0x00075538
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEyes.Phantom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEyes.Phantom> e = new FieldUpdateEventArgs<TValue, AxieDuskEyes.Phantom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000583 RID: 1411
		public sealed class GrandFinale : IState
		{
			// Token: 0x17000DF6 RID: 3574
			// (get) Token: 0x06004725 RID: 18213 RVA: 0x00077361 File Offset: 0x00075561
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004726 RID: 18214 RVA: 0x00077369 File Offset: 0x00075569
			internal GrandFinale(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004727 RID: 18215 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004728 RID: 18216 RVA: 0x00077381 File Offset: 0x00075581
			internal static AxieDuskEyes.GrandFinale Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEyes.GrandFinale grandFinale = new AxieDuskEyes.GrandFinale(path);
				grandFinale.Replace(reader, false);
				return grandFinale;
			}

			// Token: 0x06004729 RID: 18217 RVA: 0x00077394 File Offset: 0x00075594
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600472A RID: 18218 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600472B RID: 18219 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600472C RID: 18220 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600472D RID: 18221 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600472E RID: 18222 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600472F RID: 18223 RVA: 0x000773AC File Offset: 0x000755AC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEyes.GrandFinale>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEyes.GrandFinale> e = new FieldUpdateEventArgs<TValue, AxieDuskEyes.GrandFinale>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000584 RID: 1412
		public sealed class Fulu : IState
		{
			// Token: 0x17000DF7 RID: 3575
			// (get) Token: 0x06004730 RID: 18224 RVA: 0x000773D5 File Offset: 0x000755D5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004731 RID: 18225 RVA: 0x000773DD File Offset: 0x000755DD
			internal Fulu(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004732 RID: 18226 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004733 RID: 18227 RVA: 0x000773F5 File Offset: 0x000755F5
			internal static AxieDuskEyes.Fulu Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEyes.Fulu fulu = new AxieDuskEyes.Fulu(path);
				fulu.Replace(reader, false);
				return fulu;
			}

			// Token: 0x06004734 RID: 18228 RVA: 0x00077408 File Offset: 0x00075608
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004735 RID: 18229 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004736 RID: 18230 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004737 RID: 18231 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004738 RID: 18232 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004739 RID: 18233 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600473A RID: 18234 RVA: 0x00077420 File Offset: 0x00075620
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEyes.Fulu>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEyes.Fulu> e = new FieldUpdateEventArgs<TValue, AxieDuskEyes.Fulu>(tag, newValue, oldValue, this);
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
