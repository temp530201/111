using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002DD RID: 733
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Multiply the Vector3 by a float.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Multiply : Action
	{
		// Token: 0x06003933 RID: 14643 RVA: 0x001A036D File Offset: 0x0019E56D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003935 RID: 14645 RVA: 0x001A0396 File Offset: 0x0019E596
		public virtual void jkt()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.multiplyBy = 3726f;
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x001A03C8 File Offset: 0x0019E5C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.multiplyBy = 0f;
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x001A036D File Offset: 0x0019E56D
		public virtual TaskStatus chw()
		{
			this.storeResult.Value = this.vector3Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x001A03FA File Offset: 0x0019E5FA
		public virtual void dvc()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.multiplyBy = -3222f;
		}

		// Token: 0x04001075 RID: 4213
		[Tooltip("The Vector3 to multiply of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x04001076 RID: 4214
		[Tooltip("The value to multiply the Vector3 of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat multiplyBy;

		// Token: 0x04001077 RID: 4215
		[Tooltip("The multiplication resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
