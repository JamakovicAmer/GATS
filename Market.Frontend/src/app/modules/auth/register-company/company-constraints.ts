/**
 * Field limits of a company – the same as CompanyEntity.Constraints on the backend.
 */
export const COMPANY_CONSTRAINTS = {
  nameMaxLength: 150,
  addressMaxLength: 200,
  emailMaxLength: 200,
  phoneMaxLength: 30,
  websiteMaxLength: 300,
  minEmployeeCount: 1,
  maxEmployeeCount: 1_000_000,
  minFoundedYear: 1800,
  descriptionMaxLength: 4000,
  missionMaxLength: 1000,
  visionMaxLength: 1000
} as const;
