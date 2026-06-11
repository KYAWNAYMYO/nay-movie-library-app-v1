import { Component, inject, signal } from '@angular/core';
import { MovieList } from '../../features/movies/movie-list/movie-list';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { BusyService } from '../../core/services/busy-service';
import { AccountService } from '../../core/services/account-service';
import { ToastService } from '../../core/services/toast-service';

@Component({
  selector: 'app-nav',
  imports: [FormsModule, RouterLink, RouterLinkActive],
  templateUrl: './nav.html',
  styleUrl: './nav.css',
})
export class Nav {
  protected accountService = inject(AccountService);
  protected busyService = inject(BusyService);
  private router = inject(Router);
  private toast = inject(ToastService);
  protected creds: any = {};  
    protected loading = signal(false);

  handleSelectedUserItem() {
    const elem = document.activeElement as HTMLDivElement;
    if (elem) elem.blur();
  }

  login() {    
    this.loading.set(true);
    this.accountService.login(this.creds).subscribe({
      next: () => {
        this.router.navigateByUrl('/popular');
        this.toast.success('Logged in successfully!')
        this.creds = {};
      },
      error: error => {        
        this.toast.error(error.error);        
      },
      complete: () => this.loading.set(false)
    })
    
  }
  
  logout() {
    this.accountService.logout();
    this.router.navigateByUrl('/');
  }

}
