import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../../Shared/sidebar/sidebar.component';
import { HeaderComponent } from '../../Shared/header/header.component';
import { AuthCookieService } from '../../Core/Service/AuthCookieService';
import { UserRole } from '../../Features/Auth/Service/loginservice';
import { SignalrService } from '../../Core/Service/signalr-service';
import { Toasterservice } from '../../Core/Service/toaster-service';
@Component({
  selector: 'app-main-layout',
  imports: [CommonModule, RouterOutlet, HeaderComponent, SidebarComponent],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.css',
})
export class MainLayoutComponent {
  constructor(
    private authService: AuthCookieService,
    private signalrService: SignalrService,
    private toasterService: Toasterservice
  ) {}
  isSidebarOpen = false;

  toggleSidebar(event?: Event) {
    if (event) {
      event.stopPropagation();
    }

    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar() {
    this.isSidebarOpen = false;
  }
  ngOnInit(): void {
    const role = this.authService.getUserRole();

    this.signalrService.startConnection();

    if (role === UserRole.Manager) {
      this.signalrService.leaveNotification$.subscribe((data) => {
        this.toasterService.info(data.message);
      });
    }

    if (role === UserRole.Employee) {
      this.signalrService.employeeNotification$.subscribe((data) => {
        this.toasterService.info(data.message);
      });
    }
  }
}
