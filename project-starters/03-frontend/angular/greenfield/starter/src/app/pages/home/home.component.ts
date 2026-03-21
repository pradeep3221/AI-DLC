import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  template: `
    <h1>Welcome to AI-DLC Angular Starter</h1>
    <p>
      A greenfield Angular 18 single-page application scaffold following
      <strong>AI-DLC Framework</strong> conventions.
    </p>
    <ul>
      <li>Standalone components with lazy-loaded routes</li>
      <li>Typed HTTP client via <code>HttpClient</code></li>
      <li>Signal-ready architecture</li>
      <li>OnPush change detection by default</li>
    </ul>
    <p><a routerLink="/features">View Features →</a></p>
  `,
})
export class HomeComponent {}
