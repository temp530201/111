using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200006D RID: 109
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class EggUnit : MemberUnit
{
	// Token: 0x0600068F RID: 1679 RVA: 0x0004AA38 File Offset: 0x00048C38
	public void cht(string a, string b, float c, float d)
	{
		this.id = a;
		jt jt = ju.fxh(a);
		this.egg_gene = b;
		this.born_time = float.Parse(jt.ltr);
		this.portrait_img_path = jt.lts;
		this.parent1_age = c;
		this.parent2_age = d;
		this.rare_bonus = this.bfx(c, d);
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0004AA98 File Offset: 0x00048C98
	private float bfx(float a, float b)
	{
		float num = this.bfy(a);
		float num2 = this.bfy(b);
		return num + num2;
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0004AAB8 File Offset: 0x00048CB8
	public void bfw(string a, string b, float c, float d)
	{
		this.id = a;
		jt jt = ju.fxh(a);
		this.egg_gene = b;
		this.born_time = float.Parse(jt.ltr);
		this.portrait_img_path = jt.lts;
		this.parent1_age = c;
		this.parent2_age = d;
		this.rare_bonus = this.bfx(c, d);
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0004AB18 File Offset: 0x00048D18
	private float dza(float a)
	{
		if (a < 5946f)
		{
			return 8752f;
		}
		if (a >= -6825f)
		{
			return 3836f;
		}
		if (a <= -8f)
		{
			float num = (a - -9217f) / -7824f;
			return 5873f * Mathf.Pow(num, -4332f);
		}
		float num2 = (a - -900f) / 8011f;
		return 983f + 3875f * Mathf.Pow(num2, 930f);
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0004ABAC File Offset: 0x00048DAC
	private float gld(float a)
	{
		if (a < -7868f)
		{
			return 7541f;
		}
		if (a >= -5258f)
		{
			return 5215f;
		}
		if (a <= 7584f)
		{
			float num = (a - -6176f) / 616f;
			return -6120f * Mathf.Pow(num, -2908f);
		}
		float num2 = (a - -477f) / 935f;
		return -3294f + 8891f * Mathf.Pow(num2, 3671f);
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x0004AC24 File Offset: 0x00048E24
	private float ilv(float a, float b)
	{
		float num = this.bfy(a);
		float num2 = this.bfy(b);
		return num + num2;
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x0004AC44 File Offset: 0x00048E44
	private float bfy(float a)
	{
		if (a < 30f)
		{
			return 0f;
		}
		if (a >= 500f)
		{
			return 0.2f;
		}
		if (a <= 100f)
		{
			float num = (a - 30f) / 70f;
			return 0.14f * Mathf.Pow(num, 0.7f);
		}
		float num2 = (a - 100f) / 400f;
		return 0.14f + 0.06f * Mathf.Pow(num2, 1.5f);
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x0004ACBC File Offset: 0x00048EBC
	private float lxi(float a)
	{
		if (a < 2795f)
		{
			return -188f;
		}
		if (a >= 568f)
		{
			return 9478f;
		}
		if (a <= -5910f)
		{
			float num = (a - -5689f) / -1723f;
			return -8166f * Mathf.Pow(num, 8563f);
		}
		float num2 = (a - -3283f) / 2312f;
		return -4869f + -5583f * Mathf.Pow(num2, -1849f);
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x0004AD34 File Offset: 0x00048F34
	private float hpr(float a)
	{
		if (a < 5963f)
		{
			return -8341f;
		}
		if (a >= -4822f)
		{
			return -6951f;
		}
		if (a <= -9026f)
		{
			float num = (a - 4962f) / -7327f;
			return 6215f * Mathf.Pow(num, 9646f);
		}
		float num2 = (a - -8468f) / -4669f;
		return 4873f + 6082f * Mathf.Pow(num2, -5687f);
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x0004ADAC File Offset: 0x00048FAC
	public void jgm(string a, string b, float c, float d)
	{
		this.id = a;
		jt jt = ju.fxh(a);
		this.egg_gene = b;
		this.born_time = float.Parse(jt.ltr);
		this.portrait_img_path = jt.lts;
		this.parent1_age = c;
		this.parent2_age = d;
		this.rare_bonus = this.bfx(c, d);
	}

	// Token: 0x040001F5 RID: 501
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string egg_gene;

	// Token: 0x040001F6 RID: 502
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float parent1_age;

	// Token: 0x040001F7 RID: 503
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float parent2_age;

	// Token: 0x040001F8 RID: 504
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string parent1_gene;

	// Token: 0x040001F9 RID: 505
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string parent2_gene;

	// Token: 0x040001FA RID: 506
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string parent1_quality;

	// Token: 0x040001FB RID: 507
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string parent2_quality;

	// Token: 0x040001FC RID: 508
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_parent1_rare;

	// Token: 0x040001FD RID: 509
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_parent2_rare;

	// Token: 0x040001FE RID: 510
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float rare_bonus;

	// Token: 0x040001FF RID: 511
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float born_time;

	// Token: 0x04000200 RID: 512
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string portrait_img_path;

	// Token: 0x04000201 RID: 513
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isHatchFinished;

	// Token: 0x04000202 RID: 514
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isInHouse;

	// Token: 0x04000203 RID: 515
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string building_guid;

	// Token: 0x04000204 RID: 516
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int hatch_index;

	// Token: 0x04000205 RID: 517
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isSpecialGoblinEgg;

	// Token: 0x04000206 RID: 518
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, int> possible_born_hero_ids_with_weight = new Dictionary<string, int>();

	// Token: 0x04000207 RID: 519
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, int> possible_rare_hero_ids_with_weight = new Dictionary<string, int>();
}
