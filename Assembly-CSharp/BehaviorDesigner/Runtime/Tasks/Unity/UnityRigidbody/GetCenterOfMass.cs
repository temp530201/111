using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000371 RID: 881
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the center of mass of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetCenterOfMass : Action
	{
		// Token: 0x06003E0F RID: 15887 RVA: 0x001AAE7C File Offset: 0x001A907C
		public virtual void her()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E10 RID: 15888 RVA: 0x001AAEBC File Offset: 0x001A90BC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.centerOfMass;
			return TaskStatus.Success;
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x001AAEEF File Offset: 0x001A90EF
		public virtual void mqz()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x001AAF08 File Offset: 0x001A9108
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

		// Token: 0x06003E13 RID: 15891 RVA: 0x001AAF48 File Offset: 0x001A9148
		public virtual void khk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E14 RID: 15892 RVA: 0x001AAF88 File Offset: 0x001A9188
		public virtual TaskStatus gzb()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.centerOfMass;
			return TaskStatus.Success;
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x001AAFBB File Offset: 0x001A91BB
		public virtual TaskStatus jfz()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwc());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.centerOfMass;
			return TaskStatus.Success;
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x001AAEEF File Offset: 0x001A90EF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x001AAFEE File Offset: 0x001A91EE
		public virtual TaskStatus dd()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.centerOfMass;
			return TaskStatus.Success;
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x001AB024 File Offset: 0x001A9224
		public virtual void ntx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400125A RID: 4698
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400125B RID: 4699
		[Tooltip("The center of mass of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x0400125C RID: 4700
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400125D RID: 4701
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
