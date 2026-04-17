import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProjectService } from '../../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-project-form',
  standalone: false,
  templateUrl: './project-form.component.html',
  styleUrl: './project-form.component.css',
})
export class ProjectFormComponent implements OnInit {
  form!: FormGroup;
  isEditMode = false;
  projectId!: number;
  loading = false;

  constructor(
    private fb: FormBuilder,
    private projectService: ProjectService,
    private route: ActivatedRoute,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.initForm();

    this.projectId = Number(this.route.snapshot.paramMap.get('id'));

    if (this.projectId) {
      this.isEditMode = true;
      this.loadProject();
    }
  }
  initForm() {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(500)]],
      statusId: [null],
      startDate: [null],
      endDate: [null],
    });
  }

  loadProject() {
    this.loading = true;

    this.projectService.getById(this.projectId).subscribe({
      next: (res: any) => {
        if (res.succeeded) {
          this.form.patchValue(res.data);
        }
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      },
    });
  }
  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;

    const request = this.isEditMode
      ? this.projectService.update(this.projectId, this.form.value)
      : this.projectService.create(this.form.value);

    request.subscribe({
      next: (res: any) => {
        this.loading = false;

        if (res.succeeded) {
          this.router.navigate(['/projects']);
        }
      },
      error: () => {
        this.loading = false;
      },
    });
  }
}
