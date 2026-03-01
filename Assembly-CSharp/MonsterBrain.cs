using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200016C RID: 364
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterBrain : MonoBehaviour
{
	// Token: 0x06001CBB RID: 7355 RVA: 0x000ECA7A File Offset: 0x000EAC7A
	private void cup()
	{
		this.ddz();
		this.curState = this.kmx.currentState.ToString();
	}

	// Token: 0x06001CBC RID: 7356 RVA: 0x000ECA7A File Offset: 0x000EAC7A
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.ddz();
		this.curState = this.kmx.currentState.ToString();
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x000ECA7A File Offset: 0x000EAC7A
	private void jav()
	{
		this.ddz();
		this.curState = this.kmx.currentState.ToString();
	}

	// Token: 0x06001CBE RID: 7358 RVA: 0x000ECA98 File Offset: 0x000EAC98
	public void ddz()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			this.kmx.bhy(bn.grab);
		}
	}

	// Token: 0x06001CBF RID: 7359 RVA: 0x000ECAB3 File Offset: 0x000EACB3
	private void bfq()
	{
		this.kmw = base.GetComponent<MonsterManager>();
		this.kmx = base.GetComponent<MonsterFSM>();
	}

	// Token: 0x06001CC0 RID: 7360 RVA: 0x000ECAB3 File Offset: 0x000EACB3
	private void gjq()
	{
		this.kmw = base.GetComponent<MonsterManager>();
		this.kmx = base.GetComponent<MonsterFSM>();
	}

	// Token: 0x06001CC1 RID: 7361 RVA: 0x000ECAB3 File Offset: 0x000EACB3
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.kmw = base.GetComponent<MonsterManager>();
		this.kmx = base.GetComponent<MonsterFSM>();
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x000ECA7A File Offset: 0x000EAC7A
	private void bjn()
	{
		this.ddz();
		this.curState = this.kmx.currentState.ToString();
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x000ECA98 File Offset: 0x000EAC98
	public void fuo()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			this.kmx.bhy(bn.grab);
		}
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x000ECA7A File Offset: 0x000EAC7A
	private void kgo()
	{
		this.ddz();
		this.curState = this.kmx.currentState.ToString();
	}

	// Token: 0x04000865 RID: 2149
	private MonsterManager kmw;

	// Token: 0x04000866 RID: 2150
	private MonsterFSM kmx;

	// Token: 0x04000867 RID: 2151
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isWorking;

	// Token: 0x04000868 RID: 2152
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private string curState;
}
