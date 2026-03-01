using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D6 RID: 726
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the right vector value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRightVector : Action
	{
		// Token: 0x060038FB RID: 14587 RVA: 0x0019FC52 File Offset: 0x0019DE52
		public virtual TaskStatus fci()
		{
			this.storeResult.Value = Vector3.right;
			return TaskStatus.Success;
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x0019FC65 File Offset: 0x0019DE65
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x0019FC52 File Offset: 0x0019DE52
		public virtual TaskStatus jua()
		{
			this.storeResult.Value = Vector3.right;
			return TaskStatus.Success;
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x0019FC52 File Offset: 0x0019DE52
		public virtual TaskStatus ipb()
		{
			this.storeResult.Value = Vector3.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x0019FC52 File Offset: 0x0019DE52
		public virtual TaskStatus bwa()
		{
			this.storeResult.Value = Vector3.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x0019FC52 File Offset: 0x0019DE52
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.right;
			return TaskStatus.Success;
		}

		// Token: 0x04001063 RID: 4195
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
