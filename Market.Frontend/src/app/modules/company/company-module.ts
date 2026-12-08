import { NgModule } from '@angular/core';

import { CompanyRoutingModule } from './company-routing-module';
import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';
import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyHomeComponent } from './company-home/company-home.component';
import { CompanyInfoComponent } from './company-info/company-info.component';

/**
 * Company area (/company/...): pages for members of the active company.
 * Lazy loaded (see app-routing-module.ts).
 */
@NgModule({
  declarations: [
    CompanyLayoutComponent,
    CompanyHomeComponent,
    CompanyInfoComponent
  ],
  imports: [
    SharedModule,
    CompanyRoutingModule,
    // "My profile" (/company/profile) – same page as /client/profile
    AccountModule
  ]
})
export class CompanyModule { }
