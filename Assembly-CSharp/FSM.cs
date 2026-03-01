using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200006F RID: 111
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FSM : MonoBehaviour, fb
{
	// Token: 0x0600069A RID: 1690 RVA: 0x0004AE0C File Offset: 0x0004900C
	public void bfz()
	{
		this.heroManager = base.GetComponent<HeroManager>();
		this.brain = base.GetComponent<Brain>();
		this.states.Add(m.patrol, new o(this));
		this.states.Add(m.fight, new q(this));
		this.states.Add(m.fight_ready, new bi(this));
		this.states.Add(m.formation, new bk(this));
		this.states.Add(m.sleep, new u(this));
		this.states.Add(m.heal, new w(this));
		this.states.Add(m.levelup, new ba(this));
		this.states.Add(m.build, new bb(this));
		this.states.Add(m.grab, new bc(this));
		this.states.Add(m.follow, new bd(this));
		this.states.Add(m.child, new be(this));
		this.states.Add(m.ritual, new bf(this));
		this.states.Add(m.WaitToRegister, new bh(this));
		this.states.Add(m.fear, new bl(this));
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0004AF4C File Offset: 0x0004914C
	public void blu(m a)
	{
		if (!this.states.ContainsKey(a))
		{
			Debug.LogWarning(string.Format(a.dsi(), a));
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0004AFB0 File Offset: 0x000491B0
	public void gxz(m a)
	{
		if (!this.states.ContainsKey(a))
		{
			Debug.LogWarning(string.Format(a.dsj(), a));
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0004B011 File Offset: 0x00049211
	public void boa()
	{
		if (this.currentState != null)
		{
			this.currentState.bgi();
		}
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0004B03C File Offset: 0x0004923C
	public void gwk()
	{
		this.heroManager = base.GetComponent<HeroManager>();
		this.brain = base.GetComponent<Brain>();
		this.states.Add(m.patrol, new o(this));
		this.states.Add(m.fight, new q(this));
		this.states.Add((m)(-84), new bi(this));
		this.states.Add((m)57, new bk(this));
		this.states.Add(m.sleep, new u(this));
		this.states.Add(m.heal, new w(this));
		this.states.Add(m.levelup, new ba(this));
		this.states.Add(m.build, new bb(this));
		this.states.Add(m.grab, new bc(this));
		this.states.Add(m.follow, new bd(this));
		this.states.Add(m.child, new be(this));
		this.states.Add((m)26, new bf(this));
		this.states.Add((m)(-88), new bh(this));
		this.states.Add(m.heal, new bl(this));
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0004B17C File Offset: 0x0004937C
	public void bga(m a)
	{
		if (!this.states.ContainsKey(a))
		{
			Debug.LogWarning(string.Format(a.dsk(), a));
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0004B1E0 File Offset: 0x000493E0
	public void myx()
	{
		this.heroManager = base.GetComponent<HeroManager>();
		this.brain = base.GetComponent<Brain>();
		this.states.Add(m.patrol, new o(this));
		this.states.Add(m.fight, new q(this));
		this.states.Add((m)94, new bi(this));
		this.states.Add((m)26, new bk(this));
		this.states.Add(m.sleep, new u(this));
		this.states.Add(m.heal, new w(this));
		this.states.Add(m.levelup, new ba(this));
		this.states.Add(m.build, new bb(this));
		this.states.Add(m.grab, new bc(this));
		this.states.Add(m.follow, new bd(this));
		this.states.Add(m.child, new be(this));
		this.states.Add((m)(-10), new bf(this));
		this.states.Add((m)(-71), new bh(this));
		this.states.Add((m)47, new bl(this));
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x000178CF File Offset: 0x00015ACF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0004B320 File Offset: 0x00049520
	public void fgx(m a)
	{
		if (!this.states.ContainsKey(a))
		{
			Debug.LogWarning(string.Format(a.dsl(), a));
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x0004B384 File Offset: 0x00049584
	public void kbm()
	{
		this.heroManager = base.GetComponent<HeroManager>();
		this.brain = base.GetComponent<Brain>();
		this.states.Add(m.patrol, new o(this));
		this.states.Add(m.fight, new q(this));
		this.states.Add(m.ritual, new bi(this));
		this.states.Add((m)78, new bk(this));
		this.states.Add(m.sleep, new u(this));
		this.states.Add(m.heal, new w(this));
		this.states.Add(m.levelup, new ba(this));
		this.states.Add(m.build, new bb(this));
		this.states.Add(m.grab, new bc(this));
		this.states.Add(m.follow, new bd(this));
		this.states.Add(m.child, new be(this));
		this.states.Add((m)86, new bf(this));
		this.states.Add((m)(-6), new bh(this));
		this.states.Add((m)21, new bl(this));
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x000178CF File Offset: 0x00015ACF
	private void nop()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0004B4C4 File Offset: 0x000496C4
	public void msg(m a)
	{
		if (!this.states.ContainsKey(a))
		{
			Debug.LogWarning(string.Format(a.dsm(), a));
			return;
		}
		if (this.currentState != null)
		{
			this.currentState.bgs();
		}
		this.currentState = this.states[a];
		this.currentState.bgb();
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0004B011 File Offset: 0x00049211
	public void lmz()
	{
		if (this.currentState != null)
		{
			this.currentState.bgi();
		}
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0004B011 File Offset: 0x00049211
	public void bbs()
	{
		if (this.currentState != null)
		{
			this.currentState.bgi();
		}
	}

	// Token: 0x04000217 RID: 535
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Brain brain;

	// Token: 0x04000218 RID: 536
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroManager heroManager;

	// Token: 0x04000219 RID: 537
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bm currentState;

	// Token: 0x0400021A RID: 538
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dictionary<m, bm> states = new Dictionary<m, bm>();
}
