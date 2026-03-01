using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000D2 RID: 210
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class ActivityEventUnit
{
	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0009D026 File Offset: 0x0009B226
	public string nte
	{
		get
		{
			return ix.flx(this.eventId).lob;
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0009D038 File Offset: 0x0009B238
	public ActivityEventUnit(string eventId)
	{
		this.eventId = eventId;
		this.cav();
		this.current_gen_duration = this.max_gen_duration;
		iw iw = ix.flx(eventId);
		if (iw != null)
		{
			this.max_summon_duration = float.Parse(iw.loe);
			this.current_summon_duration = this.max_summon_duration;
			this.max_count = float.Parse(iw.loh);
			this.spawn_interval = float.Parse(iw.loi);
			return;
		}
		Debug.LogError(a.hgi() + eventId + a.hgj());
		this.max_summon_duration = 0f;
		this.current_summon_duration = 0f;
		this.max_count = 0f;
		this.spawn_interval = 0f;
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x0009D0F0 File Offset: 0x0009B2F0
	private void osh()
	{
		iw iw = ix.flx(this.eventId);
		if (iw == null || string.IsNullOrEmpty(iw.loc))
		{
			Debug.LogError(a.hgk() + this.eventId + a.hgl());
			this.max_gen_duration = 414f;
			return;
		}
		string[] array = iw.loc.Split((char)(-81), StringSplitOptions.None);
		if (array.Length >= 2)
		{
			float num = float.Parse(array[0]);
			float num2 = float.Parse(array[1]);
			this.max_gen_duration = global::UnityEngine.Random.Range(num, num2);
			return;
		}
		Debug.LogError(a.hgm() + this.eventId + a.hgn() + iw.loc);
		this.max_gen_duration = -43f;
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0009D1A0 File Offset: 0x0009B3A0
	public void njb(string a)
	{
		bool flag = this.summoning;
		bool flag2 = this.isReadyToSummon;
		float num = this.current_summon_duration;
		float num2 = this.current_gen_duration;
		float num3 = this.max_gen_duration;
		int num4 = this.bury_hero_count;
		bool flag3 = this.isNew;
		this.eventId = a;
		iw iw = ix.flx(this.eventId);
		if (iw != null)
		{
			float num5 = float.Parse(iw.loe);
			float num6 = float.Parse(iw.loh);
			float num7 = float.Parse(iw.loi);
			if (flag || flag2)
			{
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.current_summon_duration = num;
				this.current_gen_duration = num2;
				this.max_gen_duration = num3;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				if (flag && num > num5)
				{
					this.current_summon_duration = num5;
					return;
				}
			}
			else
			{
				this.cav();
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				if (num2 > this.max_gen_duration)
				{
					this.current_gen_duration = this.max_gen_duration;
					return;
				}
				this.current_gen_duration = num2;
				return;
			}
		}
		else
		{
			Debug.LogError(a.hgo() + this.eventId + a.hgp());
		}
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x0009D304 File Offset: 0x0009B504
	private void cav()
	{
		iw iw = ix.flx(this.eventId);
		if (iw == null || string.IsNullOrEmpty(iw.loc))
		{
			Debug.LogError(a.hgi() + this.eventId + a.hgq());
			this.max_gen_duration = 0f;
			return;
		}
		string[] array = iw.loc.Split('|', StringSplitOptions.None);
		if (array.Length >= 2)
		{
			float num = float.Parse(array[0]);
			float num2 = float.Parse(array[1]);
			this.max_gen_duration = global::UnityEngine.Random.Range(num, num2);
			return;
		}
		Debug.LogError(a.hgr() + this.eventId + a.hgs() + iw.loc);
		this.max_gen_duration = 0f;
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x0009D3B4 File Offset: 0x0009B5B4
	public void caw(string a)
	{
		bool flag = this.summoning;
		bool flag2 = this.isReadyToSummon;
		float num = this.current_summon_duration;
		float num2 = this.current_gen_duration;
		float num3 = this.max_gen_duration;
		int num4 = this.bury_hero_count;
		bool flag3 = this.isNew;
		this.eventId = a;
		iw iw = ix.flx(this.eventId);
		if (iw != null)
		{
			float num5 = float.Parse(iw.loe);
			float num6 = float.Parse(iw.loh);
			float num7 = float.Parse(iw.loi);
			if (flag || flag2)
			{
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.current_summon_duration = num;
				this.current_gen_duration = num2;
				this.max_gen_duration = num3;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				if (flag && num > num5)
				{
					this.current_summon_duration = num5;
					return;
				}
			}
			else
			{
				this.cav();
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				if (num2 > this.max_gen_duration)
				{
					this.current_gen_duration = this.max_gen_duration;
					return;
				}
				this.current_gen_duration = num2;
				return;
			}
		}
		else
		{
			Debug.LogError(a.hgi() + this.eventId + a.hgj());
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0009D518 File Offset: 0x0009B718
	private void doq()
	{
		iw iw = ix.flx(this.eventId);
		if (iw == null || string.IsNullOrEmpty(iw.loc))
		{
			Debug.LogError(a.hgt() + this.eventId + a.hgu());
			this.max_gen_duration = -8299f;
			return;
		}
		string[] array = iw.loc.Split('`', StringSplitOptions.None);
		if (array.Length >= 2)
		{
			float num = float.Parse(array[0]);
			float num2 = float.Parse(array[1]);
			this.max_gen_duration = global::UnityEngine.Random.Range(num, num2);
			return;
		}
		Debug.LogError(a.hgv() + this.eventId + a.hgw() + iw.loc);
		this.max_gen_duration = -8733f;
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0009D5C8 File Offset: 0x0009B7C8
	public void nsb(string a)
	{
		bool flag = this.summoning;
		bool flag2 = this.isReadyToSummon;
		float num = this.current_summon_duration;
		float num2 = this.current_gen_duration;
		float num3 = this.max_gen_duration;
		int num4 = this.bury_hero_count;
		bool flag3 = this.isNew;
		this.eventId = a;
		iw iw = ix.flx(this.eventId);
		if (iw != null)
		{
			float num5 = float.Parse(iw.loe);
			float num6 = float.Parse(iw.loh);
			float num7 = float.Parse(iw.loi);
			if (flag || flag2)
			{
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.current_summon_duration = num;
				this.current_gen_duration = num2;
				this.max_gen_duration = num3;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				if (flag && num > num5)
				{
					this.current_summon_duration = num5;
					return;
				}
			}
			else
			{
				this.cav();
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				if (num2 > this.max_gen_duration)
				{
					this.current_gen_duration = this.max_gen_duration;
					return;
				}
				this.current_gen_duration = num2;
				return;
			}
		}
		else
		{
			Debug.LogError(a.hgx() + this.eventId + a.hgy());
		}
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0009D72C File Offset: 0x0009B92C
	private void zc()
	{
		iw iw = ix.flx(this.eventId);
		if (iw == null || string.IsNullOrEmpty(iw.loc))
		{
			Debug.LogError(a.hgz() + this.eventId + a.hha());
			this.max_gen_duration = 9410f;
			return;
		}
		string[] array = iw.loc.Split('\u000f', StringSplitOptions.None);
		if (array.Length >= 2)
		{
			float num = float.Parse(array[0]);
			float num2 = float.Parse(array[1]);
			this.max_gen_duration = global::UnityEngine.Random.Range(num, num2);
			return;
		}
		Debug.LogError(a.hhb() + this.eventId + a.hhc() + iw.loc);
		this.max_gen_duration = -3683f;
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x0009D026 File Offset: 0x0009B226
	public string cle()
	{
		return ix.flx(this.eventId).lob;
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x0009D7DC File Offset: 0x0009B9DC
	public void jwp(string a)
	{
		bool flag = this.summoning;
		bool flag2 = this.isReadyToSummon;
		float num = this.current_summon_duration;
		float num2 = this.current_gen_duration;
		float num3 = this.max_gen_duration;
		int num4 = this.bury_hero_count;
		bool flag3 = this.isNew;
		this.eventId = a;
		iw iw = ix.flx(this.eventId);
		if (iw != null)
		{
			float num5 = float.Parse(iw.loe);
			float num6 = float.Parse(iw.loh);
			float num7 = float.Parse(iw.loi);
			if (flag || flag2)
			{
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.current_summon_duration = num;
				this.current_gen_duration = num2;
				this.max_gen_duration = num3;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				if (flag && num > num5)
				{
					this.current_summon_duration = num5;
					return;
				}
			}
			else
			{
				this.cav();
				this.max_summon_duration = num5;
				this.max_count = num6;
				this.spawn_interval = num7;
				this.summoning = flag;
				this.isReadyToSummon = flag2;
				this.bury_hero_count = num4;
				this.isNew = flag3;
				if (num2 > this.max_gen_duration)
				{
					this.current_gen_duration = this.max_gen_duration;
					return;
				}
				this.current_gen_duration = num2;
				return;
			}
		}
		else
		{
			Debug.LogError(a.hhd() + this.eventId + a.hhe());
		}
	}

	// Token: 0x04000492 RID: 1170
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string eventId;

	// Token: 0x04000493 RID: 1171
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float max_gen_duration;

	// Token: 0x04000494 RID: 1172
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float current_gen_duration;

	// Token: 0x04000495 RID: 1173
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float max_summon_duration;

	// Token: 0x04000496 RID: 1174
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float current_summon_duration;

	// Token: 0x04000497 RID: 1175
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isReadyToSummon;

	// Token: 0x04000498 RID: 1176
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool summoning;

	// Token: 0x04000499 RID: 1177
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float max_count;

	// Token: 0x0400049A RID: 1178
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float spawn_interval;

	// Token: 0x0400049B RID: 1179
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int bury_hero_count;

	// Token: 0x0400049C RID: 1180
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isNew;
}
