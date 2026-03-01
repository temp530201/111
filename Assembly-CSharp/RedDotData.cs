using System;
using OPS.Obfuscator.Attribute;

// Token: 0x0200018E RID: 398
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class RedDotData
{
	// Token: 0x06001F0C RID: 7948 RVA: 0x000FCCBE File Offset: 0x000FAEBE
	public void hcf()
	{
		this.isViewed = true;
	}

	// Token: 0x06001F0D RID: 7949 RVA: 0x000FCCC7 File Offset: 0x000FAEC7
	public RedDotData(string id, string category)
	{
		this.id = id;
		this.category = category;
		this.hasTriggered = false;
		this.isViewed = false;
	}

	// Token: 0x06001F0E RID: 7950 RVA: 0x000FCCBE File Offset: 0x000FAEBE
	public void ivs()
	{
		this.isViewed = true;
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x000FCCBE File Offset: 0x000FAEBE
	public void djf()
	{
		this.isViewed = true;
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x000FCCEB File Offset: 0x000FAEEB
	public void djg()
	{
		this.hasTriggered = false;
		this.isViewed = false;
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x000FCCFB File Offset: 0x000FAEFB
	public bool djd()
	{
		return this.hasTriggered && !this.isViewed;
	}

	// Token: 0x06001F12 RID: 7954 RVA: 0x000FCD10 File Offset: 0x000FAF10
	public void dje()
	{
		this.hasTriggered = true;
		this.isViewed = false;
	}

	// Token: 0x06001F13 RID: 7955 RVA: 0x000FCCFB File Offset: 0x000FAEFB
	public bool dly()
	{
		return this.hasTriggered && !this.isViewed;
	}

	// Token: 0x06001F14 RID: 7956 RVA: 0x000FCD10 File Offset: 0x000FAF10
	public void eun()
	{
		this.hasTriggered = true;
		this.isViewed = false;
	}

	// Token: 0x06001F15 RID: 7957 RVA: 0x000FCCBE File Offset: 0x000FAEBE
	public void gzz()
	{
		this.isViewed = true;
	}

	// Token: 0x0400094F RID: 2383
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string id;

	// Token: 0x04000950 RID: 2384
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool hasTriggered;

	// Token: 0x04000951 RID: 2385
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isViewed;

	// Token: 0x04000952 RID: 2386
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string category;
}
