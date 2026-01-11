import { Component, OnInit } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { CurrentUserService } from '../proxy/food/current-user.service';

@Component({
  selector: 'app-home',
  standalone:false,
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
})
export class HomeComponent implements OnInit {
  userName = '';
  quoteOfTheDay = '';

  quotes: string[] = [
    'A meal cooked together is the first step taken together',
    'A shared meal is a growing bond.',
    'A sweet memory begins with a delicious recipe.',
    'In a meal cooked with love, no recipe is needed.',
  ];

  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated;
  }

  constructor(
    private authService: AuthService,
    private currentUserService: CurrentUserService
  ) {}

  ngOnInit(): void {
    if (this.hasLoggedIn) {
      this.currentUserService.getInfo().subscribe({
        next: (res) => {
          this.userName = res.name ?? 'User';
        },
        error: () => {
          this.userName = 'User';
        },
      });
    } else {
      this.userName = 'Guest';
    }

    const randomIndex = Math.floor(Math.random() * this.quotes.length);
    this.quoteOfTheDay = this.quotes[randomIndex];
  }

  login() {
    this.authService.navigateToLogin();
  }
}
