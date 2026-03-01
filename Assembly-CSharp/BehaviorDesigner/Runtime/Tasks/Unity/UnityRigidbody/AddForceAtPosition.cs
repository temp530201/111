using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200036B RID: 875
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Applies a force at the specified position to the rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddForceAtPosition : Action
	{
		// Token: 0x06003DD9 RID: 15833 RVA: 0x001AA6B4 File Offset: 0x001A88B4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector3.zero;
			this.position = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x001AA6E4 File Offset: 0x001A88E4
		public virtual void ipq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DDB RID: 15835 RVA: 0x001AA724 File Offset: 0x001A8924
		public virtual void bso()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x001AA764 File Offset: 0x001A8964
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.AddForceAtPosition(this.force.Value, this.position.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x001AA7B4 File Offset: 0x001A89B4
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

		// Token: 0x06003DDF RID: 15839 RVA: 0x001AA7F4 File Offset: 0x001A89F4
		public virtual void ifu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400123D RID: 4669
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400123E RID: 4670
		[Tooltip("The amount of force to apply")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 force;

		// Token: 0x0400123F RID: 4671
		[Tooltip("The position of the force")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x04001240 RID: 4672
		[Tooltip("The type of force")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public ForceMode forceMode;

		// Token: 0x04001241 RID: 4673
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001242 RID: 4674
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
