using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000413 RID: 1043
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Returns Success if the layermasks match, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareLayerMask : Conditional
	{
		// Token: 0x06004379 RID: 17273 RVA: 0x001B7B09 File Offset: 0x001B5D09
		public virtual void hzz()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x001B7B12 File Offset: 0x001B5D12
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (((1 << base.GetDefaultGameObject(this.targetGameObject.Value).layer) & this.layermask.value) == 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x001B7B09 File Offset: 0x001B5D09
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x001B7B40 File Offset: 0x001B5D40
		public virtual TaskStatus csj()
		{
			if (((1 << (base.GetDefaultGameObject(this.targetGameObject.Value).layer & -49)) & this.layermask.value) == 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x001B7B6E File Offset: 0x001B5D6E
		public virtual TaskStatus jnl()
		{
			if (((1 << (base.GetDefaultGameObject(this.targetGameObject.Value).layer & 59)) & this.layermask.value) == 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400148C RID: 5260
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400148D RID: 5261
		[Tooltip("The layermask to compare against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layermask;
	}
}
