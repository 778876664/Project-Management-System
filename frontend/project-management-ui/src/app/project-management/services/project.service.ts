import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Project } from '../models/project.model';

@Injectable({
  providedIn: 'root',
})
export class ProjectService {
  constructor(private api: ApiService) {}

  getAll(): Observable<ApiResponse<Project[]>> {
    return this.api.get<ApiResponse<Project[]>>('Projects/GetAll');
  }

  getById(id: number): Observable<ApiResponse<Project>> {
    return this.api.get<ApiResponse<Project>>(`Projects/GetById/${id}`);
  }

  create(data: any): Observable<ApiResponse<Project>> {
    return this.api.post<ApiResponse<Project>>('Projects/Create', data);
  }

  update(id: number, data: any): Observable<ApiResponse<Project>> {
    return this.api.put<ApiResponse<Project>>(`Projects/Update/${id}`, data);
  }

  delete(id: number): Observable<ApiResponse<any>> {
    return this.api.delete<ApiResponse<any>>(`Projects/Delete/${id}`);
  }

  getTasksCount(id: number): Observable<ApiResponse<number>> {
    return this.api.get<ApiResponse<number>>(`Projects/GetTasksCount/${id}`);
  }
}
