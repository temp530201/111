using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000374 RID: 884
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the is kinematic value of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetIsKinematic : Action
	{
		// Token: 0x06003E2E RID: 15918 RVA: 0x001AB378 File Offset: 0x001A9578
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

		// Token: 0x06003E2F RID: 15919 RVA: 0x001AB3B8 File Offset: 0x001A95B8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x001AB3CD File Offset: 0x001A95CD
		public virtual TaskStatus iwj()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwh());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.isKinematic;
			return TaskStatus.Success;
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x001AB3B8 File Offset: 0x001A95B8
		public virtual void ccz()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x001AB400 File Offset: 0x001A9600
		public virtual void blu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x001AB3B8 File Offset: 0x001A95B8
		public virtual void koz()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x001AB440 File Offset: 0x001A9640
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.isKinematic;
			return TaskStatus.Success;
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x001AB3B8 File Offset: 0x001A95B8
		public virtual void gdk()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x001AB474 File Offset: 0x001A9674
		public virtual void joo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x001AB4B4 File Offset: 0x001A96B4
		public virtual TaskStatus dey()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwi());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.isKinematic;
			return TaskStatus.Success;
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x001AB4E7 File Offset: 0x001A96E7
		public virtual TaskStatus iri()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.isKinematic;
			return TaskStatus.Success;
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x001AB3B8 File Offset: 0x001A95B8
		public virtual void icx()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x04001266 RID: 4710
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001267 RID: 4711
		[Tooltip("The is kinematic value of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x04001268 RID: 4712
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001269 RID: 4713
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
