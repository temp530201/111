using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000379 RID: 889
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the velocity of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetVelocity : Action
	{
		// Token: 0x06003E64 RID: 15972 RVA: 0x001ABAB0 File Offset: 0x001A9CB0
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

		// Token: 0x06003E66 RID: 15974 RVA: 0x001ABAF0 File Offset: 0x001A9CF0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003E67 RID: 15975 RVA: 0x001ABB09 File Offset: 0x001A9D09
		public virtual TaskStatus mrs()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwp());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x06003E68 RID: 15976 RVA: 0x001ABB3C File Offset: 0x001A9D3C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x06003E69 RID: 15977 RVA: 0x001ABB6F File Offset: 0x001A9D6F
		public virtual TaskStatus eja()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x0400127A RID: 4730
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400127B RID: 4731
		[Tooltip("The velocity of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x0400127C RID: 4732
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400127D RID: 4733
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
