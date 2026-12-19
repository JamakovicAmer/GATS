import { Component, Input } from '@angular/core';
import { currencyLabel } from '../../../../core/locale/currency-label';

/**
 * Salary range as text: "2.300 do 2.700 KM", "od 2.300 KM" or "do 2.700 KM" (words come from i18n SALARY.*).
 * Shows nothing when both amounts are missing.
 */
@Component({
  selector: 'app-salary-range',
  standalone: false,
  template: `
    @if (min != null && max != null) {
      {{ 'SALARY.RANGE' | translate: { min: (min | number: '1.0-2'), max: (max | number: '1.0-2'), currency: label } }}
    } @else if (min != null) {
      {{ 'SALARY.FROM' | translate: { min: (min | number: '1.0-2'), currency: label } }}
    } @else if (max != null) {
      {{ 'SALARY.UP_TO' | translate: { max: (max | number: '1.0-2'), currency: label } }}
    }
  `
})
export class SalaryRangeComponent {
  @Input() min: number | null | undefined = null;
  @Input() max: number | null | undefined = null;
  @Input() currencyCode: string | null | undefined = null;

  get label(): string {
    return currencyLabel(this.currencyCode ?? '');
  }
}
