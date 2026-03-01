using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200014B RID: 331
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TimerA : MonoBehaviour
{
	// Token: 0x060018D6 RID: 6358 RVA: 0x000CEB91 File Offset: 0x000CCD91
	[CompilerGenerated]
	private void cug()
	{
		base.GetComponent<TextMeshProUGUI>().text = a.kwo();
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x000CEBA4 File Offset: 0x000CCDA4
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void StartTimer(float gamehour)
	{
		this.kjm = GameTime.cib(GameTime.chw(gamehour));
		Debug.Log(a.kwp() + GameTime.chw(gamehour).ToString() + a.kwq());
		base.GetComponent<TextMeshProUGUI>().text = a.kwr() + this.kjm.kjk.ToString() + a.kws();
		this.kjm.cud();
		this.kjm.OnCountdownFinished += this.cug;
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x000CEC34 File Offset: 0x000CCE34
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
		if (this.kjm != null && this.kjm.kjj > 0f)
		{
			base.GetComponent<TextMeshProUGUI>().text = a.kwr() + this.kjm.kjk.ToString() + a.kws();
		}
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x000CEC88 File Offset: 0x000CCE88
	private void lrr()
	{
		if (this.kjm != null && this.kjm.kjj > 6973f)
		{
			base.GetComponent<TextMeshProUGUI>().text = a.kwt() + this.kjm.kjk.ToString() + a.kwu();
		}
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x000CECDC File Offset: 0x000CCEDC
	public void kgp(float gamehour)
	{
		this.kjm = GameTime.cib(GameTime.chw(gamehour));
		Debug.Log(a.kwv() + GameTime.chw(gamehour).ToString() + a.kww());
		base.GetComponent<TextMeshProUGUI>().text = a.kwx() + this.kjm.kjk.ToString() + a.kwy();
		this.kjm.cud();
		this.kjm.OnCountdownFinished += this.cug;
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x000CED6C File Offset: 0x000CCF6C
	public void deg(float gamehour)
	{
		this.kjm = GameTime.cib(GameTime.chw(gamehour));
		Debug.Log(a.kwz() + GameTime.chw(gamehour).ToString() + a.kxa());
		base.GetComponent<TextMeshProUGUI>().text = a.kxb() + this.kjm.kjk.ToString() + a.kxc();
		this.kjm.cud();
		this.kjm.OnCountdownFinished += this.cug;
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x000CEDFB File Offset: 0x000CCFFB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.GetComponent<TextMeshProUGUI>().text = a.kwr();
	}

	// Token: 0x04000765 RID: 1893
	private em kjm;
}
