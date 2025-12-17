using System;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State.Event;

namespace Steit.State
{
	// Token: 0x020001F5 RID: 501
	public class LogEntry : IEnumState, IState
	{
		// Token: 0x06000CCB RID: 3275 RVA: 0x00023E20 File Offset: 0x00022020
		public LogEntry() : this(null)
		{
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x00023E29 File Offset: 0x00022029
		public string Type
		{
			get
			{
				return this.Variant.GetType().Name;
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00023E3B File Offset: 0x0002203B
		public LogEntry(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = 0U;
			this.Variant = new LogEntry.Update(this.Path.GetNested(0U));
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00023E71 File Offset: 0x00022071
		public LogEntry.Update UpdateVariant
		{
			get
			{
				return this.Variant as LogEntry.Update;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00023E7E File Offset: 0x0002207E
		public LogEntry.ListPush ListPushVariant
		{
			get
			{
				return this.Variant as LogEntry.ListPush;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00023E8B File Offset: 0x0002208B
		public LogEntry.ListPop ListPopVariant
		{
			get
			{
				return this.Variant as LogEntry.ListPop;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00023E98 File Offset: 0x00022098
		public LogEntry.MapRemove MapRemoveVariant
		{
			get
			{
				return this.Variant as LogEntry.MapRemove;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x00023EA5 File Offset: 0x000220A5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x00023EAD File Offset: 0x000220AD
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x00023EB5 File Offset: 0x000220B5
		[JsonIgnore]
		public uint Tag { get; set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00023EBE File Offset: 0x000220BE
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x00023EC6 File Offset: 0x000220C6
		[JsonIgnore]
		public IState Variant { get; set; }

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00023ED0 File Offset: 0x000220D0
		public WireType? GetWireType(uint tag)
		{
			if (tag != 0U)
			{
				switch (tag)
				{
				case 8U:
					return new WireType?(WireType.Sized);
				case 9U:
					return new WireType?(WireType.Sized);
				case 12U:
					return new WireType?(WireType.Sized);
				}
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00023F23 File Offset: 0x00022123
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00023F38 File Offset: 0x00022138
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag != 0U)
			{
				switch (tag)
				{
				case 8U:
					this.UpdateAndNotify(8U, LogEntry.ListPush.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
					return;
				case 9U:
					this.UpdateAndNotify(9U, LogEntry.ListPop.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
					return;
				case 12U:
					this.UpdateAndNotify(12U, LogEntry.MapRemove.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
					return;
				}
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(0U, LogEntry.Update.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000CDD RID: 3293 RVA: 0x00023FE0 File Offset: 0x000221E0
		// (remove) Token: 0x06000CDE RID: 3294 RVA: 0x00024014 File Offset: 0x00022214
		public static event EventHandler<VariantUpdateEventArgs<LogEntry>> OnUpdate;

		// Token: 0x06000CDF RID: 3295 RVA: 0x00024047 File Offset: 0x00022247
		public static void ClearUpdateHandlers()
		{
			LogEntry.OnUpdate = null;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0002404F File Offset: 0x0002224F
		public static LogEntry Deserialize(IReader reader, Path path = null)
		{
			LogEntry logEntry = new LogEntry(path);
			logEntry.Replace(reader, false);
			return logEntry;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00024060 File Offset: 0x00022260
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<LogEntry> e = new VariantUpdateEventArgs<LogEntry>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<LogEntry>> onUpdate = LogEntry.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0400077F RID: 1919
		public const uint UpdateTag = 0U;

		// Token: 0x04000780 RID: 1920
		public const uint ListPushTag = 8U;

		// Token: 0x04000781 RID: 1921
		public const uint ListPopTag = 9U;

		// Token: 0x04000782 RID: 1922
		public const uint MapRemoveTag = 12U;

		// Token: 0x020001F6 RID: 502
		public class Update : IState
		{
			// Token: 0x06000CE2 RID: 3298 RVA: 0x000240A5 File Offset: 0x000222A5
			public Update() : this(null)
			{
			}

			// Token: 0x06000CE3 RID: 3299 RVA: 0x000240B0 File Offset: 0x000222B0
			internal Update(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.FlattenPath = new Vector<uint>(this.Path.GetNested(0U), null);
				this.Value = new Bytes(this.Path.GetNested(1U), null);
			}

			// Token: 0x1700046E RID: 1134
			// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00024103 File Offset: 0x00022303
			// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x0002410B File Offset: 0x0002230B
			public Vector<uint> FlattenPath { get; set; }

			// Token: 0x1700046F RID: 1135
			// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00024114 File Offset: 0x00022314
			// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0002411C File Offset: 0x0002231C
			public Bytes Value { get; set; }

			// Token: 0x17000470 RID: 1136
			// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00024125 File Offset: 0x00022325
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000CE9 RID: 3305 RVA: 0x00024130 File Offset: 0x00022330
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

			// Token: 0x06000CEA RID: 3306 RVA: 0x0002415D File Offset: 0x0002235D
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.FlattenPath;
				}
				if (tag != 1U)
				{
					return null;
				}
				return this.Value;
			}

			// Token: 0x06000CEB RID: 3307 RVA: 0x00024178 File Offset: 0x00022378
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.FlattenPath = this.MaybeNotify<Vector<uint>>(0U, Vector<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.FlattenPath, LogEntry.Update.OnFlattenPathUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.Value = this.MaybeNotify<Bytes>(1U, Bytes.Deserialize(reader, this.Path.GetNested(1U)), this.Value, LogEntry.Update.OnValueUpdate, shouldNotify);
			}

			// Token: 0x06000CEC RID: 3308 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000CED RID: 3309 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000CEE RID: 3310 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x1400000F RID: 15
			// (add) Token: 0x06000CEF RID: 3311 RVA: 0x000241F0 File Offset: 0x000223F0
			// (remove) Token: 0x06000CF0 RID: 3312 RVA: 0x00024224 File Offset: 0x00022424
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, LogEntry.Update>> OnFlattenPathUpdate;

			// Token: 0x14000010 RID: 16
			// (add) Token: 0x06000CF1 RID: 3313 RVA: 0x00024258 File Offset: 0x00022458
			// (remove) Token: 0x06000CF2 RID: 3314 RVA: 0x0002428C File Offset: 0x0002248C
			public static event EventHandler<FieldUpdateEventArgs<Bytes, LogEntry.Update>> OnValueUpdate;

			// Token: 0x06000CF3 RID: 3315 RVA: 0x000242BF File Offset: 0x000224BF
			public static void ClearFlattenPathUpdateHandlers()
			{
				LogEntry.Update.OnFlattenPathUpdate = null;
			}

			// Token: 0x06000CF4 RID: 3316 RVA: 0x000242C7 File Offset: 0x000224C7
			public static void ClearValueUpdateHandlers()
			{
				LogEntry.Update.OnValueUpdate = null;
			}

			// Token: 0x06000CF5 RID: 3317 RVA: 0x000242CF File Offset: 0x000224CF
			public static void ClearUpdateHandlers()
			{
				LogEntry.Update.OnFlattenPathUpdate = null;
				LogEntry.Update.OnValueUpdate = null;
			}

			// Token: 0x06000CF6 RID: 3318 RVA: 0x000242DD File Offset: 0x000224DD
			internal static LogEntry.Update Deserialize(IReader reader, Path path = null)
			{
				LogEntry.Update update = new LogEntry.Update(path);
				update.Replace(reader, false);
				return update;
			}

			// Token: 0x06000CF7 RID: 3319 RVA: 0x000242F0 File Offset: 0x000224F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, LogEntry.Update>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, LogEntry.Update> e = new FieldUpdateEventArgs<TValue, LogEntry.Update>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020001F7 RID: 503
		public class ListPush : IState
		{
			// Token: 0x06000CF8 RID: 3320 RVA: 0x00024319 File Offset: 0x00022519
			public ListPush() : this(null)
			{
			}

			// Token: 0x06000CF9 RID: 3321 RVA: 0x00024324 File Offset: 0x00022524
			internal ListPush(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.FlattenPath = new Vector<uint>(this.Path.GetNested(0U), null);
				this.Item = new Bytes(this.Path.GetNested(1U), null);
			}

			// Token: 0x17000471 RID: 1137
			// (get) Token: 0x06000CFA RID: 3322 RVA: 0x00024377 File Offset: 0x00022577
			// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0002437F File Offset: 0x0002257F
			public Vector<uint> FlattenPath { get; private set; }

			// Token: 0x17000472 RID: 1138
			// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00024388 File Offset: 0x00022588
			// (set) Token: 0x06000CFD RID: 3325 RVA: 0x00024390 File Offset: 0x00022590
			public Bytes Item { get; private set; }

			// Token: 0x17000473 RID: 1139
			// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00024399 File Offset: 0x00022599
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000CFF RID: 3327 RVA: 0x000243A4 File Offset: 0x000225A4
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

			// Token: 0x06000D00 RID: 3328 RVA: 0x000243D1 File Offset: 0x000225D1
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.FlattenPath;
				}
				if (tag != 1U)
				{
					return null;
				}
				return this.Item;
			}

			// Token: 0x06000D01 RID: 3329 RVA: 0x000243EC File Offset: 0x000225EC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.FlattenPath = this.MaybeNotify<Vector<uint>>(0U, Vector<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.FlattenPath, LogEntry.ListPush.OnFlattenPathUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.Item = this.MaybeNotify<Bytes>(1U, Bytes.Deserialize(reader, this.Path.GetNested(1U)), this.Item, LogEntry.ListPush.OnItemUpdate, shouldNotify);
			}

			// Token: 0x06000D02 RID: 3330 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000D03 RID: 3331 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000D04 RID: 3332 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x14000011 RID: 17
			// (add) Token: 0x06000D05 RID: 3333 RVA: 0x00024464 File Offset: 0x00022664
			// (remove) Token: 0x06000D06 RID: 3334 RVA: 0x00024498 File Offset: 0x00022698
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, LogEntry.ListPush>> OnFlattenPathUpdate;

			// Token: 0x14000012 RID: 18
			// (add) Token: 0x06000D07 RID: 3335 RVA: 0x000244CC File Offset: 0x000226CC
			// (remove) Token: 0x06000D08 RID: 3336 RVA: 0x00024500 File Offset: 0x00022700
			public static event EventHandler<FieldUpdateEventArgs<Bytes, LogEntry.ListPush>> OnItemUpdate;

			// Token: 0x06000D09 RID: 3337 RVA: 0x00024533 File Offset: 0x00022733
			public static void ClearFlattenPathUpdateHandlers()
			{
				LogEntry.ListPush.OnFlattenPathUpdate = null;
			}

			// Token: 0x06000D0A RID: 3338 RVA: 0x0002453B File Offset: 0x0002273B
			public static void ClearItemUpdateHandlers()
			{
				LogEntry.ListPush.OnItemUpdate = null;
			}

			// Token: 0x06000D0B RID: 3339 RVA: 0x00024543 File Offset: 0x00022743
			public static void ClearUpdateHandlers()
			{
				LogEntry.ListPush.OnFlattenPathUpdate = null;
				LogEntry.ListPush.OnItemUpdate = null;
			}

			// Token: 0x06000D0C RID: 3340 RVA: 0x00024551 File Offset: 0x00022751
			internal static LogEntry.ListPush Deserialize(IReader reader, Path path = null)
			{
				LogEntry.ListPush listPush = new LogEntry.ListPush(path);
				listPush.Replace(reader, false);
				return listPush;
			}

			// Token: 0x06000D0D RID: 3341 RVA: 0x00024564 File Offset: 0x00022764
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, LogEntry.ListPush>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, LogEntry.ListPush> e = new FieldUpdateEventArgs<TValue, LogEntry.ListPush>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020001F8 RID: 504
		public class ListPop : IState
		{
			// Token: 0x06000D0E RID: 3342 RVA: 0x0002458D File Offset: 0x0002278D
			public ListPop() : this(null)
			{
			}

			// Token: 0x06000D0F RID: 3343 RVA: 0x00024596 File Offset: 0x00022796
			internal ListPop(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.FlattenPath = new Vector<uint>(this.Path.GetNested(0U), null);
			}

			// Token: 0x17000474 RID: 1140
			// (get) Token: 0x06000D10 RID: 3344 RVA: 0x000245C6 File Offset: 0x000227C6
			// (set) Token: 0x06000D11 RID: 3345 RVA: 0x000245CE File Offset: 0x000227CE
			public Vector<uint> FlattenPath { get; private set; }

			// Token: 0x17000475 RID: 1141
			// (get) Token: 0x06000D12 RID: 3346 RVA: 0x000245D7 File Offset: 0x000227D7
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000D13 RID: 3347 RVA: 0x000245E0 File Offset: 0x000227E0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06000D14 RID: 3348 RVA: 0x00024600 File Offset: 0x00022800
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.FlattenPath;
				}
				return null;
			}

			// Token: 0x06000D15 RID: 3349 RVA: 0x0002460D File Offset: 0x0002280D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.FlattenPath = this.MaybeNotify<Vector<uint>>(0U, Vector<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.FlattenPath, LogEntry.ListPop.OnFlattenPathUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000D16 RID: 3350 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000D17 RID: 3351 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000D18 RID: 3352 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x14000013 RID: 19
			// (add) Token: 0x06000D19 RID: 3353 RVA: 0x00024648 File Offset: 0x00022848
			// (remove) Token: 0x06000D1A RID: 3354 RVA: 0x0002467C File Offset: 0x0002287C
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, LogEntry.ListPop>> OnFlattenPathUpdate;

			// Token: 0x06000D1B RID: 3355 RVA: 0x000246AF File Offset: 0x000228AF
			public static void ClearFlattenPathUpdateHandlers()
			{
				LogEntry.ListPop.OnFlattenPathUpdate = null;
			}

			// Token: 0x06000D1C RID: 3356 RVA: 0x000246AF File Offset: 0x000228AF
			public static void ClearUpdateHandlers()
			{
				LogEntry.ListPop.OnFlattenPathUpdate = null;
			}

			// Token: 0x06000D1D RID: 3357 RVA: 0x000246B7 File Offset: 0x000228B7
			internal static LogEntry.ListPop Deserialize(IReader reader, Path path = null)
			{
				LogEntry.ListPop listPop = new LogEntry.ListPop(path);
				listPop.Replace(reader, false);
				return listPop;
			}

			// Token: 0x06000D1E RID: 3358 RVA: 0x000246C8 File Offset: 0x000228C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, LogEntry.ListPop>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, LogEntry.ListPop> e = new FieldUpdateEventArgs<TValue, LogEntry.ListPop>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020001F9 RID: 505
		public class MapRemove : IState
		{
			// Token: 0x06000D1F RID: 3359 RVA: 0x000246F1 File Offset: 0x000228F1
			public MapRemove() : this(null)
			{
			}

			// Token: 0x06000D20 RID: 3360 RVA: 0x000246FA File Offset: 0x000228FA
			internal MapRemove(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.FlattenPath = new Vector<uint>(this.Path.GetNested(0U), null);
			}

			// Token: 0x17000476 RID: 1142
			// (get) Token: 0x06000D21 RID: 3361 RVA: 0x0002472A File Offset: 0x0002292A
			// (set) Token: 0x06000D22 RID: 3362 RVA: 0x00024732 File Offset: 0x00022932
			public Vector<uint> FlattenPath { get; private set; }

			// Token: 0x17000477 RID: 1143
			// (get) Token: 0x06000D23 RID: 3363 RVA: 0x0002473B File Offset: 0x0002293B
			// (set) Token: 0x06000D24 RID: 3364 RVA: 0x00024743 File Offset: 0x00022943
			public uint Key { get; private set; }

			// Token: 0x17000478 RID: 1144
			// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0002474C File Offset: 0x0002294C
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000D26 RID: 3366 RVA: 0x00024754 File Offset: 0x00022954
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
				return new WireType?(WireType.Varint);
			}

			// Token: 0x06000D27 RID: 3367 RVA: 0x00024781 File Offset: 0x00022981
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.FlattenPath;
				}
				return null;
			}

			// Token: 0x06000D28 RID: 3368 RVA: 0x00024790 File Offset: 0x00022990
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.FlattenPath = this.MaybeNotify<Vector<uint>>(0U, Vector<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.FlattenPath, LogEntry.MapRemove.OnFlattenPathUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.Key = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.Key, LogEntry.MapRemove.OnKeyUpdate, shouldNotify);
			}

			// Token: 0x06000D29 RID: 3369 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000D2A RID: 3370 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000D2B RID: 3371 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x14000014 RID: 20
			// (add) Token: 0x06000D2C RID: 3372 RVA: 0x000247FC File Offset: 0x000229FC
			// (remove) Token: 0x06000D2D RID: 3373 RVA: 0x00024830 File Offset: 0x00022A30
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, LogEntry.MapRemove>> OnFlattenPathUpdate;

			// Token: 0x14000015 RID: 21
			// (add) Token: 0x06000D2E RID: 3374 RVA: 0x00024864 File Offset: 0x00022A64
			// (remove) Token: 0x06000D2F RID: 3375 RVA: 0x00024898 File Offset: 0x00022A98
			public static event EventHandler<FieldUpdateEventArgs<uint, LogEntry.MapRemove>> OnKeyUpdate;

			// Token: 0x06000D30 RID: 3376 RVA: 0x000248CB File Offset: 0x00022ACB
			public static void ClearFlattenPathUpdateHandlers()
			{
				LogEntry.MapRemove.OnFlattenPathUpdate = null;
			}

			// Token: 0x06000D31 RID: 3377 RVA: 0x000248D3 File Offset: 0x00022AD3
			public static void ClearKeyUpdateHandlers()
			{
				LogEntry.MapRemove.OnKeyUpdate = null;
			}

			// Token: 0x06000D32 RID: 3378 RVA: 0x000248DB File Offset: 0x00022ADB
			public static void ClearUpdateHandlers()
			{
				LogEntry.MapRemove.OnFlattenPathUpdate = null;
				LogEntry.MapRemove.OnKeyUpdate = null;
			}

			// Token: 0x06000D33 RID: 3379 RVA: 0x000248E9 File Offset: 0x00022AE9
			internal static LogEntry.MapRemove Deserialize(IReader reader, Path path = null)
			{
				LogEntry.MapRemove mapRemove = new LogEntry.MapRemove(path);
				mapRemove.Replace(reader, false);
				return mapRemove;
			}

			// Token: 0x06000D34 RID: 3380 RVA: 0x000248FC File Offset: 0x00022AFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, LogEntry.MapRemove>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, LogEntry.MapRemove> e = new FieldUpdateEventArgs<TValue, LogEntry.MapRemove>(tag, newValue, oldValue, this);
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
