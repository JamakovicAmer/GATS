export interface CurrentUserDto {
  userId: number;
  email: string;
  /** platform administrator */
  isAdmin: boolean;
  tokenVersion: number;
}
