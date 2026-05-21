import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { InvoiceResponseDTO, CreateInvoiceDTO, PaginatedInvoiceResponseDTO } from '../interfaces/invoice';

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {
  
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Invoice`;

getAll(page: number = 1, pageSize: number = 10, search: string = '') {
  return this.http.get<PaginatedInvoiceResponseDTO>(
    `${this.apiUrl}?page=${page}&pageSize=${pageSize}&search=${search}`
  );
}
  getById(id: string): Observable<InvoiceResponseDTO> {
    return this.http.get<InvoiceResponseDTO>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateInvoiceDTO): Observable<InvoiceResponseDTO> {
    return this.http.post<InvoiceResponseDTO>(this.apiUrl, dto);
  }

  update(id: string, dto: CreateInvoiceDTO): Observable<InvoiceResponseDTO> {
    return this.http.put<InvoiceResponseDTO>(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
