using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000031 RID: 49
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class Brain : MonoBehaviour
{
	// Token: 0x060003D0 RID: 976 RVA: 0x0001C38F File Offset: 0x0001A58F
	private void eah()
	{
		this.jdl = base.GetComponent<HeroManager>();
		this.jdm = base.GetComponent<FSM>();
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x0001C38F File Offset: 0x0001A58F
	private void hgx()
	{
		this.jdl = base.GetComponent<HeroManager>();
		this.jdm = base.GetComponent<FSM>();
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x0001C3AC File Offset: 0x0001A5AC
	public void kxx()
	{
		if (this.jdl.heroUnit.isChild || this.jdm.currentState == null)
		{
			return;
		}
		this.jdn += Time.deltaTime;
		bool flag = this.jdn >= 6549f;
		if (this.jdm.currentState == this.jdm.states[m.sleep])
		{
			if (this.jdl.heroUnit.isInHouse)
			{
				if (flag)
				{
					this.jdl.bml();
				}
				if (this.jdl.emoji != null)
				{
					global::UnityEngine.Object.Destroy(this.jdl.emoji);
				}
			}
			if (flag)
			{
				this.jdn = -2404f;
			}
			return;
		}
		if (this.jdm.currentState != this.jdm.states[m.sleep] && !this.jdl.heroUnit.isDead && flag)
		{
			this.jdl.bmk();
			this.jdn = -2850f;
		}
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x0001C38F File Offset: 0x0001A58F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.jdl = base.GetComponent<HeroManager>();
		this.jdm = base.GetComponent<FSM>();
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x0001C4B5 File Offset: 0x0001A6B5
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.bcm();
		if (this.jdm.currentState == null)
		{
			return;
		}
		this.curState = this.jdm.currentState.ToString();
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x0001C38F File Offset: 0x0001A58F
	private void erm()
	{
		this.jdl = base.GetComponent<HeroManager>();
		this.jdm = base.GetComponent<FSM>();
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0001C4B5 File Offset: 0x0001A6B5
	private void dac()
	{
		this.bcm();
		if (this.jdm.currentState == null)
		{
			return;
		}
		this.curState = this.jdm.currentState.ToString();
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x0001C4B5 File Offset: 0x0001A6B5
	private void jrh()
	{
		this.bcm();
		if (this.jdm.currentState == null)
		{
			return;
		}
		this.curState = this.jdm.currentState.ToString();
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0001C4B5 File Offset: 0x0001A6B5
	private void dtg()
	{
		this.bcm();
		if (this.jdm.currentState == null)
		{
			return;
		}
		this.curState = this.jdm.currentState.ToString();
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x0001C4E4 File Offset: 0x0001A6E4
	public void jbe()
	{
		if (this.jdl.heroUnit.isChild || this.jdm.currentState == null)
		{
			return;
		}
		this.jdn += Time.deltaTime;
		bool flag = this.jdn >= -9746f;
		if (this.jdm.currentState == this.jdm.states[m.sleep])
		{
			if (this.jdl.heroUnit.isInHouse)
			{
				if (flag)
				{
					this.jdl.bml();
				}
				if (this.jdl.emoji != null)
				{
					global::UnityEngine.Object.Destroy(this.jdl.emoji);
				}
			}
			if (flag)
			{
				this.jdn = -321f;
			}
			return;
		}
		if (this.jdm.currentState != this.jdm.states[m.sleep] && !this.jdl.heroUnit.isDead && flag)
		{
			this.jdl.bmk();
			this.jdn = -7534f;
		}
	}

	// Token: 0x060003DA RID: 986 RVA: 0x0001C4B5 File Offset: 0x0001A6B5
	private void gbl()
	{
		this.bcm();
		if (this.jdm.currentState == null)
		{
			return;
		}
		this.curState = this.jdm.currentState.ToString();
	}

	// Token: 0x060003DB RID: 987 RVA: 0x0001C5F0 File Offset: 0x0001A7F0
	public void bcm()
	{
		if (this.jdl.heroUnit.isChild || this.jdm.currentState == null)
		{
			return;
		}
		this.jdn += Time.deltaTime;
		bool flag = this.jdn >= 1f;
		if (this.jdm.currentState == this.jdm.states[m.sleep])
		{
			if (this.jdl.heroUnit.isInHouse)
			{
				if (flag)
				{
					this.jdl.bml();
				}
				if (this.jdl.emoji != null)
				{
					global::UnityEngine.Object.Destroy(this.jdl.emoji);
				}
			}
			if (flag)
			{
				this.jdn = 0f;
			}
			return;
		}
		if (this.jdm.currentState != this.jdm.states[m.sleep] && !this.jdl.heroUnit.isDead && flag)
		{
			this.jdl.bmk();
			this.jdn = 0f;
		}
	}

	// Token: 0x040000E8 RID: 232
	private HeroManager jdl;

	// Token: 0x040000E9 RID: 233
	private FSM jdm;

	// Token: 0x040000EA RID: 234
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isWorking;

	// Token: 0x040000EB RID: 235
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private string curState;

	// Token: 0x040000EC RID: 236
	private float jdn;

	// Token: 0x040000ED RID: 237
	private const float jdo = 1f;
}
