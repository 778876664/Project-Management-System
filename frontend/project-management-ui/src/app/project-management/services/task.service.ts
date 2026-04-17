import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Task } from '../models/task.model';

@Injectable({
  providedIn: 'root',
})
export class TaskService {
  constructor(private api: ApiService) {}

  getAll(): Observable<ApiResponse<Task[]>> {
    return this.api.get<ApiResponse<Task[]>>('Tasks/GetAll');
  }

  getById(id: number): Observable<ApiResponse<Task>> {
    return this.api.get<ApiResponse<Task>>(`Tasks/GetById/${id}`);
  }

  getByProjectId(projectId: number): Observable<ApiResponse<Task[]>> {
    return this.api.get<ApiResponse<Task[]>>(
      `Tasks/GetByProjectId/${projectId}`,
    );
  }

  create(data: any): Observable<ApiResponse<Task>> {
    return this.api.post<ApiResponse<Task>>('Tasks/Create', data);
  }

  update(id: number, data: any): Observable<ApiResponse<Task>> {
    return this.api.put<ApiResponse<Task>>(`Tasks/Update/${id}`, data);
  }

  delete(id: number): Observable<ApiResponse<any>> {
    return this.api.delete<ApiResponse<any>>(`Tasks/Delete/${id}`);
  }
}
