import { Component, inject } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Customer } from '../../../interfaces/customer';
import { Product } from '../../../interfaces/product';
import { Store } from '../../../interfaces/store';
import { CustomerService } from '../../../services/customer.service';
import { InvoiceService } from '../../../services/invoice.service';
import { ProductService } from '../../../services/product.service';
import { StoreService } from '../../../services/store.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-invoice-form',
  standalone: true,
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './invoice-form.component.html',
  styleUrl: './invoice-form.component.css'
})
export class InvoiceFormComponent {
 private fb = inject(FormBuilder);
  private invoiceService = inject(InvoiceService);
  private customerService = inject(CustomerService);
  private storeService = inject(StoreService);
  private productService = inject(ProductService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toastr = inject(ToastrService);

  isLoading = false;
  isEditMode = false;
  invoiceId: string | null = null;

  customers: Customer[] = [];
  stores: Store[] = [];
  products: Product[] = [];

  invoiceForm: FormGroup = this.fb.group({
    serial: ['', Validators.required],
    note: [''],
    date: ['', Validators.required],
    customerId: ['', Validators.required],
    storeId: ['', Validators.required],
    invoiceItems: this.fb.array([])
  });

  get invoiceItems(): FormArray {
    return this.invoiceForm.get('invoiceItems') as FormArray;
  }

  get serial() { return this.invoiceForm.get('serial'); }
  get date() { return this.invoiceForm.get('date'); }
  get customerId() { return this.invoiceForm.get('customerId'); }
  get storeId() { return this.invoiceForm.get('storeId'); }

ngOnInit(): void {
    this.loadDropdowns();
    this.invoiceId = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!this.invoiceId;

    if (this.isEditMode && this.invoiceId) {
      this.loadInvoice(this.invoiceId);
    } else {
      this.invoiceForm.patchValue({
        date: new Date().toISOString().split('T')[0],
        serial: 'INV-' + Date.now()
      });
      this.addItem();
    }
  }

  loadDropdowns(): void {
    this.customerService.getAll().subscribe(data => this.customers = data);
    this.storeService.getAll().subscribe(data => this.stores = data);
    this.productService.getAll().subscribe(data => this.products = data);
  }

  loadInvoice(id: string): void {
    this.isLoading = true;
    this.invoiceService.getById(id).subscribe({
      next: (invoice) => {
        this.invoiceForm.patchValue({
          serial: invoice.serial,
          note: invoice.note,
          date: new Date(invoice.date).toISOString().split('T')[0],
          customerId: invoice.customerId,
          storeId: invoice.storeId
        });

        invoice.invoiceItems.forEach(item => {
          this.invoiceItems.push(this.fb.group({
            productId: [item.productId, Validators.required],
            quantity: [item.quantity, [Validators.required, Validators.min(1)]],
            price: [item.price, [Validators.required, Validators.min(0)]],
            discount: [item.discount, [Validators.min(0)]],
            tax: [item.tax, [Validators.min(0)]],
            total: [item.total]
          }));
        });

        this.isLoading = false;
      },
      error: () => {
        this.toastr.error('Failed to load invoice', 'Error');
        this.isLoading = false;
      }
    });
  }

  addItem(): void {
    this.invoiceItems.push(this.fb.group({
      productId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      price: [0, [Validators.required, Validators.min(0)]],
      discount: [0, [Validators.min(0)]],
      tax: [0, [Validators.min(0)]],
      total: [0]
    }));
  }

  removeItem(index: number): void {
    if (this.invoiceItems.length > 1) {
      this.invoiceItems.removeAt(index);
    } else {
      this.toastr.warning('Invoice must have at least one item', 'Warning');
    }
  }

  calculateTotal(index: number): void {
    const item = this.invoiceItems.at(index);
    const quantity = item.get('quantity')?.value || 0;
    const price = item.get('price')?.value || 0;
    const discount = item.get('discount')?.value || 0;
    const tax = item.get('tax')?.value || 0;

    const subtotal = quantity * price;
    const discountAmount = (subtotal * discount) / 100;
    const taxAmount = ((subtotal - discountAmount) * tax) / 100;
    const total = subtotal - discountAmount + taxAmount;

    item.get('total')?.setValue(parseFloat(total.toFixed(2)));
  }

  onProductChange(index: number): void {
    const item = this.invoiceItems.at(index);
    const productId = item.get('productId')?.value;
    const product = this.products.find(p => p.id === productId);

    if (product) {
      item.get('price')?.setValue(product.price);
      this.calculateTotal(index);
    }
  }

  getTotalPrice(): number {
    return this.invoiceItems.controls.reduce((sum, item) => {
      return sum + (item.get('total')?.value || 0);
    }, 0);
  }

  onSubmit(): void {
    if (this.invoiceForm.invalid) {
      this.invoiceForm.markAllAsTouched();
      this.toastr.warning('Please fill all required fields', 'Warning');
      return;
    }

    this.isLoading = true;
    const dto = this.invoiceForm.value;

    if (this.isEditMode && this.invoiceId) {
      this.invoiceService.update(this.invoiceId, dto).subscribe({
        next: () => {
          this.toastr.success('Invoice updated successfully', 'Success');
          this.router.navigate(['/invoices']);
        },
        error: (err) => {
          this.toastr.error(err.error || 'Failed to update invoice', 'Error');
          this.isLoading = false;
        }
      });
    } else {
      this.invoiceService.create(dto).subscribe({
        next: () => {
          this.toastr.success('Invoice created successfully', 'Success');
          this.router.navigate(['/invoices']);
        },
        error: (err) => {
          this.toastr.error(err.error || 'Failed to create invoice', 'Error');
          this.isLoading = false;
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/invoices']);
  }
}
