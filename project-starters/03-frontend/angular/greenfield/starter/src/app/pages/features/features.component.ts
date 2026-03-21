import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FeatureService, Feature } from '../../services/feature.service';

@Component({
  selector: 'app-features',
  standalone: true,
  imports: [CommonModule],
  template: `
    <h1>Features</h1>

    @if (loading) {
      <p>Loading features…</p>
    }

    @if (error) {
      <p class="error">{{ error }}</p>
    }

    @if (!loading && features.length === 0 && !error) {
      <p>No features found.</p>
    }

    <ul class="feature-list">
      @for (feature of features; track feature.id) {
        <li>
          <strong>{{ feature.name }}</strong>
          <span>{{ feature.description }}</span>
        </li>
      }
    </ul>
  `,
  styles: [
    `
      .feature-list {
        list-style: none;
        padding: 0;
      }
      .feature-list li {
        padding: 0.75rem 1rem;
        border: 1px solid var(--border);
        border-radius: 4px;
        margin-bottom: 0.5rem;
        background: var(--surface);
      }
      .feature-list li strong {
        display: block;
      }
      .error {
        color: #d32f2f;
      }
    `,
  ],
})
export class FeaturesComponent implements OnInit {
  private readonly featureService = inject(FeatureService);

  features: Feature[] = [];
  loading = false;
  error = '';

  ngOnInit(): void {
    this.loading = true;
    this.featureService.getAll().subscribe({
      next: (data) => {
        this.features = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load features.';
        this.loading = false;
        console.error(err);
      },
    });
  }
}
