import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  { path: '', redirectTo: 'projects', pathMatch: 'full' },
  {
    path: 'projects',
    loadChildren: () =>
      import('./Home/project/project.module').then((m) => m.ProjectModule),
  },
  {
    path: 'tasks',
    loadChildren: () =>
      import('./Home/task/task.module').then((m) => m.TaskModule),
  },
];

@NgModule({
  declarations: [],
  imports: [CommonModule, RouterModule.forChild(routes)],
})
export class ProjectManagementRoutingModule {}
