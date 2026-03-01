using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000AC RID: 172
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class SpecialAbility
{
	// Token: 0x06000C45 RID: 3141 RVA: 0x000846A7 File Offset: 0x000828A7
	public SpecialAbility.cp kla()
	{
		return Enum.Parse<SpecialAbility.cp>(ln.gwc(this.id).mff);
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000846BE File Offset: 0x000828BE
	public string nri
	{
		get
		{
			return ln.gwc(this.id).mfg;
		}
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x000846D0 File Offset: 0x000828D0
	public string isq()
	{
		string text = string.Format(a.fsk(), this.id, this.level);
		if (this.jxm != null && this.jxn == text)
		{
			return this.jxm;
		}
		string text2;
		try
		{
			foreach (jm jm in jn.fut())
			{
				if (jm.lsl.Contains(this.id) && jm.lsc == this.level.ToString())
				{
					this.jxm = jm.lsm.Split(a.fsl(), StringSplitOptions.None)[0];
					this.jxn = text;
					return this.jxm;
				}
			}
			this.jxm = a.fsm();
			this.jxn = text;
			text2 = this.jxm;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.fsn() + this.id + a.fso() + ex.Message);
			this.jxm = a.fsp();
			this.jxn = text;
			text2 = this.jxm;
		}
		return text2;
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x00084810 File Offset: 0x00082A10
	public string lmp()
	{
		return ln.gwc(this.id).mfh;
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x00084822 File Offset: 0x00082A22
	public void kaa()
	{
		this.jxm = null;
		this.jxn = null;
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x00084810 File Offset: 0x00082A10
	public string hck()
	{
		return ln.gwc(this.id).mfh;
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x000846A7 File Offset: 0x000828A7
	public SpecialAbility.cp moz()
	{
		return Enum.Parse<SpecialAbility.cp>(ln.gwc(this.id).mff);
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x00084810 File Offset: 0x00082A10
	public string eoc()
	{
		return ln.gwc(this.id).mfh;
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x06000C4D RID: 3149 RVA: 0x000846A7 File Offset: 0x000828A7
	public SpecialAbility.cp nrj
	{
		get
		{
			return Enum.Parse<SpecialAbility.cp>(ln.gwc(this.id).mff);
		}
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x00084834 File Offset: 0x00082A34
	public SpecialAbility(string id, float chance, int level, string stat_name = "", string sourceId = "")
	{
		this.id = id;
		this.chance = chance;
		this.level = ((level < 1) ? 1 : level);
		this.stat_name = stat_name;
		this.sourceId = sourceId;
		if (level <= 0)
		{
			Debug.LogWarning(string.Format(a.fsq(), id, level));
		}
		this.bsx();
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x00084822 File Offset: 0x00082A22
	public void bsx()
	{
		this.jxm = null;
		this.jxn = null;
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00084894 File Offset: 0x00082A94
	public string nrg
	{
		get
		{
			string text = string.Format(a.fsr(), this.id, this.level);
			if (this.jxm != null && this.jxn == text)
			{
				return this.jxm;
			}
			string text2;
			try
			{
				foreach (jm jm in jn.fut())
				{
					if (jm.lsl.Contains(this.id) && jm.lsc == this.level.ToString())
					{
						this.jxm = jm.lsm.Split(a.fss(), StringSplitOptions.None)[0];
						this.jxn = text;
						return this.jxm;
					}
				}
				this.jxm = a.s();
				this.jxn = text;
				text2 = this.jxm;
			}
			catch (Exception ex)
			{
				Debug.LogError(a.fst() + this.id + a.fsu() + ex.Message);
				this.jxm = a.s();
				this.jxn = text;
				text2 = this.jxm;
			}
			return text2;
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00084810 File Offset: 0x00082A10
	public string nrf
	{
		get
		{
			return ln.gwc(this.id).mfh;
		}
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x000846BE File Offset: 0x000828BE
	public string cck()
	{
		return ln.gwc(this.id).mfg;
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x000846BE File Offset: 0x000828BE
	public string bld()
	{
		return ln.gwc(this.id).mfg;
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x000849D4 File Offset: 0x00082BD4
	public string fnb()
	{
		return MainController.kfg.i18N_Controller.dhe(ln.gwc(this.id).mfe, null);
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x000849F8 File Offset: 0x00082BF8
	public string bao()
	{
		string text = string.Format(a.fsv(), this.id, this.level);
		if (this.jxm != null && this.jxn == text)
		{
			return this.jxm;
		}
		string text2;
		try
		{
			foreach (jm jm in jn.fut())
			{
				if (jm.lsl.Contains(this.id) && jm.lsc == this.level.ToString())
				{
					this.jxm = jm.lsm.Split(a.fsw(), StringSplitOptions.None)[0];
					this.jxn = text;
					return this.jxm;
				}
			}
			this.jxm = a.fsx();
			this.jxn = text;
			text2 = this.jxm;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.fsy() + this.id + a.fsz() + ex.Message);
			this.jxm = a.fta();
			this.jxn = text;
			text2 = this.jxm;
		}
		return text2;
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x000849D4 File Offset: 0x00082BD4
	public string ke()
	{
		return MainController.kfg.i18N_Controller.dhe(ln.gwc(this.id).mfe, null);
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x000846BE File Offset: 0x000828BE
	public string ecx()
	{
		return ln.gwc(this.id).mfg;
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x00084B38 File Offset: 0x00082D38
	public string klb()
	{
		string text = string.Format(a.ftb(), this.id, this.level);
		if (this.jxm != null && this.jxn == text)
		{
			return this.jxm;
		}
		string text2;
		try
		{
			foreach (jm jm in jn.fut())
			{
				if (jm.lsl.Contains(this.id) && jm.lsc == this.level.ToString())
				{
					this.jxm = jm.lsm.Split(a.ftc(), StringSplitOptions.None)[0];
					this.jxn = text;
					return this.jxm;
				}
			}
			this.jxm = a.ftd();
			this.jxn = text;
			text2 = this.jxm;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.fte() + this.id + a.ftf() + ex.Message);
			this.jxm = a.ftg();
			this.jxn = text;
			text2 = this.jxm;
		}
		return text2;
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x000846A7 File Offset: 0x000828A7
	public SpecialAbility.cp mgg()
	{
		return Enum.Parse<SpecialAbility.cp>(ln.gwc(this.id).mff);
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x06000C5A RID: 3162 RVA: 0x000849D4 File Offset: 0x00082BD4
	public string nrh
	{
		get
		{
			return MainController.kfg.i18N_Controller.dhe(ln.gwc(this.id).mfe, null);
		}
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x00084C78 File Offset: 0x00082E78
	public string kqy()
	{
		string text = string.Format(a.fth(), this.id, this.level);
		if (this.jxm != null && this.jxn == text)
		{
			return this.jxm;
		}
		string text2;
		try
		{
			foreach (jm jm in jn.fut())
			{
				if (jm.lsl.Contains(this.id) && jm.lsc == this.level.ToString())
				{
					this.jxm = jm.lsm.Split(a.fti(), StringSplitOptions.None)[0];
					this.jxn = text;
					return this.jxm;
				}
			}
			this.jxm = a.ftj();
			this.jxn = text;
			text2 = this.jxm;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ftk() + this.id + a.ftl() + ex.Message);
			this.jxm = a.ftm();
			this.jxn = text;
			text2 = this.jxm;
		}
		return text2;
	}

	// Token: 0x040003EF RID: 1007
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string id;

	// Token: 0x040003F0 RID: 1008
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string stat_name;

	// Token: 0x040003F1 RID: 1009
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int level;

	// Token: 0x040003F2 RID: 1010
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string sourceId;

	// Token: 0x040003F3 RID: 1011
	[JsonIgnore]
	private string jxm;

	// Token: 0x040003F4 RID: 1012
	[JsonIgnore]
	private string jxn;

	// Token: 0x040003F5 RID: 1013
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float chance;

	// Token: 0x020000AD RID: 173
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum cp
	{
		// Token: 0x040003F7 RID: 1015
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		attack_buff,
		// Token: 0x040003F8 RID: 1016
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		self_buff,
		// Token: 0x040003F9 RID: 1017
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		house_buff,
		// Token: 0x040003FA RID: 1018
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		relate_buff
	}
}
