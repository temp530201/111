using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200013B RID: 315
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TeamManager : MonoBehaviour
{
	// Token: 0x06001840 RID: 6208 RVA: 0x000CC688 File Offset: 0x000CA888
	public void ctd(GameObject a)
	{
		Team team = new Team();
		team.teamId = this.teamNum;
		team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
		team.teamLeaderGuid = a.GetComponent<HeroManager>().heroUnit.guid;
		a.GetComponent<HeroManager>().heroUnit.teamId = team.teamId;
		a.GetComponent<HeroManager>().heroUnit.isTeamLeader = true;
		this.teams.Add(team);
		this.teamNum++;
		Debug.Log(a.ktr() + team.teamId.ToString());
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x000CC734 File Offset: 0x000CA934
	public void msf(GameObject a, int b, bool c = true)
	{
		TeamManager.ef ef = new TeamManager.ef();
		ef.kiw = b;
		Team team = this.teams.Find(new Predicate<Team>(ef.csx));
		if (team != null)
		{
			team.hero_guids.Remove(a.GetComponent<HeroManager>().heroUnit.guid);
			Debug.Log(string.Concat(new string[]
			{
				a.kts(),
				a.name,
				a.ktt(),
				ef.kiw.ToString(),
				a.ktu(),
				team.hero_guids.Count.ToString()
			}));
			if (team.hero_guids.Count <= 1)
			{
				Debug.Log(a.ktv());
				this.cti(ef.kiw);
			}
			else if (team.teamLeaderGuid == a.GetComponent<HeroManager>().heroUnit.guid)
			{
				team.teamLeaderGuid = team.hero_guids[0];
				Debug.Log(a.ktw() + team.teamLeaderGuid);
				TownMng.kli.czk(team.teamLeaderGuid).heroUnit.isTeamLeader = true;
			}
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			a.GetComponent<HeroManager>().heroUnit.teamId = -1;
			if (c)
			{
				a.GetComponent<HeroManager>().bnj();
				return;
			}
		}
		else
		{
			Debug.Log(a.name + a.ktx() + ef.kiw.ToString() + a.kty());
		}
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000CC8B8 File Offset: 0x000CAAB8
	public void nys(GameObject a, int b)
	{
		TeamManager.ee ee = new TeamManager.ee();
		ee.kiv = b;
		if (a.GetComponent<HeroManager>().heroUnit.teamId != -1 && a.GetComponent<HeroManager>().heroUnit.teamId != ee.kiv)
		{
			this.ctf(a, a.GetComponent<HeroManager>().heroUnit.teamId, false);
		}
		Team team = this.teams.Find(new Predicate<Team>(ee.csw));
		if (team != null && !team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
			a.GetComponent<HeroManager>().heroUnit.teamId = ee.kiv;
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			return;
		}
		if (team != null && team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			Debug.Log(a.ktz());
			return;
		}
		Debug.LogError(a.kua());
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000CC9C8 File Offset: 0x000CABC8
	public void mgf(GameObject a, int b)
	{
		TeamManager.ee ee = new TeamManager.ee();
		ee.kiv = b;
		if (a.GetComponent<HeroManager>().heroUnit.teamId != -1 && a.GetComponent<HeroManager>().heroUnit.teamId != ee.kiv)
		{
			this.ctf(a, a.GetComponent<HeroManager>().heroUnit.teamId, false);
		}
		Team team = this.teams.Find(new Predicate<Team>(ee.csw));
		if (team != null && !team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
			a.GetComponent<HeroManager>().heroUnit.teamId = ee.kiv;
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			return;
		}
		if (team != null && team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			Debug.Log(a.kub());
			return;
		}
		Debug.LogError(a.kuc());
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x000CCAD8 File Offset: 0x000CACD8
	public bool nwk(string a, string b)
	{
		TeamManager.ed ed = new TeamManager.ed();
		ed.kir = a;
		ed.kis = b;
		foreach (Team team in this.teams)
		{
			IEnumerable<string> hero_guids = team.hero_guids;
			Func<string, bool> func;
			if ((func = ed.kit) == null)
			{
				func = (ed.kit = new Func<string, bool>(ed.csu));
			}
			bool flag = hero_guids.Any(func);
			IEnumerable<string> hero_guids2 = team.hero_guids;
			Func<string, bool> func2;
			if ((func2 = ed.kiu) == null)
			{
				func2 = (ed.kiu = new Func<string, bool>(ed.csv));
			}
			bool flag2 = hero_guids2.Any(func2);
			if (flag && flag2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x000CCBA0 File Offset: 0x000CADA0
	public Team cth(GameObject a)
	{
		TeamManager.eh eh = new TeamManager.eh();
		eh.kiy = a;
		return this.teams.Find(new Predicate<Team>(eh.csz));
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x000CCBE4 File Offset: 0x000CADE4
	public void cte(GameObject a, int b)
	{
		TeamManager.ee ee = new TeamManager.ee();
		ee.kiv = b;
		if (a.GetComponent<HeroManager>().heroUnit.teamId != -1 && a.GetComponent<HeroManager>().heroUnit.teamId != ee.kiv)
		{
			this.ctf(a, a.GetComponent<HeroManager>().heroUnit.teamId, false);
		}
		Team team = this.teams.Find(new Predicate<Team>(ee.csw));
		if (team != null && !team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
			a.GetComponent<HeroManager>().heroUnit.teamId = ee.kiv;
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			return;
		}
		if (team != null && team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			Debug.Log(a.kud());
			return;
		}
		Debug.LogError(a.kue());
	}

	// Token: 0x06001848 RID: 6216 RVA: 0x000CCCF4 File Offset: 0x000CAEF4
	public void fpw(int a)
	{
		TeamManager.ec ec = new TeamManager.ec();
		ec.kiq = a;
		Team team = this.teams.Find(new Predicate<Team>(ec.cst));
		if (team != null)
		{
			team.hero_guids.ForEach(new Action<string>(TeamManager.<>c.<>9.csr));
		}
	}

	// Token: 0x06001849 RID: 6217 RVA: 0x000CCD54 File Offset: 0x000CAF54
	public void ctm(int a)
	{
		TeamManager.ec ec = new TeamManager.ec();
		ec.kiq = a;
		Team team = this.teams.Find(new Predicate<Team>(ec.cst));
		if (team != null)
		{
			team.hero_guids.ForEach(new Action<string>(TeamManager.<>c.<>9.csr));
		}
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x000CCDB4 File Offset: 0x000CAFB4
	public void drp(int a)
	{
		TeamManager.ek ek = new TeamManager.ek();
		ek.kjb = a;
		Team team = this.teams.Find(new Predicate<Team>(ek.ctc));
		if (team != null)
		{
			Debug.Log(a.kuf() + ek.kjb.ToString() + a.kug());
			team.hero_guids.ForEach(new Action<string>(TeamManager.<>c.<>9.csp));
		}
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x000CCE34 File Offset: 0x000CB034
	public bool ctn(string a, string b)
	{
		TeamManager.ed ed = new TeamManager.ed();
		ed.kir = a;
		ed.kis = b;
		foreach (Team team in this.teams)
		{
			IEnumerable<string> hero_guids = team.hero_guids;
			Func<string, bool> func;
			if ((func = ed.kit) == null)
			{
				func = (ed.kit = new Func<string, bool>(ed.csu));
			}
			bool flag = hero_guids.Any(func);
			IEnumerable<string> hero_guids2 = team.hero_guids;
			Func<string, bool> func2;
			if ((func2 = ed.kiu) == null)
			{
				func2 = (ed.kiu = new Func<string, bool>(ed.csv));
			}
			bool flag2 = hero_guids2.Any(func2);
			if (flag && flag2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x000CCEFC File Offset: 0x000CB0FC
	public void hzh(GameObject a, int b)
	{
		TeamManager.ee ee = new TeamManager.ee();
		ee.kiv = b;
		if (a.GetComponent<HeroManager>().heroUnit.teamId != -1 && a.GetComponent<HeroManager>().heroUnit.teamId != ee.kiv)
		{
			this.ctf(a, a.GetComponent<HeroManager>().heroUnit.teamId, false);
		}
		Team team = this.teams.Find(new Predicate<Team>(ee.csw));
		if (team != null && !team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
			a.GetComponent<HeroManager>().heroUnit.teamId = ee.kiv;
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			return;
		}
		if (team != null && team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			Debug.Log(a.kuh());
			return;
		}
		Debug.LogError(a.kui());
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x000CD00C File Offset: 0x000CB20C
	public void cti(int a)
	{
		TeamManager.ei ei = new TeamManager.ei();
		ei.kiz = a;
		Team team = this.teams.Find(new Predicate<Team>(ei.cta));
		if (team != null)
		{
			this.teams.Remove(team);
			team.cto();
		}
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x000CD054 File Offset: 0x000CB254
	public void bjt(int a)
	{
		TeamManager.ei ei = new TeamManager.ei();
		ei.kiz = a;
		Team team = this.teams.Find(new Predicate<Team>(ei.cta));
		if (team != null)
		{
			this.teams.Remove(team);
			team.cto();
		}
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x000CD09C File Offset: 0x000CB29C
	public bool ijj(int a)
	{
		TeamManager.ej ej = new TeamManager.ej();
		ej.kja = a;
		Team team = this.teams.Find(new Predicate<Team>(ej.ctb));
		return team != null && team.hero_guids.Count <= 5;
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x000CD0E4 File Offset: 0x000CB2E4
	public void fn(GameObject a)
	{
		Team team = new Team();
		team.teamId = this.teamNum;
		team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
		team.teamLeaderGuid = a.GetComponent<HeroManager>().heroUnit.guid;
		a.GetComponent<HeroManager>().heroUnit.teamId = team.teamId;
		a.GetComponent<HeroManager>().heroUnit.isTeamLeader = true;
		this.teams.Add(team);
		this.teamNum++;
		Debug.Log(a.kuj() + team.teamId.ToString());
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x000CD190 File Offset: 0x000CB390
	public void dkr(GameObject a, int b)
	{
		TeamManager.ee ee = new TeamManager.ee();
		ee.kiv = b;
		if (a.GetComponent<HeroManager>().heroUnit.teamId != -1 && a.GetComponent<HeroManager>().heroUnit.teamId != ee.kiv)
		{
			this.ctf(a, a.GetComponent<HeroManager>().heroUnit.teamId, false);
		}
		Team team = this.teams.Find(new Predicate<Team>(ee.csw));
		if (team != null && !team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
			a.GetComponent<HeroManager>().heroUnit.teamId = ee.kiv;
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			return;
		}
		if (team != null && team.hero_guids.Contains(a.GetComponent<HeroManager>().heroUnit.guid))
		{
			Debug.Log(a.kuk());
			return;
		}
		Debug.LogError(a.kul());
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x000CD2A0 File Offset: 0x000CB4A0
	public void crn(GameObject a, int b, bool c = true)
	{
		TeamManager.ef ef = new TeamManager.ef();
		ef.kiw = b;
		Team team = this.teams.Find(new Predicate<Team>(ef.csx));
		if (team != null)
		{
			team.hero_guids.Remove(a.GetComponent<HeroManager>().heroUnit.guid);
			Debug.Log(string.Concat(new string[]
			{
				a.kum(),
				a.name,
				a.kun(),
				ef.kiw.ToString(),
				a.kuo(),
				team.hero_guids.Count.ToString()
			}));
			if (team.hero_guids.Count <= 1)
			{
				Debug.Log(a.kup());
				this.cti(ef.kiw);
			}
			else if (team.teamLeaderGuid == a.GetComponent<HeroManager>().heroUnit.guid)
			{
				team.teamLeaderGuid = team.hero_guids[0];
				Debug.Log(a.kuq() + team.teamLeaderGuid);
				TownMng.kli.czk(team.teamLeaderGuid).heroUnit.isTeamLeader = true;
			}
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			a.GetComponent<HeroManager>().heroUnit.teamId = -1;
			if (c)
			{
				a.GetComponent<HeroManager>().bnj();
				return;
			}
		}
		else
		{
			Debug.Log(a.name + a.kur() + ef.kiw.ToString() + a.kus());
		}
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x000CD424 File Offset: 0x000CB624
	public void hgf(GameObject a, int b, bool c = true)
	{
		TeamManager.ef ef = new TeamManager.ef();
		ef.kiw = b;
		Team team = this.teams.Find(new Predicate<Team>(ef.csx));
		if (team != null)
		{
			team.hero_guids.Remove(a.GetComponent<HeroManager>().heroUnit.guid);
			Debug.Log(string.Concat(new string[]
			{
				a.kut(),
				a.name,
				a.kuu(),
				ef.kiw.ToString(),
				a.kuv(),
				team.hero_guids.Count.ToString()
			}));
			if (team.hero_guids.Count <= 1)
			{
				Debug.Log(a.kuw());
				this.cti(ef.kiw);
			}
			else if (team.teamLeaderGuid == a.GetComponent<HeroManager>().heroUnit.guid)
			{
				team.teamLeaderGuid = team.hero_guids[0];
				Debug.Log(a.kux() + team.teamLeaderGuid);
				TownMng.kli.czk(team.teamLeaderGuid).heroUnit.isTeamLeader = true;
			}
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			a.GetComponent<HeroManager>().heroUnit.teamId = -1;
			if (c)
			{
				a.GetComponent<HeroManager>().bnj();
				return;
			}
		}
		else
		{
			Debug.Log(a.name + a.kuy() + ef.kiw.ToString() + a.kuz());
		}
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x000CD5A8 File Offset: 0x000CB7A8
	public void ctk(int a)
	{
		TeamManager.ek ek = new TeamManager.ek();
		ek.kjb = a;
		Team team = this.teams.Find(new Predicate<Team>(ek.ctc));
		if (team != null)
		{
			Debug.Log(a.kva() + ek.kjb.ToString() + a.kvb());
			team.hero_guids.ForEach(new Action<string>(TeamManager.<>c.<>9.csp));
		}
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x000CD628 File Offset: 0x000CB828
	public void ctl(int a)
	{
		TeamManager.eb eb = new TeamManager.eb();
		eb.kip = a;
		Team team = this.teams.Find(new Predicate<Team>(eb.css));
		if (team != null)
		{
			team.hero_guids.ForEach(new Action<string>(TeamManager.<>c.<>9.csq));
		}
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x000CD688 File Offset: 0x000CB888
	public Team mxk(int a)
	{
		TeamManager.eg eg = new TeamManager.eg();
		eg.kix = a;
		return this.teams.Find(new Predicate<Team>(eg.csy));
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x000CD6BC File Offset: 0x000CB8BC
	public void ctf(GameObject a, int b, bool c = true)
	{
		TeamManager.ef ef = new TeamManager.ef();
		ef.kiw = b;
		Team team = this.teams.Find(new Predicate<Team>(ef.csx));
		if (team != null)
		{
			team.hero_guids.Remove(a.GetComponent<HeroManager>().heroUnit.guid);
			Debug.Log(string.Concat(new string[]
			{
				a.fee(),
				a.name,
				a.kvc(),
				ef.kiw.ToString(),
				a.kvd(),
				team.hero_guids.Count.ToString()
			}));
			if (team.hero_guids.Count <= 1)
			{
				Debug.Log(a.kve());
				this.cti(ef.kiw);
			}
			else if (team.teamLeaderGuid == a.GetComponent<HeroManager>().heroUnit.guid)
			{
				team.teamLeaderGuid = team.hero_guids[0];
				Debug.Log(a.kvf() + team.teamLeaderGuid);
				TownMng.kli.czk(team.teamLeaderGuid).heroUnit.isTeamLeader = true;
			}
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			a.GetComponent<HeroManager>().heroUnit.teamId = -1;
			if (c)
			{
				a.GetComponent<HeroManager>().bnj();
				return;
			}
		}
		else
		{
			Debug.Log(a.name + a.kvg() + ef.kiw.ToString() + a.kvh());
		}
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x000CD840 File Offset: 0x000CBA40
	public Team ohg(int a)
	{
		TeamManager.eg eg = new TeamManager.eg();
		eg.kix = a;
		return this.teams.Find(new Predicate<Team>(eg.csy));
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x000CD874 File Offset: 0x000CBA74
	public void jtt(GameObject a)
	{
		Team team = new Team();
		team.teamId = this.teamNum;
		team.hero_guids.Add(a.GetComponent<HeroManager>().heroUnit.guid);
		team.teamLeaderGuid = a.GetComponent<HeroManager>().heroUnit.guid;
		a.GetComponent<HeroManager>().heroUnit.teamId = team.teamId;
		a.GetComponent<HeroManager>().heroUnit.isTeamLeader = true;
		this.teams.Add(team);
		this.teamNum++;
		Debug.Log(a.kvi() + team.teamId.ToString());
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x000CD920 File Offset: 0x000CBB20
	public void lol(int a)
	{
		TeamManager.ei ei = new TeamManager.ei();
		ei.kiz = a;
		Team team = this.teams.Find(new Predicate<Team>(ei.cta));
		if (team != null)
		{
			this.teams.Remove(team);
			team.cto();
		}
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x000CD968 File Offset: 0x000CBB68
	public void hev(int a)
	{
		TeamManager.ei ei = new TeamManager.ei();
		ei.kiz = a;
		Team team = this.teams.Find(new Predicate<Team>(ei.cta));
		if (team != null)
		{
			this.teams.Remove(team);
			team.cto();
		}
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x000CD9B0 File Offset: 0x000CBBB0
	public void zx(int a)
	{
		TeamManager.ei ei = new TeamManager.ei();
		ei.kiz = a;
		Team team = this.teams.Find(new Predicate<Team>(ei.cta));
		if (team != null)
		{
			this.teams.Remove(team);
			team.cto();
		}
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x000CD9F8 File Offset: 0x000CBBF8
	public Team lor(int a)
	{
		TeamManager.eg eg = new TeamManager.eg();
		eg.kix = a;
		return this.teams.Find(new Predicate<Team>(eg.csy));
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x000CDA2C File Offset: 0x000CBC2C
	public void izw(GameObject a, int b, bool c = true)
	{
		TeamManager.ef ef = new TeamManager.ef();
		ef.kiw = b;
		Team team = this.teams.Find(new Predicate<Team>(ef.csx));
		if (team != null)
		{
			team.hero_guids.Remove(a.GetComponent<HeroManager>().heroUnit.guid);
			Debug.Log(string.Concat(new string[]
			{
				a.kvj(),
				a.name,
				a.kvk(),
				ef.kiw.ToString(),
				a.kvl(),
				team.hero_guids.Count.ToString()
			}));
			if (team.hero_guids.Count <= 1)
			{
				Debug.Log(a.kvm());
				this.cti(ef.kiw);
			}
			else if (team.teamLeaderGuid == a.GetComponent<HeroManager>().heroUnit.guid)
			{
				team.teamLeaderGuid = team.hero_guids[0];
				Debug.Log(a.kvn() + team.teamLeaderGuid);
				TownMng.kli.czk(team.teamLeaderGuid).heroUnit.isTeamLeader = true;
			}
			a.GetComponent<HeroManager>().heroUnit.isTeamLeader = false;
			a.GetComponent<HeroManager>().heroUnit.teamId = -1;
			if (c)
			{
				a.GetComponent<HeroManager>().bnj();
				return;
			}
		}
		else
		{
			Debug.Log(a.name + a.kvo() + ef.kiw.ToString() + a.kvp());
		}
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x000CDBB0 File Offset: 0x000CBDB0
	public Team ctg(int a)
	{
		TeamManager.eg eg = new TeamManager.eg();
		eg.kix = a;
		return this.teams.Find(new Predicate<Team>(eg.csy));
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x000CDBE4 File Offset: 0x000CBDE4
	public bool ctj(int a)
	{
		TeamManager.ej ej = new TeamManager.ej();
		ej.kja = a;
		Team team = this.teams.Find(new Predicate<Team>(ej.ctb));
		return team != null && team.hero_guids.Count <= 5;
	}

	// Token: 0x04000740 RID: 1856
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<Team> teams = new List<Team>();

	// Token: 0x04000741 RID: 1857
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int teamNum;

	// Token: 0x0200013D RID: 317
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class eb
	{
		// Token: 0x0600186D RID: 6253 RVA: 0x000CDC74 File Offset: 0x000CBE74
		internal bool css(Team a)
		{
			return a.teamId == this.kip;
		}

		// Token: 0x04000746 RID: 1862
		public int kip;
	}

	// Token: 0x0200013E RID: 318
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ec
	{
		// Token: 0x0600186E RID: 6254 RVA: 0x000CDC84 File Offset: 0x000CBE84
		internal bool cst(Team a)
		{
			return a.teamId == this.kiq;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000CDC84 File Offset: 0x000CBE84
		internal bool eux(Team a)
		{
			return a.teamId == this.kiq;
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x000CDC84 File Offset: 0x000CBE84
		internal bool fyq(Team a)
		{
			return a.teamId == this.kiq;
		}

		// Token: 0x04000747 RID: 1863
		public int kiq;
	}

	// Token: 0x0200013F RID: 319
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ed
	{
		// Token: 0x06001873 RID: 6259 RVA: 0x000CDC94 File Offset: 0x000CBE94
		internal bool csu(string a)
		{
			return a == this.kir;
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x000CDCA2 File Offset: 0x000CBEA2
		internal bool csv(string a)
		{
			return a == this.kis;
		}

		// Token: 0x04000748 RID: 1864
		public string kir;

		// Token: 0x04000749 RID: 1865
		public string kis;

		// Token: 0x0400074A RID: 1866
		public Func<string, bool> kit;

		// Token: 0x0400074B RID: 1867
		public Func<string, bool> kiu;
	}

	// Token: 0x02000140 RID: 320
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ee
	{
		// Token: 0x06001875 RID: 6261 RVA: 0x000CDCB0 File Offset: 0x000CBEB0
		internal bool csw(Team a)
		{
			return a.teamId == this.kiv;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x000CDCB0 File Offset: 0x000CBEB0
		internal bool kdq(Team a)
		{
			return a.teamId == this.kiv;
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000CDCB0 File Offset: 0x000CBEB0
		internal bool cgv(Team a)
		{
			return a.teamId == this.kiv;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000CDCB0 File Offset: 0x000CBEB0
		internal bool hll(Team a)
		{
			return a.teamId == this.kiv;
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x000CDCB0 File Offset: 0x000CBEB0
		internal bool hmm(Team a)
		{
			return a.teamId == this.kiv;
		}

		// Token: 0x0400074C RID: 1868
		public int kiv;
	}

	// Token: 0x02000141 RID: 321
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ef
	{
		// Token: 0x0600187B RID: 6267 RVA: 0x000CDCC0 File Offset: 0x000CBEC0
		internal bool nhc(Team a)
		{
			return a.teamId == this.kiw;
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000CDCC0 File Offset: 0x000CBEC0
		internal bool csx(Team a)
		{
			return a.teamId == this.kiw;
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x000CDCC0 File Offset: 0x000CBEC0
		internal bool lcw(Team a)
		{
			return a.teamId == this.kiw;
		}

		// Token: 0x0400074D RID: 1869
		public int kiw;
	}

	// Token: 0x02000142 RID: 322
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class eg
	{
		// Token: 0x0600187F RID: 6271 RVA: 0x000CDCD0 File Offset: 0x000CBED0
		internal bool clb(Team a)
		{
			return a.teamId == this.kix;
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x000CDCD0 File Offset: 0x000CBED0
		internal bool hns(Team a)
		{
			return a.teamId == this.kix;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000CDCD0 File Offset: 0x000CBED0
		internal bool ouc(Team a)
		{
			return a.teamId == this.kix;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000CDCD0 File Offset: 0x000CBED0
		internal bool kvb(Team a)
		{
			return a.teamId == this.kix;
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x000CDCD0 File Offset: 0x000CBED0
		internal bool csy(Team a)
		{
			return a.teamId == this.kix;
		}

		// Token: 0x0400074E RID: 1870
		public int kix;
	}

	// Token: 0x02000143 RID: 323
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class eh
	{
		// Token: 0x06001885 RID: 6277 RVA: 0x000CDCE0 File Offset: 0x000CBEE0
		internal bool cxn(Team a)
		{
			return a.hero_guids.Contains(this.kiy.GetComponent<HeroManager>().heroUnit.guid);
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x000CDCE0 File Offset: 0x000CBEE0
		internal bool kih(Team a)
		{
			return a.hero_guids.Contains(this.kiy.GetComponent<HeroManager>().heroUnit.guid);
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x000CDCE0 File Offset: 0x000CBEE0
		internal bool csz(Team a)
		{
			return a.hero_guids.Contains(this.kiy.GetComponent<HeroManager>().heroUnit.guid);
		}

		// Token: 0x0400074F RID: 1871
		public GameObject kiy;
	}

	// Token: 0x02000144 RID: 324
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ei
	{
		// Token: 0x06001889 RID: 6281 RVA: 0x000CDD02 File Offset: 0x000CBF02
		internal bool cta(Team a)
		{
			return a.teamId == this.kiz;
		}

		// Token: 0x04000750 RID: 1872
		public int kiz;
	}

	// Token: 0x02000145 RID: 325
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ej
	{
		// Token: 0x0600188B RID: 6283 RVA: 0x000CDD12 File Offset: 0x000CBF12
		internal bool hmy(Team a)
		{
			return a.teamId == this.kja;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000CDD12 File Offset: 0x000CBF12
		internal bool ctb(Team a)
		{
			return a.teamId == this.kja;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000CDD12 File Offset: 0x000CBF12
		internal bool pf(Team a)
		{
			return a.teamId == this.kja;
		}

		// Token: 0x04000751 RID: 1873
		public int kja;
	}

	// Token: 0x02000146 RID: 326
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ek
	{
		// Token: 0x0600188F RID: 6287 RVA: 0x000CDD22 File Offset: 0x000CBF22
		internal bool ctc(Team a)
		{
			return a.teamId == this.kjb;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x000CDD22 File Offset: 0x000CBF22
		internal bool bem(Team a)
		{
			return a.teamId == this.kjb;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x000CDD22 File Offset: 0x000CBF22
		internal bool ogx(Team a)
		{
			return a.teamId == this.kjb;
		}

		// Token: 0x04000752 RID: 1874
		public int kjb;
	}
}
