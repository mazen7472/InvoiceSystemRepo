export interface Customer {
  id: string;
  name: string;
  phoneNumber?: string;
  address?: string;
  email?: string;
}

export interface CreateCustomerDTO {
  name: string;
  phoneNumber?: string;
  address?: string;
  email?: string;
}