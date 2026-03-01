using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200037C RID: 892
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Moves the Rigidbody to the specified position. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MovePosition : Action
	{
		// Token: 0x06003E7F RID: 15999 RVA: 0x001ABF18 File Offset: 0x001AA118
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.MovePosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x001ABF4B File Offset: 0x001AA14B
		public virtual void izz()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x001ABF4B File Offset: 0x001AA14B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003E83 RID: 16003 RVA: 0x001ABF4B File Offset: 0x001AA14B
		public virtual void gmc()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x001ABF4B File Offset: 0x001AA14B
		public virtual void hdb()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x001ABF64 File Offset: 0x001AA164
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001284 RID: 4740
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001285 RID: 4741
		[Tooltip("The new position of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x04001286 RID: 4742
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001287 RID: 4743
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
