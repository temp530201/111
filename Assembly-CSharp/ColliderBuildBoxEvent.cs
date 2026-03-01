using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B4 RID: 180
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ColliderBuildBoxEvent : MonoBehaviour
{
	// Token: 0x06000D0D RID: 3341 RVA: 0x000894C4 File Offset: 0x000876C4
	[CompilerGenerated]
	public void gxr(Action value)
	{
		Action action = this.OnBuildBoxTriggerEnterAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerEnterAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x06000D0E RID: 3342 RVA: 0x000894FC File Offset: 0x000876FC
	// (remove) Token: 0x06000D1E RID: 3358 RVA: 0x000897C4 File Offset: 0x000879C4
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnBuildBoxTriggerExitAction;

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x06000D1F RID: 3359 RVA: 0x000897FC File Offset: 0x000879FC
	// (remove) Token: 0x06000D0F RID: 3343 RVA: 0x00089534 File Offset: 0x00087734
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnBuildBoxTriggerEnterAction;

	// Token: 0x06000D10 RID: 3344 RVA: 0x00089569 File Offset: 0x00087769
	public void civ(bool a)
	{
		if (this.jyj != a)
		{
			this.jyj = a;
			if (this.jyj)
			{
				Action onBuildBoxTriggerEnterAction = this.OnBuildBoxTriggerEnterAction;
				if (onBuildBoxTriggerEnterAction == null)
				{
					return;
				}
				onBuildBoxTriggerEnterAction();
				return;
			}
			else
			{
				Action onBuildBoxTriggerExitAction = this.OnBuildBoxTriggerExitAction;
				if (onBuildBoxTriggerExitAction == null)
				{
					return;
				}
				onBuildBoxTriggerExitAction();
			}
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x06000D11 RID: 3345 RVA: 0x000895A4 File Offset: 0x000877A4
	// (set) Token: 0x06000D12 RID: 3346 RVA: 0x00089569 File Offset: 0x00087769
	public bool nrq
	{
		get
		{
			return this.jyj;
		}
		set
		{
			if (this.jyj != value)
			{
				this.jyj = value;
				if (this.jyj)
				{
					Action onBuildBoxTriggerEnterAction = this.OnBuildBoxTriggerEnterAction;
					if (onBuildBoxTriggerEnterAction == null)
					{
						return;
					}
					onBuildBoxTriggerEnterAction();
					return;
				}
				else
				{
					Action onBuildBoxTriggerExitAction = this.OnBuildBoxTriggerExitAction;
					if (onBuildBoxTriggerExitAction == null)
					{
						return;
					}
					onBuildBoxTriggerExitAction();
				}
			}
		}
	}

	// Token: 0x06000D13 RID: 3347 RVA: 0x00089569 File Offset: 0x00087769
	public void now(bool a)
	{
		if (this.jyj != a)
		{
			this.jyj = a;
			if (this.jyj)
			{
				Action onBuildBoxTriggerEnterAction = this.OnBuildBoxTriggerEnterAction;
				if (onBuildBoxTriggerEnterAction == null)
				{
					return;
				}
				onBuildBoxTriggerEnterAction();
				return;
			}
			else
			{
				Action onBuildBoxTriggerExitAction = this.OnBuildBoxTriggerExitAction;
				if (onBuildBoxTriggerExitAction == null)
				{
					return;
				}
				onBuildBoxTriggerExitAction();
			}
		}
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x000895AC File Offset: 0x000877AC
	[CompilerGenerated]
	public void efg(Action value)
	{
		Action action = this.OnBuildBoxTriggerExitAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerExitAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x000895F4 File Offset: 0x000877F4
	public void evi(Collider other)
	{
		if ((other.gameObject.tag == a.fwe() || other.gameObject.tag == a.fwf()) && other.transform.parent.gameObject != BuildController.Instance.currentBuilding)
		{
			this.buildBoxColliders.Remove(other.gameObject);
			this.nrq = false;
		}
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0008966C File Offset: 0x0008786C
	[CompilerGenerated]
	public void nex(Action value)
	{
		Action action = this.OnBuildBoxTriggerExitAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerExitAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x00089569 File Offset: 0x00087769
	public void xq(bool a)
	{
		if (this.jyj != a)
		{
			this.jyj = a;
			if (this.jyj)
			{
				Action onBuildBoxTriggerEnterAction = this.OnBuildBoxTriggerEnterAction;
				if (onBuildBoxTriggerEnterAction == null)
				{
					return;
				}
				onBuildBoxTriggerEnterAction();
				return;
			}
			else
			{
				Action onBuildBoxTriggerExitAction = this.OnBuildBoxTriggerExitAction;
				if (onBuildBoxTriggerExitAction == null)
				{
					return;
				}
				onBuildBoxTriggerExitAction();
			}
		}
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x00089569 File Offset: 0x00087769
	public void iso(bool a)
	{
		if (this.jyj != a)
		{
			this.jyj = a;
			if (this.jyj)
			{
				Action onBuildBoxTriggerEnterAction = this.OnBuildBoxTriggerEnterAction;
				if (onBuildBoxTriggerEnterAction == null)
				{
					return;
				}
				onBuildBoxTriggerEnterAction();
				return;
			}
			else
			{
				Action onBuildBoxTriggerExitAction = this.OnBuildBoxTriggerExitAction;
				if (onBuildBoxTriggerExitAction == null)
				{
					return;
				}
				onBuildBoxTriggerExitAction();
			}
		}
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x000896A4 File Offset: 0x000878A4
	[CompilerGenerated]
	public void y(Action value)
	{
		Action action = this.OnBuildBoxTriggerEnterAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerEnterAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x000896DC File Offset: 0x000878DC
	[CompilerGenerated]
	public void bsh(Action value)
	{
		Action action = this.OnBuildBoxTriggerEnterAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerEnterAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x00089714 File Offset: 0x00087914
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnTriggerExit(Collider other)
	{
		if ((other.gameObject.tag == a.fwg() || other.gameObject.tag == a.fwh()) && other.transform.parent.gameObject != BuildController.Instance.currentBuilding)
		{
			this.buildBoxColliders.Remove(other.gameObject);
			this.nrq = false;
		}
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x0008978C File Offset: 0x0008798C
	[CompilerGenerated]
	public void ewl(Action value)
	{
		Action action = this.OnBuildBoxTriggerEnterAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerEnterAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x00089834 File Offset: 0x00087A34
	[CompilerGenerated]
	public void eji(Action value)
	{
		Action action = this.OnBuildBoxTriggerExitAction;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnBuildBoxTriggerExitAction, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x0008986C File Offset: 0x00087A6C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnTriggerEnter(Collider other)
	{
		if ((other.gameObject.tag == a.fwg() || other.gameObject.tag == a.fwh()) && other.transform.parent.gameObject != BuildController.Instance.currentBuilding)
		{
			this.buildBoxColliders.Add(other.gameObject);
			this.nrq = true;
		}
	}

	// Token: 0x04000424 RID: 1060
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> buildBoxColliders = new List<GameObject>();

	// Token: 0x04000425 RID: 1061
	private bool jyj;
}
