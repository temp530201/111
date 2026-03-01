using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001BE RID: 446
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class SerializableDoubleVDictionary<TKey, TValue1, TValue2>
{
	// Token: 0x06002428 RID: 9256 RVA: 0x001216AC File Offset: 0x0011F8AC
	public void jzx()
	{
		this.ktu.Clear();
		foreach (SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry entry in this.entries)
		{
			this.ktu[entry.key] = new ValueTuple<TValue1, TValue2>(entry.value1, entry.value2);
		}
	}

	// Token: 0x06002429 RID: 9257 RVA: 0x00121728 File Offset: 0x0011F928
	public void hqa()
	{
		this.ktu.Clear();
		foreach (SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry entry in this.entries)
		{
			this.ktu[entry.key] = new ValueTuple<TValue1, TValue2>(entry.value1, entry.value2);
		}
	}

	// Token: 0x0600242A RID: 9258 RVA: 0x001217A4 File Offset: 0x0011F9A4
	public void mpe()
	{
		this.ktu.Clear();
		foreach (SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry entry in this.entries)
		{
			this.ktu[entry.key] = new ValueTuple<TValue1, TValue2>(entry.value1, entry.value2);
		}
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x00121820 File Offset: 0x0011FA20
	public Dictionary<TKey, ValueTuple<TValue1, TValue2>> dws()
	{
		this.dwt();
		return this.ktu;
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x00121830 File Offset: 0x0011FA30
	public void dwr(TKey a, TValue1 b, TValue2 c)
	{
		this.entries.Add(new SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry
		{
			key = a,
			value1 = b,
			value2 = c
		});
		this.ktu[a] = new ValueTuple<TValue1, TValue2>(b, c);
	}

	// Token: 0x0600242D RID: 9261 RVA: 0x0012187C File Offset: 0x0011FA7C
	public void dwt()
	{
		this.ktu.Clear();
		foreach (SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry entry in this.entries)
		{
			this.ktu[entry.key] = new ValueTuple<TValue1, TValue2>(entry.value1, entry.value2);
		}
	}

	// Token: 0x0600242F RID: 9263 RVA: 0x00121918 File Offset: 0x0011FB18
	public void bgh()
	{
		this.ktu.Clear();
		foreach (SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry entry in this.entries)
		{
			this.ktu[entry.key] = new ValueTuple<TValue1, TValue2>(entry.value1, entry.value2);
		}
	}

	// Token: 0x04000A08 RID: 2568
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private List<SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry> entries = new List<SerializableDoubleVDictionary<TKey, TValue1, TValue2>.Entry>();

	// Token: 0x04000A09 RID: 2569
	private Dictionary<TKey, ValueTuple<TValue1, TValue2>> ktu = new Dictionary<TKey, ValueTuple<TValue1, TValue2>>();

	// Token: 0x020001BF RID: 447
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	private struct Entry
	{
		// Token: 0x04000A0A RID: 2570
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public TKey key;

		// Token: 0x04000A0B RID: 2571
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public TValue1 value1;

		// Token: 0x04000A0C RID: 2572
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public TValue2 value2;
	}
}
