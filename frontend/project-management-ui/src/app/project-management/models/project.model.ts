export interface Project {
  id: number;
  name: string;
  description?: string;
  statusId?: number;
  startDate?: string;
  endDate?: string;
  createdAt: string;
  tasksCount: number;
}
