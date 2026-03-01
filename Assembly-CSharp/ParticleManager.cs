using System;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000012 RID: 18
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ParticleManager : MonoBehaviour
{
	// Token: 0x0600006D RID: 109 RVA: 0x00005B60 File Offset: 0x00003D60
	private void ekk()
	{
		if (this.ps == null)
		{
			this.ps = base.GetComponent<ParticleSystem>();
		}
		this.ps.main.stopAction = ParticleSystemStopAction.Callback;
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000070 RID: 112 RVA: 0x00005C0C File Offset: 0x00003E0C
	// (remove) Token: 0x0600006E RID: 110 RVA: 0x00005B9C File Offset: 0x00003D9C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnParticleStopped;

	// Token: 0x0600006F RID: 111 RVA: 0x00005BD4 File Offset: 0x00003DD4
	[CompilerGenerated]
	public void jjs(Action value)
	{
		Action action = this.OnParticleStopped;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnParticleStopped, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00005C41 File Offset: 0x00003E41
	private void fkq()
	{
		Debug.Log(a.fy());
		Action onParticleStopped = this.OnParticleStopped;
		if (onParticleStopped == null)
		{
			return;
		}
		onParticleStopped();
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00005C60 File Offset: 0x00003E60
	[CompilerGenerated]
	public void jba(Action value)
	{
		Action action = this.OnParticleStopped;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnParticleStopped, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00005C98 File Offset: 0x00003E98
	[CompilerGenerated]
	public void igz(Action value)
	{
		Action action = this.OnParticleStopped;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnParticleStopped, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00005CD0 File Offset: 0x00003ED0
	[CompilerGenerated]
	public void zu(Action value)
	{
		Action action = this.OnParticleStopped;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnParticleStopped, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00005D05 File Offset: 0x00003F05
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnParticleSystemStopped()
	{
		Debug.Log(a.fz());
		Action onParticleStopped = this.OnParticleStopped;
		if (onParticleStopped == null)
		{
			return;
		}
		onParticleStopped();
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00005D21 File Offset: 0x00003F21
	private void isg()
	{
		Debug.Log(a.ga());
		Action onParticleStopped = this.OnParticleStopped;
		if (onParticleStopped == null)
		{
			return;
		}
		onParticleStopped();
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00005D40 File Offset: 0x00003F40
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.ps == null)
		{
			this.ps = base.GetComponent<ParticleSystem>();
		}
		this.ps.main.stopAction = ParticleSystemStopAction.Callback;
	}

	// Token: 0x04000036 RID: 54
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ParticleSystem ps;
}
