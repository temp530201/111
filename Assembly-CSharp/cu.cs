using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B8 RID: 184
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
internal interface cu
{
	// Token: 0x06000DB5 RID: 3509
	void xw(float a);

	// Token: 0x06000DB6 RID: 3510
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	void PlaceBuilding(Vector3 position);

	// Token: 0x06000DB7 RID: 3511
	void xx(Vector3 a);

	// Token: 0x06000DB8 RID: 3512
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	void RecycleBuilding();

	// Token: 0x06000DB9 RID: 3513
	dk xy();

	// Token: 0x06000DBA RID: 3514
	void xz();

	// Token: 0x06000DBB RID: 3515
	void ya();

	// Token: 0x06000DBC RID: 3516
	void yb();
}
