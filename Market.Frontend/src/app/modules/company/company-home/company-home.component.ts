import { Component, inject } from '@angular/core';
import { CompanyRole } from '../../../api-services/companies/companies-api.model';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';

/**
 * Start page of the company area (/company). The dashboard with numbers comes in a later issue.
 */
@Component({
  selector: 'app-company-home',
  standalone: false,
  templateUrl: './company-home.component.html',
  styleUrl: './company-home.component.scss'
})
export class CompanyHomeComponent {
  protected currentUser = inject(CurrentUserService);
  protected readonly CompanyRole = CompanyRole;
}
