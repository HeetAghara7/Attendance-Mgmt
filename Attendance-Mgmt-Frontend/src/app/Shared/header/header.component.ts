import { Component, HostListener } from '@angular/core';
import { ProfileService } from '../../Core/Service/profile-service';
import { Profile } from '../../Core/Service/profile-service';
import { Router } from '@angular/router';
import { AuthCookieService } from '../../Core/Service/AuthCookieService';
import { APP_ROUTES } from '../../Constant/ConstAppRoutes';
import { DefaultNameWord } from '../../Constant/OtherConst';
import { SignalrService } from '../../Core/Service/signalr-service';
@Component({
  selector: 'app-header',
  imports: [],
  templateUrl: './header.component.html',
  styleUrl: './header.component.css',
})
export class HeaderComponent {
  dropdownOpen = false;
  profile = {} as Profile;

  constructor(
    private profileservice: ProfileService,
    private router: Router,
    private cookieService : AuthCookieService,
    private signalrService: SignalrService
  ) {}

  ngOnInit() {
    this.getProfile();
  }

  getProfile() {
    this.profileservice.getProfile().subscribe({
      next: (res) => {
        if (res.data) {
          this.profile = res.data;
        }
      },
    });
  }

  toggleDropdown(event: Event) {
    event.stopPropagation();
    this.dropdownOpen = !this.dropdownOpen;
  }

  logout() {
    this.cookieService.clearAll();
    this.signalrService.stopConnection();
    this.router.navigate([APP_ROUTES.LOGIN]);
  }

  @HostListener('document:click')
  closeDropdown() {
    this.dropdownOpen = false;
  }

  getInitials(name: string): string {

    if (!name) return DefaultNameWord;

    const parts = name.trim().split(' ');

    return parts.length === 1
      ? parts[0][0].toUpperCase()
      : (parts[0][0] + parts[1][0]).toUpperCase();
  }
}