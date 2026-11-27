import { BaseModel } from "../base-model";

export type Role = 'Admin' | 'User' | 'Guest';

export class UserModel extends BaseModel<UserModel> {
  idUser!: number;
  username!: string;
  name!: string;
  email?: string;
  role?: Role;
  token?: string;

  get avatarInitial(): string {
    return this.username ? this.username.charAt(0).toUpperCase() : 'U';
  }
}

export class UserCredentialsModel extends BaseModel<UserCredentialsModel> {
  username!: string;
  password!: string;

  // get isValid(): boolean {
  //   return !!(this.username?.trim() && this.password?.trim());
  // }
}

export type ValidateCredentialsResult = 'Success' | 'InvalidUserPassword' | 'TooManyTries' | 'Inactive' | 'Error';
export interface AuthResponse extends UserModel {
  result: ValidateCredentialsResult;
  token: string;
}
