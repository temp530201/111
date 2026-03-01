using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000182 RID: 386
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public struct SerializableVector3
{
	// Token: 0x06001EFB RID: 7931 RVA: 0x000FCB0C File Offset: 0x000FAD0C
	public Vector3 djc()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x000FCB0C File Offset: 0x000FAD0C
	public Vector3 dad()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x06001EFD RID: 7933 RVA: 0x000FCB0C File Offset: 0x000FAD0C
	public Vector3 fox()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x000FCB0C File Offset: 0x000FAD0C
	public Vector3 lvm()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x000FCB25 File Offset: 0x000FAD25
	public SerializableVector3(Vector3 vector)
	{
		this.x = vector.x;
		this.y = vector.y;
		this.z = vector.z;
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000FCB0C File Offset: 0x000FAD0C
	public Vector3 dtm()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x04000907 RID: 2311
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float x;

	// Token: 0x04000908 RID: 2312
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float y;

	// Token: 0x04000909 RID: 2313
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float z;
}
