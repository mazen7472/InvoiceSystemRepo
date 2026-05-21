export interface InvoiceItemDTO {
  productId: string;
  productName: string;
  quantity: number;
  price: number;
  discount: number;
  tax: number;
  total: number;
}

export interface CreateInvoiceItemDTO {
  productId: string;
  quantity: number;
  price: number;
  discount: number;
  tax: number;
  total: number;
}

export interface CreateInvoiceDTO {
  serial: string;
  note?: string;
  date: string;
  customerId: string;
  storeId: string;
  invoiceItems: CreateInvoiceItemDTO[];
}

export interface InvoiceResponseDTO {
  id: string;
  serial: string;
  note?: string;
  date: string;
  customerId: string;
  customerName: string;
  storeId: string;
  storeName: string;
  totalPrice: number;
  invoiceItems: InvoiceItemDTO[];
}
export interface PaginatedInvoiceResponseDTO {
  invoices: InvoiceResponseDTO[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}