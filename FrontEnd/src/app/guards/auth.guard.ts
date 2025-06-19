import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const authGuard = () => {
  const router = inject(Router);
  const apiKey = localStorage.getItem('apiKey');

  if (apiKey) {
    return true;
  }

  // Redirect to login if no API key is found
  return router.parseUrl('/login');
}; 