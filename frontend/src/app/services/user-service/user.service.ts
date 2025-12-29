import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { User } from 'src/app/models/user';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private apiUrl = 'https://localhost:7004/api/';

  constructor(private http: HttpClient) {}

  getUsers() {
    return this.http.get<User[]>(`${this.apiUrl}user/GetUsers`);
  }

  addUser(userData: { firstName: string; lastName: string; userName: string; email: string; password: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}user/AddUser`, userData);
  }
}
