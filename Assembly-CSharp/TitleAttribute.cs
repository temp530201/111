using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001C2 RID: 450
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class TitleAttribute : PropertyAttribute
{
	// Token: 0x06002437 RID: 9271 RVA: 0x00121B34 File Offset: 0x0011FD34
	[CompilerGenerated]
	private void nlh(string a)
	{
		this.<ktv>k__BackingField = a;
	}

	// Token: 0x06002438 RID: 9272 RVA: 0x00121B34 File Offset: 0x0011FD34
	[CompilerGenerated]
	private void kfe(string a)
	{
		this.<ktv>k__BackingField = a;
	}

	// Token: 0x06002439 RID: 9273 RVA: 0x00121B34 File Offset: 0x0011FD34
	[CompilerGenerated]
	private void dih(string a)
	{
		this.<ktv>k__BackingField = a;
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x0600243C RID: 9276 RVA: 0x00121B4C File Offset: 0x0011FD4C
	// (set) Token: 0x0600243A RID: 9274 RVA: 0x00121B34 File Offset: 0x0011FD34
	public string ktv { get; private set; }

	// Token: 0x0600243B RID: 9275 RVA: 0x00121B3D File Offset: 0x0011FD3D
	public TitleAttribute(string title)
	{
		this.ktv = title;
	}

	// Token: 0x0600243D RID: 9277 RVA: 0x00121B34 File Offset: 0x0011FD34
	[CompilerGenerated]
	private void bjr(string a)
	{
		this.<ktv>k__BackingField = a;
	}
}
