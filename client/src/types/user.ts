export type User = {
    id: string;
    userName: string;
    email: string;
    token: string;
    imageUrl?: string;
}

export type LoginCreds = {
    email: string;
    password: string;
}

export type RegisterCreds = {
    email: string;
    userName: string;
    password: string;    
    effectiveDate: string;
    expiryDate: string;   
    jobTitle: string
    dateOfBirth: string
    maritalStatus: string
    gender: string
    hireDate: string
    contactNumber: string
    address: string
    salaryType: string   
}

export type EditableUser = {
    user_name: string;
    user_account_status_cv: string
}

export type AppUser = {
    id:                     string;
    user_name:              string;
    user_email:             string;
    effective_dt_tm:        string;
    expiry_dt_tm:           string;
    user_account_status_cv: string;
    last_login_dt_tm:       string;
    last_login_ip:          null;
    imageUrl?:              string;
}

export class UserParams {
  pageNumber = 1;
  pageSize = 10;
  orderBy = 'last_login_dt_tm';
}