using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000147 RID: 327
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class Team
{
	// Token: 0x06001893 RID: 6291 RVA: 0x000CDD34 File Offset: 0x000CBF34
	public GameObject ctq()
	{
		HeroManager heroManager = TownMng.kli.czk(this.teamLeaderGuid);
		if (heroManager == null)
		{
			Debug.LogWarning(string.Format(a.kvq(), this.teamId, this.teamLeaderGuid));
			return null;
		}
		return heroManager.gameObject;
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x000CDD83 File Offset: 0x000CBF83
	public int ixo(string a)
	{
		return this.hero_guids.IndexOf(a);
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000CDD94 File Offset: 0x000CBF94
	public void cto()
	{
		this.isDisused = true;
		foreach (string text in this.hero_guids)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.fee(),
				text,
				a.kvc(),
				this.teamId.ToString(),
				a.kvd(),
				this.hero_guids.Count.ToString()
			}));
			HeroManager heroManager = TownMng.kli.czk(text);
			heroManager.heroUnit.isTeamLeader = false;
			heroManager.heroUnit.teamId = -1;
			heroManager.bnj();
		}
		Debug.Log(this.teamId.ToString() + a.kvr());
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x000CDE80 File Offset: 0x000CC080
	public void ivu()
	{
		this.isDisused = true;
		foreach (string text in this.hero_guids)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.kvs(),
				text,
				a.kvt(),
				this.teamId.ToString(),
				a.kvu(),
				this.hero_guids.Count.ToString()
			}));
			HeroManager heroManager = TownMng.kli.czk(text);
			heroManager.heroUnit.isTeamLeader = false;
			heroManager.heroUnit.teamId = -1;
			heroManager.bnj();
		}
		Debug.Log(this.teamId.ToString() + a.kvv());
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x000CDF6C File Offset: 0x000CC16C
	public GameObject bae()
	{
		HeroManager heroManager = TownMng.kli.czk(this.teamLeaderGuid);
		if (heroManager == null)
		{
			Debug.LogWarning(string.Format(a.kvw(), this.teamId, this.teamLeaderGuid));
			return null;
		}
		return heroManager.gameObject;
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x000CDFBC File Offset: 0x000CC1BC
	public GameObject bfa()
	{
		HeroManager heroManager = TownMng.kli.czk(this.teamLeaderGuid);
		if (heroManager == null)
		{
			Debug.LogWarning(string.Format(a.kvx(), this.teamId, this.teamLeaderGuid));
			return null;
		}
		return heroManager.gameObject;
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x000CDD83 File Offset: 0x000CBF83
	public int ctp(string a)
	{
		return this.hero_guids.IndexOf(a);
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x000CE00C File Offset: 0x000CC20C
	public GameObject cig()
	{
		HeroManager heroManager = TownMng.kli.czk(this.teamLeaderGuid);
		if (heroManager == null)
		{
			Debug.LogWarning(string.Format(a.kvy(), this.teamId, this.teamLeaderGuid));
			return null;
		}
		return heroManager.gameObject;
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x000CDD83 File Offset: 0x000CBF83
	public int loq(string a)
	{
		return this.hero_guids.IndexOf(a);
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x000CE05C File Offset: 0x000CC25C
	public void nst()
	{
		this.isDisused = true;
		foreach (string text in this.hero_guids)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.kvz(),
				text,
				a.kwa(),
				this.teamId.ToString(),
				a.kwb(),
				this.hero_guids.Count.ToString()
			}));
			HeroManager heroManager = TownMng.kli.czk(text);
			heroManager.heroUnit.isTeamLeader = false;
			heroManager.heroUnit.teamId = -1;
			heroManager.bnj();
		}
		Debug.Log(this.teamId.ToString() + a.kwc());
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x000CE168 File Offset: 0x000CC368
	public GameObject kps()
	{
		HeroManager heroManager = TownMng.kli.czk(this.teamLeaderGuid);
		if (heroManager == null)
		{
			Debug.LogWarning(string.Format(a.kwd(), this.teamId, this.teamLeaderGuid));
			return null;
		}
		return heroManager.gameObject;
	}

	// Token: 0x04000753 RID: 1875
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<string> hero_guids = new List<string>();

	// Token: 0x04000754 RID: 1876
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string teamLeaderGuid = a.s();

	// Token: 0x04000755 RID: 1877
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int teamId;

	// Token: 0x04000756 RID: 1878
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isDisused;
}
