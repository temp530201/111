using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000309 RID: 777
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the forward vector of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetForwardVector : Action
	{
		// Token: 0x06003A8A RID: 14986 RVA: 0x001A3B83 File Offset: 0x001A1D83
		public virtual TaskStatus etb()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqz());
				return TaskStatus.Failure;
			}
			this.targetTransform.forward = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A8B RID: 14987 RVA: 0x001A3BB6 File Offset: 0x001A1DB6
		public virtual void nwm()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x001A3BB6 File Offset: 0x001A1DB6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003A8E RID: 14990 RVA: 0x001A3BD0 File Offset: 0x001A1DD0
		public virtual void ewa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x001A3C10 File Offset: 0x001A1E10
		public virtual TaskStatus oqz()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xra());
				return TaskStatus.Failure;
			}
			this.targetTransform.forward = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x001A3C43 File Offset: 0x001A1E43
		public virtual TaskStatus fvx()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrb());
				return TaskStatus.Failure;
			}
			this.targetTransform.forward = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A91 RID: 14993 RVA: 0x001A3C78 File Offset: 0x001A1E78
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A92 RID: 14994 RVA: 0x001A3CB8 File Offset: 0x001A1EB8
		public virtual void lbw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A93 RID: 14995 RVA: 0x001A3BB6 File Offset: 0x001A1DB6
		public virtual void fak()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x06003A94 RID: 14996 RVA: 0x001A3CF8 File Offset: 0x001A1EF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.forward = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A95 RID: 14997 RVA: 0x001A3BB6 File Offset: 0x001A1DB6
		public virtual void njv()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x04001115 RID: 4373
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001116 RID: 4374
		[Tooltip("The position of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x04001117 RID: 4375
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001118 RID: 4376
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
