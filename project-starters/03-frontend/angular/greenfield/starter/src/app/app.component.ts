import { Component } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink],
  template: `
    <header class="toolbar">
      <a routerLink="/" class="brand">AI-DLC Angular Starter</a>
      <nav>
        <a routerLink="/">Home</a>
        <a routerLink="/features">Features</a>
      </nav>
    </header>
    <main class="content">
      <router-outlet />
    </main>
  `,
  styles: [
    `
      .toolbar {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 0 1.5rem;
        height: 56px;
        background: var(--primary);
        color: #fff;
      }
      .brand {
        font-weight: 600;
        font-size: 1.1rem;
        color: #fff;
      }
      nav a {
        color: #fff;
        margin-left: 1rem;
      }
      .content {
        padding: 2rem;
        max-width: 960px;
        margin: 0 auto;
      }
    `,
  ],
})
export class AppComponent {
  title = 'AI-DLC Angular Starter';
}
