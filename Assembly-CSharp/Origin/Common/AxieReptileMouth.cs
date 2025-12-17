using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000633 RID: 1587
	public sealed class AxieReptileMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x0600516E RID: 20846 RVA: 0x00083C0D File Offset: 0x00081E0D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x0600516F RID: 20847 RVA: 0x00083C15 File Offset: 0x00081E15
		// (set) Token: 0x06005170 RID: 20848 RVA: 0x00083C1D File Offset: 0x00081E1D
		public uint Tag { get; set; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06005171 RID: 20849 RVA: 0x00083C26 File Offset: 0x00081E26
		// (set) Token: 0x06005172 RID: 20850 RVA: 0x00083C2E File Offset: 0x00081E2E
		public IState Variant { get; set; }

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06005173 RID: 20851 RVA: 0x00083C37 File Offset: 0x00081E37
		[JsonIgnore]
		public AxieReptileMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.Unknown;
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06005174 RID: 20852 RVA: 0x00083C44 File Offset: 0x00081E44
		[JsonIgnore]
		public AxieReptileMouth.ToothlessBite ToothlessBiteVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.ToothlessBite;
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06005175 RID: 20853 RVA: 0x00083C51 File Offset: 0x00081E51
		[JsonIgnore]
		public AxieReptileMouth.Kotaro KotaroVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.Kotaro;
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06005176 RID: 20854 RVA: 0x00083C5E File Offset: 0x00081E5E
		[JsonIgnore]
		public AxieReptileMouth.RazorBite RazorBiteVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.RazorBite;
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06005177 RID: 20855 RVA: 0x00083C6B File Offset: 0x00081E6B
		[JsonIgnore]
		public AxieReptileMouth.TinyTurtle TinyTurtleVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.TinyTurtle;
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06005178 RID: 20856 RVA: 0x00083C78 File Offset: 0x00081E78
		[JsonIgnore]
		public AxieReptileMouth.ChemicalFang ChemicalFangVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.ChemicalFang;
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06005179 RID: 20857 RVA: 0x00083C85 File Offset: 0x00081E85
		[JsonIgnore]
		public AxieReptileMouth.TinyDino TinyDinoVariant
		{
			get
			{
				return this.Variant as AxieReptileMouth.TinyDino;
			}
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x00083C92 File Offset: 0x00081E92
		public AxieReptileMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x00083C9C File Offset: 0x00081E9C
		public AxieReptileMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptileMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptileMouth.ChemicalFang(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptileMouth.ToothlessBite(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieReptileMouth.TinyDino(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieReptileMouth.Kotaro(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieReptileMouth.RazorBite(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieReptileMouth.TinyTurtle(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieReptileMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x00083DBD File Offset: 0x00081FBD
		public static AxieReptileMouth NewUnknown(Path path = null)
		{
			return new AxieReptileMouth(path, 0U);
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x00083DC6 File Offset: 0x00081FC6
		public static AxieReptileMouth NewToothlessBite(Path path = null)
		{
			return new AxieReptileMouth(path, 2U);
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x00083DCF File Offset: 0x00081FCF
		public static AxieReptileMouth NewKotaro(Path path = null)
		{
			return new AxieReptileMouth(path, 4U);
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x00083DD8 File Offset: 0x00081FD8
		public static AxieReptileMouth NewRazorBite(Path path = null)
		{
			return new AxieReptileMouth(path, 8U);
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x00083DE1 File Offset: 0x00081FE1
		public static AxieReptileMouth NewTinyTurtle(Path path = null)
		{
			return new AxieReptileMouth(path, 10U);
		}

		// Token: 0x06005181 RID: 20865 RVA: 0x00083DEB File Offset: 0x00081FEB
		public static AxieReptileMouth NewChemicalFang(Path path = null)
		{
			return new AxieReptileMouth(path, 1U);
		}

		// Token: 0x06005182 RID: 20866 RVA: 0x00083DF4 File Offset: 0x00081FF4
		public static AxieReptileMouth NewTinyDino(Path path = null)
		{
			return new AxieReptileMouth(path, 3U);
		}

		// Token: 0x140002D1 RID: 721
		// (add) Token: 0x06005183 RID: 20867 RVA: 0x00083E00 File Offset: 0x00082000
		// (remove) Token: 0x06005184 RID: 20868 RVA: 0x00083E34 File Offset: 0x00082034
		public static event EventHandler<VariantUpdateEventArgs<AxieReptileMouth>> OnUpdate;

		// Token: 0x06005185 RID: 20869 RVA: 0x00083E67 File Offset: 0x00082067
		public static void ClearUpdateHandlers()
		{
			AxieReptileMouth.OnUpdate = null;
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x00083E6F File Offset: 0x0008206F
		public static AxieReptileMouth Deserialize(IReader reader, Path path = null)
		{
			AxieReptileMouth axieReptileMouth = new AxieReptileMouth(path);
			axieReptileMouth.Replace(reader, false);
			return axieReptileMouth;
		}

		// Token: 0x06005187 RID: 20871 RVA: 0x00083E80 File Offset: 0x00082080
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x00083EFB File Offset: 0x000820FB
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x00083F10 File Offset: 0x00082110
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptileMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptileMouth.ChemicalFang.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptileMouth.ToothlessBite.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieReptileMouth.TinyDino.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptileMouth.Kotaro.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieReptileMouth.RazorBite.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieReptileMouth.TinyTurtle.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x00084020 File Offset: 0x00082220
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptileMouth> e = new VariantUpdateEventArgs<AxieReptileMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptileMouth>> onUpdate = AxieReptileMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x00084065 File Offset: 0x00082265
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400169D RID: 5789
		public const uint UnknownTag = 0U;

		// Token: 0x0400169E RID: 5790
		public const uint ToothlessBiteTag = 2U;

		// Token: 0x0400169F RID: 5791
		public const uint KotaroTag = 4U;

		// Token: 0x040016A0 RID: 5792
		public const uint RazorBiteTag = 8U;

		// Token: 0x040016A1 RID: 5793
		public const uint TinyTurtleTag = 10U;

		// Token: 0x040016A2 RID: 5794
		public const uint ChemicalFangTag = 1U;

		// Token: 0x040016A3 RID: 5795
		public const uint TinyDinoTag = 3U;

		// Token: 0x02000634 RID: 1588
		public sealed class Unknown : IState
		{
			// Token: 0x17000F95 RID: 3989
			// (get) Token: 0x06005191 RID: 20881 RVA: 0x0008406D File Offset: 0x0008226D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005192 RID: 20882 RVA: 0x00084075 File Offset: 0x00082275
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005193 RID: 20883 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005194 RID: 20884 RVA: 0x0008408D File Offset: 0x0008228D
			internal static AxieReptileMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.Unknown unknown = new AxieReptileMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06005195 RID: 20885 RVA: 0x000840A0 File Offset: 0x000822A0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005196 RID: 20886 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005197 RID: 20887 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005198 RID: 20888 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005199 RID: 20889 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600519A RID: 20890 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600519B RID: 20891 RVA: 0x000840B8 File Offset: 0x000822B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000635 RID: 1589
		public sealed class ToothlessBite : IState
		{
			// Token: 0x17000F96 RID: 3990
			// (get) Token: 0x0600519C RID: 20892 RVA: 0x000840E1 File Offset: 0x000822E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600519D RID: 20893 RVA: 0x000840E9 File Offset: 0x000822E9
			internal ToothlessBite(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600519E RID: 20894 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600519F RID: 20895 RVA: 0x00084101 File Offset: 0x00082301
			internal static AxieReptileMouth.ToothlessBite Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.ToothlessBite toothlessBite = new AxieReptileMouth.ToothlessBite(path);
				toothlessBite.Replace(reader, false);
				return toothlessBite;
			}

			// Token: 0x060051A0 RID: 20896 RVA: 0x00084114 File Offset: 0x00082314
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060051A1 RID: 20897 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060051A2 RID: 20898 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060051A3 RID: 20899 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051A4 RID: 20900 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051A5 RID: 20901 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051A6 RID: 20902 RVA: 0x0008412C File Offset: 0x0008232C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.ToothlessBite>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.ToothlessBite> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.ToothlessBite>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000636 RID: 1590
		public sealed class Kotaro : IState
		{
			// Token: 0x17000F97 RID: 3991
			// (get) Token: 0x060051A7 RID: 20903 RVA: 0x00084155 File Offset: 0x00082355
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060051A8 RID: 20904 RVA: 0x0008415D File Offset: 0x0008235D
			internal Kotaro(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060051A9 RID: 20905 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060051AA RID: 20906 RVA: 0x00084175 File Offset: 0x00082375
			internal static AxieReptileMouth.Kotaro Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.Kotaro kotaro = new AxieReptileMouth.Kotaro(path);
				kotaro.Replace(reader, false);
				return kotaro;
			}

			// Token: 0x060051AB RID: 20907 RVA: 0x00084188 File Offset: 0x00082388
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060051AC RID: 20908 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060051AD RID: 20909 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060051AE RID: 20910 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051AF RID: 20911 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051B0 RID: 20912 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051B1 RID: 20913 RVA: 0x000841A0 File Offset: 0x000823A0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.Kotaro>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.Kotaro> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.Kotaro>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000637 RID: 1591
		public sealed class RazorBite : IState
		{
			// Token: 0x17000F98 RID: 3992
			// (get) Token: 0x060051B2 RID: 20914 RVA: 0x000841C9 File Offset: 0x000823C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060051B3 RID: 20915 RVA: 0x000841D1 File Offset: 0x000823D1
			internal RazorBite(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060051B4 RID: 20916 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060051B5 RID: 20917 RVA: 0x000841E9 File Offset: 0x000823E9
			internal static AxieReptileMouth.RazorBite Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.RazorBite razorBite = new AxieReptileMouth.RazorBite(path);
				razorBite.Replace(reader, false);
				return razorBite;
			}

			// Token: 0x060051B6 RID: 20918 RVA: 0x000841FC File Offset: 0x000823FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060051B7 RID: 20919 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060051B8 RID: 20920 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060051B9 RID: 20921 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051BA RID: 20922 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051BB RID: 20923 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051BC RID: 20924 RVA: 0x00084214 File Offset: 0x00082414
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.RazorBite>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.RazorBite> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.RazorBite>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000638 RID: 1592
		public sealed class TinyTurtle : IState
		{
			// Token: 0x17000F99 RID: 3993
			// (get) Token: 0x060051BD RID: 20925 RVA: 0x0008423D File Offset: 0x0008243D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060051BE RID: 20926 RVA: 0x00084245 File Offset: 0x00082445
			internal TinyTurtle(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060051BF RID: 20927 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060051C0 RID: 20928 RVA: 0x0008425D File Offset: 0x0008245D
			internal static AxieReptileMouth.TinyTurtle Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.TinyTurtle tinyTurtle = new AxieReptileMouth.TinyTurtle(path);
				tinyTurtle.Replace(reader, false);
				return tinyTurtle;
			}

			// Token: 0x060051C1 RID: 20929 RVA: 0x00084270 File Offset: 0x00082470
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060051C2 RID: 20930 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060051C3 RID: 20931 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060051C4 RID: 20932 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051C5 RID: 20933 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051C6 RID: 20934 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051C7 RID: 20935 RVA: 0x00084288 File Offset: 0x00082488
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.TinyTurtle>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.TinyTurtle> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.TinyTurtle>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000639 RID: 1593
		public sealed class ChemicalFang : IState
		{
			// Token: 0x17000F9A RID: 3994
			// (get) Token: 0x060051C8 RID: 20936 RVA: 0x000842B1 File Offset: 0x000824B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060051C9 RID: 20937 RVA: 0x000842B9 File Offset: 0x000824B9
			internal ChemicalFang(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060051CA RID: 20938 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060051CB RID: 20939 RVA: 0x000842D1 File Offset: 0x000824D1
			internal static AxieReptileMouth.ChemicalFang Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.ChemicalFang chemicalFang = new AxieReptileMouth.ChemicalFang(path);
				chemicalFang.Replace(reader, false);
				return chemicalFang;
			}

			// Token: 0x060051CC RID: 20940 RVA: 0x000842E4 File Offset: 0x000824E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060051CD RID: 20941 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060051CE RID: 20942 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060051CF RID: 20943 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051D0 RID: 20944 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051D1 RID: 20945 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051D2 RID: 20946 RVA: 0x000842FC File Offset: 0x000824FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.ChemicalFang>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.ChemicalFang> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.ChemicalFang>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200063A RID: 1594
		public sealed class TinyDino : IState
		{
			// Token: 0x17000F9B RID: 3995
			// (get) Token: 0x060051D3 RID: 20947 RVA: 0x00084325 File Offset: 0x00082525
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060051D4 RID: 20948 RVA: 0x0008432D File Offset: 0x0008252D
			internal TinyDino(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060051D5 RID: 20949 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060051D6 RID: 20950 RVA: 0x00084345 File Offset: 0x00082545
			internal static AxieReptileMouth.TinyDino Deserialize(IReader reader, Path path = null)
			{
				AxieReptileMouth.TinyDino tinyDino = new AxieReptileMouth.TinyDino(path);
				tinyDino.Replace(reader, false);
				return tinyDino;
			}

			// Token: 0x060051D7 RID: 20951 RVA: 0x00084358 File Offset: 0x00082558
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060051D8 RID: 20952 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060051D9 RID: 20953 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060051DA RID: 20954 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051DB RID: 20955 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051DC RID: 20956 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060051DD RID: 20957 RVA: 0x00084370 File Offset: 0x00082570
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileMouth.TinyDino>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileMouth.TinyDino> e = new FieldUpdateEventArgs<TValue, AxieReptileMouth.TinyDino>(tag, newValue, oldValue, this);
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
