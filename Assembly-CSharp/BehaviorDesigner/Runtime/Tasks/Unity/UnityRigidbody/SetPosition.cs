using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000386 RID: 902
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the position of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetPosition : Action
	{
		// Token: 0x06003EE2 RID: 16098 RVA: 0x001ACD3A File Offset: 0x001AAF3A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x001ACD70 File Offset: 0x001AAF70
		public virtual void fzi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x001ACDB0 File Offset: 0x001AAFB0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x001ACDCC File Offset: 0x001AAFCC
		public virtual void mcy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x001ACDB0 File Offset: 0x001AAFB0
		public virtual void dnp()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x001ACE0C File Offset: 0x001AB00C
		public virtual void nrw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x001ACDB0 File Offset: 0x001AAFB0
		public virtual void kyu()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x001ACE4C File Offset: 0x001AB04C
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

		// Token: 0x06003EEA RID: 16106 RVA: 0x001ACE8C File Offset: 0x001AB08C
		public virtual TaskStatus tr()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxl());
				return TaskStatus.Failure;
			}
			this.rigidbody.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x001ACEBF File Offset: 0x001AB0BF
		public virtual TaskStatus fpz()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxm());
				return TaskStatus.Failure;
			}
			this.rigidbody.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x001ACEF4 File Offset: 0x001AB0F4
		public virtual void kye()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040012AC RID: 4780
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012AD RID: 4781
		[Tooltip("The position of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x040012AE RID: 4782
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012AF RID: 4783
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
