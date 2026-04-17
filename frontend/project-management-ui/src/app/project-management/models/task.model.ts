export interface Task {
  id: number;
  title: string;
  description?: string;
  statusId: number;
  priorityId: number;
  projectId: number;
  dueDate?: string;
  createdAt: string;
  updatedAt?: string;
}
