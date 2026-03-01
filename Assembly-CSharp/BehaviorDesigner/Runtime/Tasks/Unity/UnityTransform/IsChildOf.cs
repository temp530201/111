using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000304 RID: 772
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Returns Success if the transform is a child of the specified GameObject.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsChildOf : Conditional
	{
		// Token: 0x06003A54 RID: 14932 RVA: 0x001A30D4 File Offset: 0x001A12D4
		public virtual TaskStatus njl()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqn());
				return TaskStatus.Failure;
			}
			if (!this.targetTransform.IsChildOf(this.transformName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003A55 RID: 14933 RVA: 0x001A310B File Offset: 0x001A130B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			if (!this.targetTransform.IsChildOf(this.transformName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003A56 RID: 14934 RVA: 0x001A3142 File Offset: 0x001A1342
		public virtual void npj()
		{
			this.targetGameObject = null;
			this.transformName = null;
		}

		// Token: 0x06003A57 RID: 14935 RVA: 0x001A3154 File Offset: 0x001A1354
		public virtual void cwn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x001A3194 File Offset: 0x001A1394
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

		// Token: 0x06003A5A RID: 14938 RVA: 0x001A31D4 File Offset: 0x001A13D4
		public virtual void nwf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x001A3214 File Offset: 0x001A1414
		public virtual void lsw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x001A3142 File Offset: 0x001A1342
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.transformName = null;
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x001A3254 File Offset: 0x001A1454
		public virtual TaskStatus hux()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqo());
				return TaskStatus.Failure;
			}
			if (!this.targetTransform.IsChildOf(this.transformName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x001A328B File Offset: 0x001A148B
		public virtual TaskStatus okt()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqp());
				return TaskStatus.Failure;
			}
			if (!this.targetTransform.IsChildOf(this.transformName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x001A3142 File Offset: 0x001A1342
		public virtual void glm()
		{
			this.targetGameObject = null;
			this.transformName = null;
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x001A32C4 File Offset: 0x001A14C4
		public virtual void hsl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A61 RID: 14945 RVA: 0x001A3142 File Offset: 0x001A1342
		public virtual void bek()
		{
			this.targetGameObject = null;
			this.transformName = null;
		}

		// Token: 0x040010FC RID: 4348
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010FD RID: 4349
		[Tooltip("The interested transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform transformName;

		// Token: 0x040010FE RID: 4350
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010FF RID: 4351
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
