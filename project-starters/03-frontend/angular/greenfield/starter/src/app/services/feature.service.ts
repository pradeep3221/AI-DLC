import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@env/environment';

export interface Feature {
  id: string;
  name: string;
  description: string;
}

@Injectable({ providedIn: 'root' })
export class FeatureService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/v1/features`;

  getAll(): Observable<Feature[]> {
    return this.http.get<Feature[]>(this.baseUrl);
  }

  getById(id: string): Observable<Feature> {
    return this.http.get<Feature>(`${this.baseUrl}/${id}`);
  }

  create(feature: Omit<Feature, 'id'>): Observable<Feature> {
    return this.http.post<Feature>(this.baseUrl, feature);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
