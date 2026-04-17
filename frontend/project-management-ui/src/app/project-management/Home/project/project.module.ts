import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProjectFormComponent } from './project-form/project-form.component';
import { ProjectListComponent } from './project-list/project-list.component';
import { RouterModule, Routes } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
/* 🔥 NG-ZORRO MODULES */
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzBadgeModule } from 'ng-zorro-antd/badge';

/* ⭐ FORM MODULES (مهم جداً للفورم) */
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';

const routes: Routes = [
  { path: '', component: ProjectListComponent },
  { path: 'create', component: ProjectFormComponent },
  { path: 'edit/:id', component: ProjectFormComponent },
];

@NgModule({
  declarations: [ProjectFormComponent, ProjectListComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule.forChild(routes),

    /* Table */
    NzTableModule,
    NzButtonModule,
    NzIconModule,
    NzSpinModule,
    NzAlertModule,
    NzEmptyModule,
    NzTagModule,
    NzBadgeModule,

    /* Form */
    NzCardModule,
    NzFormModule,
    NzInputModule,
    NzSelectModule,
  ],
})
export class ProjectModule {}
