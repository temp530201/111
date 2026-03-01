using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000D3 RID: 211
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FXLaser : MonoBehaviour
{
	// Token: 0x060010BE RID: 4286 RVA: 0x0009D940 File Offset: 0x0009BB40
	private void flt()
	{
		this.line_fx.GetComponent<LineRenderer>().SetPosition(0, this.laser_start_point_fx.transform.position);
		this.line_fx.GetComponent<LineRenderer>().SetPosition(1, this.laser_start_point_fx.transform.position);
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x0009D990 File Offset: 0x0009BB90
	private void lbc()
	{
		this.line_fx.GetComponent<LineRenderer>().SetPosition(0, this.laser_start_point_fx.transform.position);
		this.line_fx.GetComponent<LineRenderer>().SetPosition(1, this.laser_start_point_fx.transform.position);
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x0009D9E0 File Offset: 0x0009BBE0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.laser_start_point_fx.activeSelf)
		{
			this.line_fx.GetComponent<LineRenderer>().SetPosition(0, new Vector3(this.laser_start_point_fx.transform.position.x, this.laser_start_point_fx.transform.position.y, this.line_fx.transform.position.z));
			this.line_fx.GetComponent<LineRenderer>().SetPosition(1, new Vector3(this.weaponCol.transform.position.x, this.weaponCol.transform.position.y, this.line_fx.transform.position.z));
		}
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x0009DAA8 File Offset: 0x0009BCA8
	private void ezk()
	{
		this.line_fx.GetComponent<LineRenderer>().SetPosition(0, this.laser_start_point_fx.transform.position);
		this.line_fx.GetComponent<LineRenderer>().SetPosition(1, this.laser_start_point_fx.transform.position);
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0009DAF8 File Offset: 0x0009BCF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		this.line_fx.GetComponent<LineRenderer>().SetPosition(0, this.laser_start_point_fx.transform.position);
		this.line_fx.GetComponent<LineRenderer>().SetPosition(1, this.laser_start_point_fx.transform.position);
	}

	// Token: 0x0400049D RID: 1181
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject laser_start_point_fx;

	// Token: 0x0400049E RID: 1182
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject line_fx;

	// Token: 0x0400049F RID: 1183
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject weaponCol;
}
