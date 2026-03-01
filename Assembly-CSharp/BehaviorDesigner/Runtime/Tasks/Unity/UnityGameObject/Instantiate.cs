using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x0200041C RID: 1052
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Instantiates a new GameObject. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Instantiate : Action
	{
		// Token: 0x060043B7 RID: 17335 RVA: 0x001B7F4D File Offset: 0x001B614D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = global::UnityEngine.Object.Instantiate<GameObject>(this.targetGameObject.Value, this.position.Value, this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043B8 RID: 17336 RVA: 0x001B7F81 File Offset: 0x001B6181
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x060043B9 RID: 17337 RVA: 0x001B7F4D File Offset: 0x001B614D
		public virtual TaskStatus jhq()
		{
			this.storeResult.Value = global::UnityEngine.Object.Instantiate<GameObject>(this.targetGameObject.Value, this.position.Value, this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043BA RID: 17338 RVA: 0x001B7F4D File Offset: 0x001B614D
		public virtual TaskStatus msl()
		{
			this.storeResult.Value = global::UnityEngine.Object.Instantiate<GameObject>(this.targetGameObject.Value, this.position.Value, this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043BB RID: 17339 RVA: 0x001B7F4D File Offset: 0x001B614D
		public virtual TaskStatus bgw()
		{
			this.storeResult.Value = global::UnityEngine.Object.Instantiate<GameObject>(this.targetGameObject.Value, this.position.Value, this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043BC RID: 17340 RVA: 0x001B7F81 File Offset: 0x001B6181
		public virtual void mkm()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x060043BE RID: 17342 RVA: 0x001B7F81 File Offset: 0x001B6181
		public virtual void lnv()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x0400149F RID: 5279
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014A0 RID: 5280
		[Tooltip("The position of the new GameObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x040014A1 RID: 5281
		[Tooltip("The rotation of the new GameObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion rotation = Quaternion.identity;

		// Token: 0x040014A2 RID: 5282
		[SharedRequired]
		[Tooltip("The instantiated GameObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeResult;
	}
}
