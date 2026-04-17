import { Component, OnInit } from '@angular/core';
import { TaskService } from '../../../services/task.service';
import { ProjectService } from '../../../services/project.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-task-list',
  standalone: false,
  templateUrl: './task-list.component.html',
  styleUrl: './task-list.component.css',
})
export class TaskListComponent implements OnInit {
  tasks: any[] = [];
  projects: any[] = [];

  selectedProjectId: number | null = null;

  loading = false;
  error = '';

  constructor(
    private taskService: TaskService,
    private projectService: ProjectService,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this.loadProjects();

    this.route.queryParams.subscribe((params) => {
      const projectId = params['projectId'];

      if (projectId) {
        this.selectedProjectId = +projectId;
        this.filterByProject();
      } else {
        this.loadTasks();
      }
    });
  }

  loadProjects() {
    this.projectService.getAll().subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.projects = res.data;
        }
      },
    });
  }

  loadTasks() {
    this.loading = true;

    this.taskService.getAll().subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.tasks = res.data;
        } else {
          this.error = res.status.text;
        }
        this.loading = false;
      },
      error: () => {
        this.error = 'Server Error';
        this.loading = false;
      },
    });
  }

  filterByProject() {
    if (!this.selectedProjectId) {
      this.loadTasks();
      return;
    }

    this.loading = true;

    this.taskService.getByProjectId(this.selectedProjectId).subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.tasks = res.data;
        }
        this.loading = false;
      },
      error: () => (this.loading = false),
    });
  }

  deleteTask(id: number) {
    if (!confirm('Are you sure?')) return;

    this.taskService.delete(id).subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.tasks = this.tasks.filter((t) => t.id !== id);
        }
      },
      error: () => alert('Delete failed'),
    });
  }
  getStatusColor(status: string): string {
    switch (status) {
      case 'To Do':
        return 'default';
      case 'In Progress':
        return 'processing';
      case 'Done':
        return 'success';
      default:
        return 'default';
    }
  }

  getPriorityColor(priority: string): string {
    switch (priority) {
      case 'Low':
        return 'green';
      case 'Medium':
        return 'orange';
      case 'High':
        return 'red';
      default:
        return 'blue';
    }
  }
}
