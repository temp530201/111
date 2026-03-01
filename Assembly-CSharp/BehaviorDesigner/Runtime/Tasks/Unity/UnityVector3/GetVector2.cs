using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D9 RID: 729
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the Vector2 value of the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetVector2 : Action
	{
		// Token: 0x0600390D RID: 14605 RVA: 0x0019FD31 File Offset: 0x0019DF31
		public virtual TaskStatus iqk()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x0019FD31 File Offset: 0x0019DF31
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x0019FD31 File Offset: 0x0019DF31
		public virtual TaskStatus fgt()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x0019FD31 File Offset: 0x0019DF31
		public virtual TaskStatus bmf()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x0019FD4F File Offset: 0x0019DF4F
		public virtual void euv()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x0019FD4F File Offset: 0x0019DF4F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x0019FD31 File Offset: 0x0019DF31
		public virtual TaskStatus jjp()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001067 RID: 4199
		[Tooltip("The Vector3 to get the Vector2 value of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x04001068 RID: 4200
		[Tooltip("The Vector2 value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
