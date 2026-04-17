import { Component, OnInit } from '@angular/core';
import { ProjectService } from '../../../services/project.service';
import { Project } from '../../../models/project.model';

@Component({
  selector: 'app-project-list',
  standalone: false,
  templateUrl: './project-list.component.html',
  styleUrl: './project-list.component.css',
})
export class ProjectListComponent implements OnInit {
  projects: Project[] = [];
  loading = false;
  error = '';

  constructor(private projectService: ProjectService) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects() {
    this.loading = true;

    this.projectService.getAll().subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.projects = res.data ?? [];
        } else {
          this.error = res.status?.text || 'Error';
        }
        this.loading = false;
      },
      error: () => {
        this.error = 'Server Error';
        this.loading = false;
      },
    });
  }

  deleteProject(id: number) {
    if (!confirm('Are you sure you want to delete this project?')) return;

    this.projectService.delete(id).subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.projects = this.projects.filter((p) => p.id !== id);
        }
      },
      error: () => {
        alert('Delete failed');
      },
    });
  }
}
