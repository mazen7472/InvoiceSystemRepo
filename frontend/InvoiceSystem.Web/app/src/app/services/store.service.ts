import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Store, CreateStoreDTO } from '../interfaces/store';

@Injectable({
  providedIn: 'root'
})
export class StoreService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Store`;

  getAll(): Observable<Store[]> {
    return this.http.get<Store[]>(this.apiUrl);
  }

  getById(id: string): Observable<Store> {
    return this.http.get<Store>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateStoreDTO): Observable<Store> {
    return this.http.post<Store>(this.apiUrl, dto);
  }

  update(id: string, dto: CreateStoreDTO): Observable<Store> {
    return this.http.put<Store>(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
