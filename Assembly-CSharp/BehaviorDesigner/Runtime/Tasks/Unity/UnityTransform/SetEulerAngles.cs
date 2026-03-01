using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000308 RID: 776
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the euler angles of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetEulerAngles : Action
	{
		// Token: 0x06003A7E RID: 14974 RVA: 0x001A398C File Offset: 0x001A1B8C
		public virtual void ljo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x001A39CC File Offset: 0x001A1BCC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x001A39CC File Offset: 0x001A1BCC
		public virtual void gtd()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x001A39E8 File Offset: 0x001A1BE8
		public virtual void ebu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x001A3A28 File Offset: 0x001A1C28
		public virtual TaskStatus fvb()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqx());
				return TaskStatus.Failure;
			}
			this.targetTransform.eulerAngles = this.eulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x001A39CC File Offset: 0x001A1BCC
		public virtual void lcb()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x001A3A5B File Offset: 0x001A1C5B
		public virtual TaskStatus lte()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqy());
				return TaskStatus.Failure;
			}
			this.targetTransform.eulerAngles = this.eulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x001A3A90 File Offset: 0x001A1C90
		public virtual void iqo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x001A39CC File Offset: 0x001A1BCC
		public virtual void cyh()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x001A3AD0 File Offset: 0x001A1CD0
		public virtual void cmz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x001A3B10 File Offset: 0x001A1D10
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

		// Token: 0x06003A89 RID: 14985 RVA: 0x001A3B50 File Offset: 0x001A1D50
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.eulerAngles = this.eulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001111 RID: 4369
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001112 RID: 4370
		[Tooltip("The euler angles of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 eulerAngles;

		// Token: 0x04001113 RID: 4371
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x04001114 RID: 4372
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
