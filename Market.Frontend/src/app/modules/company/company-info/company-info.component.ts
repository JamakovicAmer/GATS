import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import {
  CompanyRole,
  GetCurrentCompanyQueryDto,
  UpdateCurrentCompanyCommand
} from '../../../api-services/companies/companies-api.model';
import { CompaniesApiService } from '../../../api-services/companies/companies-api.service';
import { CityLookupDto, LookupItemDto } from '../../../api-services/lookups/lookups-api.model';
import { LookupsApiService } from '../../../api-services/lookups/lookups-api.service';
import { BaseFormComponent } from '../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AppValidators } from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { COMPANY_CONSTRAINTS } from '../../auth/register-company/company-constraints';

/** Typed form. Control names = API field names (PUT /Companies/current). */
interface CompanyInfoForm {
  name: FormControl<string>;
  industryId: FormControl<number | null>;
  employeeCount: FormControl<number | null>;
  foundedYear: FormControl<number | null>;
  cityId: FormControl<number | null>;
  address: FormControl<string>;
  email: FormControl<string>;
  phone: FormControl<string>;
  website: FormControl<string>;
  description: FormControl<string>;
  mission: FormControl<string>;
  vision: FormControl<string>;
}

/**
 * Company data (/company/info). Every member sees it; only the Owner can edit it –
 * for other roles the form is disabled (the API also returns 403 for them).
 * The role comes from GET /Companies/current (database), not from the token.
 */
@Component({
  selector: 'app-company-info',
  standalone: false,
  templateUrl: './company-info.component.html',
  styleUrl: './company-info.component.scss'
})
export class CompanyInfoComponent
  extends BaseFormComponent<GetCurrentCompanyQueryDto, FormGroup<CompanyInfoForm>>
  implements OnInit
{
  private companiesApi = inject(CompaniesApiService);
  private lookupsApi = inject(LookupsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly limits = COMPANY_CONSTRAINTS;
  protected readonly maxFoundedYear = new Date().getFullYear();

  industries: LookupItemDto[] = [];
  cities: CityLookupDto[] = [];

  get canEdit(): boolean {
    return this.model?.myRole === CompanyRole.Owner;
  }

  ngOnInit(): void {
    this.form = this.createForm();
    this.initForm(true);
  }

  retry(): void {
    this.loadData();
  }

  protected loadData(): void {
    this.startLoading();

    forkJoin({ company: this.companiesApi.getCurrent(), lookups: this.lookupsApi.getAll() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ company, lookups }) => {
          this.industries = lookups.industries;
          this.cities = lookups.cities;
          this.model = company;
          this.form.reset({
            name: company.name,
            industryId: company.industryId,
            employeeCount: company.employeeCount,
            foundedYear: company.foundedYear,
            cityId: company.cityId,
            address: company.address,
            email: company.email,
            phone: company.phone ?? '',
            website: company.website ?? '',
            description: company.description ?? '',
            mission: company.mission ?? '',
            vision: company.vision ?? ''
          });
          if (this.canEdit) {
            this.form.enable();
          } else {
            this.form.disable();
          }
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  protected save(): void {
    if (this.isLoading || !this.canEdit) {
      return;
    }

    const value = this.form.getRawValue();
    const command: UpdateCurrentCompanyCommand = {
      name: value.name.trim(),
      industryId: value.industryId!,
      employeeCount: Number(value.employeeCount),
      // empty number field → null
      foundedYear: value.foundedYear == null || String(value.foundedYear) === '' ? null : Number(value.foundedYear),
      cityId: value.cityId!,
      address: value.address.trim(),
      email: value.email.trim(),
      phone: value.phone.trim() || null,
      website: value.website.trim() || null,
      description: value.description.trim() || null,
      mission: value.mission.trim() || null,
      vision: value.vision.trim() || null
    };

    this.startLoading();
    this.companiesApi.updateCurrent(command).subscribe({
      next: () => {
        this.stopLoading();
        this.form.markAsPristine();
        this.toaster.success(this.translate.instant('COMPANY.INFO.SAVED'));
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }

  private createForm(): FormGroup<CompanyInfoForm> {
    const l = this.limits;
    return new FormGroup<CompanyInfoForm>({
      name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(l.nameMaxLength)] }),
      industryId: new FormControl<number | null>(null, { validators: [Validators.required] }),
      employeeCount: new FormControl<number | null>(null, {
        validators: [Validators.required, Validators.min(l.minEmployeeCount), Validators.max(l.maxEmployeeCount), AppValidators.integer]
      }),
      foundedYear: new FormControl<number | null>(null, {
        validators: [Validators.min(l.minFoundedYear), Validators.max(this.maxFoundedYear), AppValidators.integer]
      }),
      cityId: new FormControl<number | null>(null, { validators: [Validators.required] }),
      address: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(l.addressMaxLength)] }),
      email: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.email, Validators.maxLength(l.emailMaxLength)]
      }),
      phone: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(l.phoneMaxLength), AppValidators.phone] }),
      website: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(l.websiteMaxLength), AppValidators.absoluteHttpUrl]
      }),
      description: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(l.descriptionMaxLength)] }),
      mission: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(l.missionMaxLength)] }),
      vision: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(l.visionMaxLength)] })
    });
  }
}
