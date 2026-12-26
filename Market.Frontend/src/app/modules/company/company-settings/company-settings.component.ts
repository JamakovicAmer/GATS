import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import {
  GetCompanySettingsQueryDto,
  UpdateCompanySettingsCommand
} from '../../../api-services/companies/companies-api.model';
import { CompaniesApiService } from '../../../api-services/companies/companies-api.service';
import { ListCurrenciesQueryDto } from '../../../api-services/currencies/currencies-api.model';
import { CurrenciesApiService } from '../../../api-services/currencies/currencies-api.service';
import { BaseFormComponent } from '../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { currencyLabel } from '../../../core/locale/currency-label';
import { ToasterService } from '../../../core/services/toaster.service';

/** Same limit as CompanySettingsEntity.Constraints.EmailTemplateMaxLength */
const TEMPLATE_MAX_LENGTH = 4000;

/** Typed form. Control names = API field names (PUT /Companies/settings). */
interface CompanySettingsForm {
  defaultCurrencyId: FormControl<number | null>;
  applicationReceivedEmailTemplate: FormControl<string>;
  hiredEmailTemplate: FormControl<string>;
  rejectedEmailTemplate: FormControl<string>;
}

type TemplateField = 'applicationReceivedEmailTemplate' | 'hiredEmailTemplate' | 'rejectedEmailTemplate';

/**
 * Company settings (/company/settings, Owner only): default currency of new job posts
 * and the texts of the emails candidates get.
 */
@Component({
  selector: 'app-company-settings',
  standalone: false,
  templateUrl: './company-settings.component.html',
  styleUrl: './company-settings.component.scss'
})
export class CompanySettingsComponent
  extends BaseFormComponent<GetCompanySettingsQueryDto, FormGroup<CompanySettingsForm>>
  implements OnInit
{
  private companiesApi = inject(CompaniesApiService);
  private currenciesApi = inject(CurrenciesApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly currencyLabel = currencyLabel;
  protected readonly templateMaxLength = TEMPLATE_MAX_LENGTH;

  currencies: ListCurrenciesQueryDto[] = [];

  /** The three templates, in the order they are shown */
  readonly templates: { field: TemplateField; label: string }[] = [
    { field: 'applicationReceivedEmailTemplate', label: 'COMPANY.SETTINGS.TEMPLATE_RECEIVED' },
    { field: 'hiredEmailTemplate', label: 'COMPANY.SETTINGS.TEMPLATE_HIRED' },
    { field: 'rejectedEmailTemplate', label: 'COMPANY.SETTINGS.TEMPLATE_REJECTED' }
  ];

  ngOnInit(): void {
    this.form = this.createForm();
    this.initForm(true);
  }

  retry(): void {
    this.loadData();
  }

  /** Puts the default text back into the field; saving is still up to the owner */
  restoreDefault(field: TemplateField): void {
    if (!this.model) {
      return;
    }
    const defaults: Record<TemplateField, string> = {
      applicationReceivedEmailTemplate: this.model.defaultApplicationReceivedEmailTemplate,
      hiredEmailTemplate: this.model.defaultHiredEmailTemplate,
      rejectedEmailTemplate: this.model.defaultRejectedEmailTemplate
    };
    const control = this.form.controls[field];
    control.setValue(defaults[field]);
    control.markAsDirty();
  }

  protected loadData(): void {
    this.startLoading();
    forkJoin({ settings: this.companiesApi.getSettings(), currencies: this.currenciesApi.list() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ settings, currencies }) => {
          this.currencies = currencies;
          this.model = settings;
          this.form.reset({
            defaultCurrencyId: settings.defaultCurrencyId,
            applicationReceivedEmailTemplate: settings.applicationReceivedEmailTemplate,
            hiredEmailTemplate: settings.hiredEmailTemplate,
            rejectedEmailTemplate: settings.rejectedEmailTemplate
          });
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  protected save(): void {
    if (this.isLoading) {
      return;
    }
    const value = this.form.getRawValue();
    const command: UpdateCompanySettingsCommand = {
      defaultCurrencyId: value.defaultCurrencyId!,
      applicationReceivedEmailTemplate: value.applicationReceivedEmailTemplate,
      hiredEmailTemplate: value.hiredEmailTemplate,
      rejectedEmailTemplate: value.rejectedEmailTemplate
    };

    this.startLoading();
    this.companiesApi.updateSettings(command).subscribe({
      next: () => {
        this.stopLoading();
        this.form.markAsPristine();
        this.toaster.success(this.translate.instant('COMPANY.SETTINGS.SAVED'));
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }

  private createForm(): FormGroup<CompanySettingsForm> {
    const template = () =>
      new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(TEMPLATE_MAX_LENGTH)]
      });

    return new FormGroup<CompanySettingsForm>({
      defaultCurrencyId: new FormControl<number | null>(null, { validators: [Validators.required] }),
      applicationReceivedEmailTemplate: template(),
      hiredEmailTemplate: template(),
      rejectedEmailTemplate: template()
    });
  }
}
