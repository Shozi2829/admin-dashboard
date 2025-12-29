import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Role } from '../models/role';
import { RemoveOrAssignRoleRequest } from '../models/remove-role-request';

@Injectable({
  providedIn: 'root'
})
export class RoleService {

  private apiUrl = 'https://localhost:7004/api/';

  constructor(private http: HttpClient) {}

  getRoles(): Observable<Role[]> {
    return this.http.get<Role[]>(`${this.apiUrl}role/GetRoles`);
  }

  assignRoleToUser(req: RemoveOrAssignRoleRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}user/AssignRole`, req);
  }

  removeRoleFromUser(req: RemoveOrAssignRoleRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}user/RemoveUserRole`, req);
  }

  createRole(roleName: string): Observable<any> {
    return this.http.post(`${this.apiUrl}role/AddRole`, { name: roleName });
  }
}
