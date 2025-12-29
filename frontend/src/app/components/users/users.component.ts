import { RemoveOrAssignRoleRequest } from './../../models/remove-role-request';
import { User } from './../../models/user';
import { Component, OnInit } from '@angular/core';
import { UserService } from 'src/app/services/user-service/user.service';
import { MatTableDataSource } from '@angular/material/table';
import { MatDialog } from '@angular/material/dialog';
import { RoleService } from 'src/app/services/role.service';
import { Role } from 'src/app/models/role';
import { CreateUserDialogComponent } from './create-user-dialog/create-user-dialog.component';

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.css']
})
export class UsersComponent implements OnInit {

  displayedColumns: string[] = ['name', 'email', 'userName', 'roles', 'actions'];
  dataSource = new MatTableDataSource<User>();
  availableRoles: Role[] = [];
  selectedRole: { [userId: string]: string } = {};
  loading = true;

  constructor(
    private userService: UserService,
    private roleService: RoleService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.loadUsers();
    this.loadRoles();
  }

  loadUsers(): void {
    this.userService.getUsers().subscribe({
      next: (data) => {
        this.dataSource.data = data;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  loadRoles(): void {
    this.roleService.getRoles().subscribe({
      next: (data) => {
        this.availableRoles = data;
      },
    });
  }

  assignRole(user: User): void {
    console.log(this.selectedRole);
    console.log('user - ', user);
    const roleId = this.selectedRole[user.id];
    if (roleId && !user.roles.includes(roleId)) {
      const assignRoleRequest: RemoveOrAssignRoleRequest = { userId: user.id, roleId: roleId };
      this.roleService.assignRoleToUser(assignRoleRequest).subscribe({
        next: () => {
          this.loadUsers(); // Refresh the data
          this.selectedRole[user.id] = ''; // Reset selection
        },
        error: (error) => {
          console.error('Error assigning role:', error);
        }
      });
    }
  }

  removeRole(user: User, roleName: string): void {
    const role = this.availableRoles.find(r => r.name === roleName);
    if (role) {
      const removeRoleRequest: RemoveOrAssignRoleRequest = { userId: user.id, roleId: role.id };
      this.roleService.removeRoleFromUser(removeRoleRequest).subscribe({
        next: () => {
          this.loadUsers(); // Refresh the data
        },
        error: (error) => {
          console.error('Error removing role:', error);
        }
      });
    }
  }

  openCreateUserDialog(): void {
    const dialogRef = this.dialog.open(CreateUserDialogComponent, {
      width: '500px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loading = true;
        this.loadUsers();
      }
    });
  }
}
