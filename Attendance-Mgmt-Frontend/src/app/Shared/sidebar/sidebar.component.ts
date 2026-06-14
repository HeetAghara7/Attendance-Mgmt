import { Component, EventEmitter, inject, Output } from '@angular/core';
import { AuthCookieService } from '../../Core/Service/AuthCookieService';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { APP_ROUTES } from '../../Constant/ConstAppRoutes';
import { UserRole } from '../../Features/Auth/Service/loginservice';
@Component({
  selector: 'app-sidebar',
  imports: [RouterLink,RouterLinkActive,MatIconModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css',
})
export class SidebarComponent {
  private cookieService = inject(AuthCookieService);

  @Output() closeClicked = new EventEmitter<void>();
  APP_ROUTES = APP_ROUTES;
  get isManager(): boolean {
    return this.cookieService.getUserRole() === UserRole.Manager;
  }

  get isEmploye(): boolean {
    return this.cookieService.getUserRole() === UserRole.Employee;
  }

  closeSidebar() {
    this.closeClicked.emit();
  }
}