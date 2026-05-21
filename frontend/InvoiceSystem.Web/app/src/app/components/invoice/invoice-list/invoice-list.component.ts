import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Subscription } from 'rxjs';
import { InvoiceResponseDTO } from '../../../interfaces/invoice';
import { InvoiceService } from '../../../services/invoice.service';
import { SignalrService } from '../../../services/signalr.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-invoice-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './invoice-list.component.html',
  styleUrl: './invoice-list.component.css'
})
export class InvoiceListComponent {
  private invoiceService = inject(InvoiceService);
  private signalRService = inject(SignalrService);
  private router = inject(Router);
  private toastr = inject(ToastrService);

  invoices: InvoiceResponseDTO[] = [];
  isLoading = false;
  searchTerm = '';
  currentPage = 1;
  pageSize = 10;
  totalPages = 0;
  totalCount = 0;
  private signalRSub!: Subscription;

  ngOnInit(): void {
    this.loadInvoices();
    this.signalRService.startConnection();
    this.signalRSub = this.signalRService.invoiceRefresh$.subscribe(() => {
      this.loadInvoices();
    });
  }

  ngOnDestroy(): void {
    this.signalRSub?.unsubscribe();
    this.signalRService.stopConnection();
  }

loadInvoices(): void {
  this.isLoading = true;

  this.invoiceService
    .getAll(this.currentPage, this.pageSize, this.searchTerm)
    .subscribe({
      next: (data) => {
        this.invoices = data.invoices;
        this.totalPages = data.totalPages;
        this.totalCount = data.totalCount;
        this.isLoading = false;
      },
      error: () => {
        this.toastr.error('Failed to load invoices', 'Error');
        this.isLoading = false;
      }
    });
}

  search(): void {
    this.currentPage = 1;
    this.loadInvoices();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) return;
    this.currentPage = page;
    this.loadInvoices();
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }
  createInvoice(): void {
    this.router.navigate(['/invoices/create']);
  }

  editInvoice(id: string): void {
    this.router.navigate(['/invoices/edit', id]);
  }

  deleteInvoice(id: string): void {
    if (!confirm('Are you sure you want to delete this invoice?')) return;

    this.invoiceService.delete(id).subscribe({
      next: () => {
        this.toastr.success('Invoice deleted successfully', 'Success');
        this.loadInvoices();
      },
      error: () => {
        this.toastr.error('Failed to delete invoice', 'Error');
      }
    });
  }

  get startIndex(): number {
    return (this.currentPage - 1) * this.pageSize + 1;
  }

  get endIndex(): number {
    return Math.min(this.currentPage * this.pageSize, this.totalCount);
  }
  
  formatDate(date: string): string {
    return new Date(date).toLocaleDateString('en-GB');
  }
}
