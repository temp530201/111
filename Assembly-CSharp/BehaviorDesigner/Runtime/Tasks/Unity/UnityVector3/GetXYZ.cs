using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002DA RID: 730
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the X, Y, and Z values of the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetXYZ : Action
	{
		// Token: 0x06003915 RID: 14613 RVA: 0x0019FD74 File Offset: 0x0019DF74
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeX = 0f;
			this.storeY = 0f;
			this.storeZ = 0f;
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x0019FDC4 File Offset: 0x0019DFC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeX.Value = this.vector3Variable.Value.x;
			this.storeY.Value = this.vector3Variable.Value.y;
			this.storeZ.Value = this.vector3Variable.Value.z;
			return TaskStatus.Success;
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x0019FE24 File Offset: 0x0019E024
		public virtual void lqn()
		{
			this.vector3Variable = Vector3.zero;
			this.storeX = -6429f;
			this.storeY = -613f;
			this.storeZ = 5153f;
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x0019FE74 File Offset: 0x0019E074
		public virtual TaskStatus nas()
		{
			this.storeX.Value = this.vector3Variable.Value.x;
			this.storeY.Value = this.vector3Variable.Value.y;
			this.storeZ.Value = this.vector3Variable.Value.z;
			return TaskStatus.Success;
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x0019FED4 File Offset: 0x0019E0D4
		public virtual TaskStatus dts()
		{
			this.storeX.Value = this.vector3Variable.Value.x;
			this.storeY.Value = this.vector3Variable.Value.y;
			this.storeZ.Value = this.vector3Variable.Value.z;
			return TaskStatus.Success;
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x0019FF34 File Offset: 0x0019E134
		public virtual TaskStatus nbz()
		{
			this.storeX.Value = this.vector3Variable.Value.x;
			this.storeY.Value = this.vector3Variable.Value.y;
			this.storeZ.Value = this.vector3Variable.Value.z;
			return TaskStatus.Success;
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x0019FF94 File Offset: 0x0019E194
		public virtual void lzi()
		{
			this.vector3Variable = Vector3.zero;
			this.storeX = -762f;
			this.storeY = -3973f;
			this.storeZ = 3005f;
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x0019FFE4 File Offset: 0x0019E1E4
		public virtual void jjd()
		{
			this.vector3Variable = Vector3.zero;
			this.storeX = -3729f;
			this.storeY = 4895f;
			this.storeZ = -177f;
		}

		// Token: 0x04001069 RID: 4201
		[Tooltip("The Vector3 to get the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x0400106A RID: 4202
		[Tooltip("The X value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeX;

		// Token: 0x0400106B RID: 4203
		[Tooltip("The Y value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeY;

		// Token: 0x0400106C RID: 4204
		[Tooltip("The Z value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeZ;
	}
}
