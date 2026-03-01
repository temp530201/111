using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200037D RID: 893
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Rotates the Rigidbody to the specified rotation. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MoveRotation : Action
	{
		// Token: 0x06003E86 RID: 16006 RVA: 0x001ABFA4 File Offset: 0x001AA1A4
		public virtual void oqc()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x001ABFBD File Offset: 0x001AA1BD
		public virtual TaskStatus lcv()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwu());
				return TaskStatus.Failure;
			}
			this.rigidbody.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x001ABFA4 File Offset: 0x001AA1A4
		public virtual void gnq()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x001ABFA4 File Offset: 0x001AA1A4
		public virtual void gmz()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x001ABFF0 File Offset: 0x001AA1F0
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

		// Token: 0x06003E8C RID: 16012 RVA: 0x001AC030 File Offset: 0x001AA230
		public virtual TaskStatus dbx()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwv());
				return TaskStatus.Failure;
			}
			this.rigidbody.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x001AC063 File Offset: 0x001AA263
		public virtual TaskStatus hcs()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xww());
				return TaskStatus.Failure;
			}
			this.rigidbody.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x001AC096 File Offset: 0x001AA296
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x001ABFA4 File Offset: 0x001AA1A4
		public virtual void ksz()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x001AC0C9 File Offset: 0x001AA2C9
		public virtual TaskStatus fn()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwx());
				return TaskStatus.Failure;
			}
			this.rigidbody.MoveRotation(this.rotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x001ABFA4 File Offset: 0x001AA1A4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x04001288 RID: 4744
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001289 RID: 4745
		[Tooltip("The new rotation of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion rotation;

		// Token: 0x0400128A RID: 4746
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400128B RID: 4747
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
