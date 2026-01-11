import { Component, OnInit, OnDestroy } from '@angular/core';
import { AuthService } from '@abp/ng.core';

@Component({
  selector: 'app-welcome',
  standalone:false,
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.scss'],
})
export class WelcomeComponent implements OnInit {
  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    if (this.authService.isAuthenticated) {
      window.location.href = '/home';
    }
  }
}
