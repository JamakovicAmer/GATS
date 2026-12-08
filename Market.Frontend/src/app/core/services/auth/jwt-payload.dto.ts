// payload kako dolazi iz JWT-a
export interface JwtPayloadDto {
  sub: string;
  email: string;
  is_admin: string;
  /** active company (missing for users without a company) */
  company_id?: string;
  /** role in the active company: "Owner" | "Recruiter" | "Viewer" */
  company_role?: string;
  ver: string;
  iat: number;
  exp: number;
  aud: string;
  iss: string;
}
