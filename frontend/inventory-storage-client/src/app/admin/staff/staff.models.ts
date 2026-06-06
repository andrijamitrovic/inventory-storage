export interface Staff {
  id: string;
  fullName: string;
  email: string;
}

export interface CreateStaffRequest {
  fullName: string;
  email: string;
  password: string;
}