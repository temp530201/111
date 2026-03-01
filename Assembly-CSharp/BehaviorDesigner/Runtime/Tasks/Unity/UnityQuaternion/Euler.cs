using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000392 RID: 914
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the quaternion of a euler vector.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Euler : Action
	{
		// Token: 0x06003F55 RID: 16213 RVA: 0x001ADC22 File Offset: 0x001ABE22
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.eulerVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F56 RID: 16214 RVA: 0x001ADC22 File Offset: 0x001ABE22
		public virtual void nlv()
		{
			this.eulerVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F58 RID: 16216 RVA: 0x001ADC44 File Offset: 0x001ABE44
		public virtual TaskStatus iti()
		{
			this.storeResult.Value = Quaternion.Euler(this.eulerVector.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x001ADC22 File Offset: 0x001ABE22
		public virtual void jjk()
		{
			this.eulerVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x001ADC44 File Offset: 0x001ABE44
		public virtual TaskStatus beo()
		{
			this.storeResult.Value = Quaternion.Euler(this.eulerVector.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x001ADC44 File Offset: 0x001ABE44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Euler(this.eulerVector.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x001ADC22 File Offset: 0x001ABE22
		public virtual void bfy()
		{
			this.eulerVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x040012D5 RID: 4821
		[Tooltip("The euler vector")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 eulerVector;

		// Token: 0x040012D6 RID: 4822
		[Tooltip("The stored quaternion")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
