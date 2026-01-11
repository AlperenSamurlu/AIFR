import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { ConfigStateService } from '@abp/ng.core';

export const redirectGuard = () => {
  const router = inject(Router);
  const configState = inject(ConfigStateService);

  const currentUser = configState.getOne('currentUser');
  
  if (currentUser && currentUser.isAuthenticated) {
    router.navigate(['/home']);
    return false;
  } else {
    router.navigate(['/welcome']);
    return false;
  }
};
