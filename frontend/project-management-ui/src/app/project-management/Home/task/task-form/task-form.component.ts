import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TaskService } from '../../../services/task.service';
import { ProjectService } from '../../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-task-form',
  standalone: false,
  templateUrl: './task-form.component.html',
  styleUrl: './task-form.component.css',
})
export class TaskFormComponent implements OnInit {
  form!: FormGroup;
  isEditMode = false;
  taskId!: number;
  loading = false;

  projects: any[] = [];

  constructor(
    private fb: FormBuilder,
    private taskService: TaskService,
    private projectService: ProjectService,
    private route: ActivatedRoute,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadProjects();

    this.taskId = Number(this.route.snapshot.paramMap.get('id'));

    if (this.taskId) {
      this.isEditMode = true;
      this.loadTask();
    }
  }

  initForm() {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: [''],
      statusId: [null, Validators.required],
      priorityId: [null, Validators.required],
      dueDate: [null],
      projectId: [null, Validators.required],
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

  loadTask() {
    this.loading = true;

    this.taskService.getById(this.taskId).subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.form.patchValue(res.data);
        }
        this.loading = false;
      },
      error: () => (this.loading = false),
    });
  }

  submit() {
    if (this.form.invalid) return;

    this.loading = true;

    const request = this.isEditMode
      ? this.taskService.update(this.taskId, this.form.value)
      : this.taskService.create(this.form.value);

    request.subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          alert('Success');
          this.router.navigate(['/tasks']);
        }
        this.loading = false;
      },
      error: () => {
        alert('Error');
        this.loading = false;
      },
    });
  }
}
