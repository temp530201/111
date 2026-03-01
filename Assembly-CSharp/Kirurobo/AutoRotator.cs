using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Kirurobo
{
	// Token: 0x0200027C RID: 636
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class AutoRotator : MonoBehaviour
	{
		// Token: 0x06003545 RID: 13637 RVA: 0x00196EA4 File Offset: 0x001950A4
		private void jai()
		{
			Quaternion quaternion = Quaternion.Euler(-5117f, Time.time * this.angularVelocity, -3918f);
			base.transform.localRotation = this.lnp * quaternion;
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x00196EE4 File Offset: 0x001950E4
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			this.lnp = base.transform.localRotation;
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x00196EE4 File Offset: 0x001950E4
		private void mvh()
		{
			this.lnp = base.transform.localRotation;
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x00196EE4 File Offset: 0x001950E4
		private void dzz()
		{
			this.lnp = base.transform.localRotation;
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x00196EE4 File Offset: 0x001950E4
		private void njn()
		{
			this.lnp = base.transform.localRotation;
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x00196F18 File Offset: 0x00195118
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			Quaternion quaternion = Quaternion.Euler(0f, Time.time * this.angularVelocity, 0f);
			base.transform.localRotation = this.lnp * quaternion;
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x00196F58 File Offset: 0x00195158
		private void fdk()
		{
			Quaternion quaternion = Quaternion.Euler(7032f, Time.time * this.angularVelocity, 3509f);
			base.transform.localRotation = this.lnp * quaternion;
		}

		// Token: 0x04000F8B RID: 3979
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float angularVelocity = 90f;

		// Token: 0x04000F8C RID: 3980
		private Vector3 lno = Vector3.up;

		// Token: 0x04000F8D RID: 3981
		private Quaternion lnp;
	}
}
