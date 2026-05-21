export interface Product {
  id: string;
  name: string;
  price: number;
}

export interface CreateProductDTO {
  name: string;
  price: number;
}