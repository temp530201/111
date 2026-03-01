using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000082 RID: 130
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterFSM : MonoBehaviour, fb
{
	// Token: 0x060007D8 RID: 2008 RVA: 0x000178CF File Offset: 0x00015ACF
	private void ul()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x0005EB06 File Offset: 0x0005CD06
	public void bbs()
	{
		if (this.currentState == null)
		{
			return;
		}
		this.currentState.bgi();
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x000178CF File Offset: 0x00015ACF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x0005EB1C File Offset: 0x0005CD1C
	private void bru()
	{
		this.monsterManager = base.GetComponent<MonsterManager>();
		this.brain = base.GetComponent<MonsterBrain>();
		this.states.Add(bn.patrol, new bp(this));
		this.states.Add(bn.fight, new bs(this));
		this.states.Add(bn.sleep, new bt(this));
		this.states.Add(bn.heal, new bu(this));
		this.states.Add(bn.grab, new bv(this));
		this.states.Add(bn.escape, new bw(this));
		this.states.Add(bn.fear, new bx(this));
		this.bhy(bn.patrol);
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x0005EBE0 File Offset: 0x0005CDE0
	public void bhy(bn a)
	{
		if (!this.states.ContainsKey(a))
		{
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x0005EC40 File Offset: 0x0005CE40
	public void ive(bn a)
	{
		if (!this.states.ContainsKey(a))
		{
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x000178CF File Offset: 0x00015ACF
	private void cxs()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x0005EC8C File Offset: 0x0005CE8C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.monsterManager = base.GetComponent<MonsterManager>();
		this.brain = base.GetComponent<MonsterBrain>();
		this.states.Add(bn.patrol, new bp(this));
		this.states.Add(bn.fight, new bs(this));
		this.states.Add(bn.sleep, new bt(this));
		this.states.Add(bn.heal, new bu(this));
		this.states.Add(bn.grab, new bv(this));
		this.states.Add(bn.escape, new bw(this));
		this.states.Add(bn.fear, new bx(this));
		this.bhy(bn.patrol);
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x0005EB06 File Offset: 0x0005CD06
	public void opt()
	{
		if (this.currentState == null)
		{
			return;
		}
		this.currentState.bgi();
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x000178CF File Offset: 0x00015ACF
	private void ofc()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x040002A7 RID: 679
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MonsterBrain brain;

	// Token: 0x040002A8 RID: 680
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MonsterManager monsterManager;

	// Token: 0x040002A9 RID: 681
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bm currentState;

	// Token: 0x040002AA RID: 682
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dictionary<bn, bm> states = new Dictionary<bn, bm>();
}
