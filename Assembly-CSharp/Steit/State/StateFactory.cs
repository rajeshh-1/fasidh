using System;
using System.Reflection;
using Steit.Codec;

namespace Steit.State
{
	// Token: 0x020001FE RID: 510
	public static class StateFactory
	{
		// Token: 0x06000D47 RID: 3399 RVA: 0x00024AF0 File Offset: 0x00022CF0
		static StateFactory()
		{
			StateFactory.Deserializers["System.Byte"] = ((IReader reader) => reader.ReadByte());
			StateFactory.Deserializers["System.UInt16"] = ((IReader reader) => reader.ReadUInt16());
			StateFactory.Deserializers["System.UInt32"] = ((IReader reader) => reader.ReadUInt32());
			StateFactory.Deserializers["System.UInt64"] = ((IReader reader) => reader.ReadUInt64());
			StateFactory.Deserializers["System.SByte"] = ((IReader reader) => reader.ReadSByte());
			StateFactory.Deserializers["System.Int16"] = ((IReader reader) => reader.ReadInt16());
			StateFactory.Deserializers["System.Int32"] = ((IReader reader) => reader.ReadInt32());
			StateFactory.Deserializers["System.Int64"] = ((IReader reader) => reader.ReadInt64());
			StateFactory.Deserializers["System.Boolean"] = ((IReader reader) => reader.ReadBoolean());
			StateFactory.Deserializers["System.String"] = ((IReader reader) => reader.ReadString());
			StateFactory.IsSized = new StateFactory.Trie<bool>();
			StateFactory.IsSized["System.String"] = true;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00024C57 File Offset: 0x00022E57
		public static bool IsPrimitiveType(Type type)
		{
			return StateFactory.Deserializers[type.FullName] != null;
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00024C6C File Offset: 0x00022E6C
		public static bool IsStateType(Type type)
		{
			return typeof(IState).IsAssignableFrom(type);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00024C7E File Offset: 0x00022E7E
		public static void ValidateType(Type type)
		{
			if (!StateFactory.IsStateType(type) && !StateFactory.IsPrimitiveType(type))
			{
				throw new InvalidOperationException(string.Format("{0} is expected to be a primitive or an IState type.", type.FullName));
			}
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00024CA8 File Offset: 0x00022EA8
		public static T Construct<T>(Path path = null)
		{
			if (StateFactory.IsStateType(typeof(T)))
			{
				return StateFactory.Constructor<T>.Construct(path);
			}
			return default(T);
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00024CD6 File Offset: 0x00022ED6
		public static T Deserialize<T>(IReader reader, Path path = null)
		{
			if (StateFactory.IsStateType(typeof(T)))
			{
				return StateFactory.DeserializeState<T>(reader, path);
			}
			return StateFactory.DeserializePrimitive<T>(reader);
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00024CF7 File Offset: 0x00022EF7
		public static T Deserialize<T>(IReader reader, Path path, uint tag)
		{
			if (StateFactory.IsStateType(typeof(T)))
			{
				return StateFactory.DeserializeState<T>(reader, path.GetNested(tag));
			}
			return StateFactory.DeserializePrimitive<T>(reader);
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00024D20 File Offset: 0x00022F20
		public static T DeserializeNested<T>(IReader reader, Path path, uint tag)
		{
			Type typeFromHandle = typeof(T);
			if (StateFactory.IsStateType(typeFromHandle))
			{
				return StateFactory.DeserializeState<T>(reader.GetNested(), path.GetNested(tag));
			}
			return StateFactory.DeserializePrimitive<T>(StateFactory.IsSized[typeFromHandle.FullName] ? reader.GetNested() : reader);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00024D74 File Offset: 0x00022F74
		private static T DeserializePrimitive<T>(IReader reader)
		{
			Func<IReader, object> func = StateFactory.Deserializers[typeof(T).FullName];
			if (func == null)
			{
				throw new NotSupportedException(string.Format("`{0}` deserialization is not supported.", typeof(T).FullName));
			}
			return (T)((object)func(reader));
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00024DC7 File Offset: 0x00022FC7
		private static T DeserializeState<T>(IReader reader, Path path)
		{
			T t = StateFactory.Deserializer<T>.Deserialize(reader, path);
			if (t == null)
			{
				throw new NullReferenceException(string.Format("`Deserialize(IReader, Path)` method on `{0}` returned `null`.", typeof(T).FullName));
			}
			return t;
		}

		// Token: 0x0400079C RID: 1948
		private static readonly StateFactory.Trie<Func<IReader, object>> Deserializers = new StateFactory.Trie<Func<IReader, object>>();

		// Token: 0x0400079D RID: 1949
		private static readonly StateFactory.Trie<bool> IsSized;

		// Token: 0x020001FF RID: 511
		private class Constructor<T>
		{
			// Token: 0x06000D51 RID: 3409 RVA: 0x00024DF8 File Offset: 0x00022FF8
			static Constructor()
			{
				if (StateFactory.Constructor<T>.constructor == null)
				{
					throw new MissingMethodException(string.Format("Constructor which takes a `Path` on `{0}` is missing.", typeof(T).FullName));
				}
			}

			// Token: 0x06000D52 RID: 3410 RVA: 0x00024E58 File Offset: 0x00023058
			public static T Construct(Path path)
			{
				return (T)((object)StateFactory.Constructor<T>.constructor.Invoke(new object[]
				{
					path
				}));
			}

			// Token: 0x0400079E RID: 1950
			private static readonly ConstructorInfo constructor = typeof(T).GetConstructor(new Type[]
			{
				typeof(Path)
			});
		}

		// Token: 0x02000200 RID: 512
		private class Deserializer<T>
		{
			// Token: 0x06000D54 RID: 3412 RVA: 0x00024E74 File Offset: 0x00023074
			static Deserializer()
			{
				if (StateFactory.Deserializer<T>.deserializer == null)
				{
					throw new MissingMethodException(string.Format("`Deserialize(IReader, Path)` method on `{0}` is missing.", typeof(T).FullName));
				}
			}

			// Token: 0x06000D55 RID: 3413 RVA: 0x00024EE6 File Offset: 0x000230E6
			public static T Deserialize(IReader reader, Path path)
			{
				return (T)((object)StateFactory.Deserializer<T>.deserializer.Invoke(null, new object[]
				{
					reader,
					path
				}));
			}

			// Token: 0x0400079F RID: 1951
			private static readonly MethodInfo deserializer = typeof(T).GetMethod("Deserialize", new Type[]
			{
				typeof(IReader),
				typeof(Path)
			});
		}

		// Token: 0x02000201 RID: 513
		private class Trie<T>
		{
			// Token: 0x1700047E RID: 1150
			public T this[string index]
			{
				get
				{
					StateFactory.Trie<T>.Node node = this.root;
					for (int i = 0; i < index.Length; i++)
					{
						char c = index[i];
						if (node.children[(int)c] == null)
						{
							return default(T);
						}
						node = node.children[(int)c];
					}
					return node.value;
				}
				set
				{
					StateFactory.Trie<T>.Node node = this.root;
					for (int i = 0; i < index.Length; i++)
					{
						char c = index[i];
						node.children[(int)c] = (node.children[(int)c] ?? new StateFactory.Trie<T>.Node());
						node = node.children[(int)c];
					}
					node.value = value;
				}
			}

			// Token: 0x040007A0 RID: 1952
			private readonly StateFactory.Trie<T>.Node root = new StateFactory.Trie<T>.Node();

			// Token: 0x02000202 RID: 514
			private class Node
			{
				// Token: 0x040007A1 RID: 1953
				internal readonly StateFactory.Trie<T>.Node[] children = new StateFactory.Trie<T>.Node[256];

				// Token: 0x040007A2 RID: 1954
				internal T value;
			}
		}
	}
}
