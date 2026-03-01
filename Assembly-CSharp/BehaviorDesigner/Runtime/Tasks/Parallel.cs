using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002AD RID: 685
	[TaskDescription("Similar to the sequence task, the parallel task will run each child task until a child task returns failure. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. Like the sequence class, the parallel task will return success once all of its children tasks have return success. If one tasks returns failure the parallel task will end all of the child tasks and return failure.")]
	[TaskIcon("{SkinColor}ParallelIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Parallel : Composite
	{
		// Token: 0x0600366E RID: 13934 RVA: 0x0019AC05 File Offset: 0x00198E05
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x0019AC05 File Offset: 0x00198E05
		public virtual void iwy()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x0019AC1D File Offset: 0x00198E1D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool nfv()
		{
			return true;
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x0019AC05 File Offset: 0x00198E05
		public virtual void hu()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x0019AC36 File Offset: 0x00198E36
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x0019AC4C File Offset: 0x00198E4C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x0019AC1D File Offset: 0x00198E1D
		public virtual void oew(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0019AC7C File Offset: 0x00198E7C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Failure)
				{
					return TaskStatus.Failure;
				}
			}
			if (!flag)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x0019AC36 File Offset: 0x00198E36
		public virtual bool epk()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x0019ACC0 File Offset: 0x00198EC0
		public virtual void bmg()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x0019ACF0 File Offset: 0x00198EF0
		public virtual TaskStatus hdr(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Failure)
				{
					return TaskStatus.Failure;
				}
			}
			if (!flag)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x0019AC36 File Offset: 0x00198E36
		public virtual bool gx()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x0019AC1D File Offset: 0x00198E1D
		public virtual void mfa(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x0019AD34 File Offset: 0x00198F34
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x0019AD34 File Offset: 0x00198F34
		public virtual int itk()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x0019AC05 File Offset: 0x00198E05
		public virtual void igp()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x0019AC36 File Offset: 0x00198E36
		public virtual bool hdn()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x0019AD44 File Offset: 0x00198F44
		public virtual void kdf()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x0019AD74 File Offset: 0x00198F74
		public virtual void vr(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x0019AD80 File Offset: 0x00198F80
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = 0;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x0019ADB0 File Offset: 0x00198FB0
		public virtual void elm()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool npn()
		{
			return true;
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x0019ADE0 File Offset: 0x00198FE0
		public virtual void eeb()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x0019AD74 File Offset: 0x00198F74
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x04000FEB RID: 4075
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04000FEC RID: 4076
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus[] executionStatus;
	}
}
