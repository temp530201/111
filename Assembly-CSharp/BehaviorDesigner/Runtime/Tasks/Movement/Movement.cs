using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x0200049C RID: 1180
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public abstract class Movement : Action
	{
		// Token: 0x06004891 RID: 18577
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract bool SetDestination(Vector3 destination);

		// Token: 0x06004892 RID: 18578
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract void UpdateRotation(bool update);

		// Token: 0x06004893 RID: 18579
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract bool HasPath();

		// Token: 0x06004894 RID: 18580
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract Vector3 Velocity();

		// Token: 0x06004895 RID: 18581
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract bool HasArrived();

		// Token: 0x06004896 RID: 18582
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract void Stop();
	}
}
