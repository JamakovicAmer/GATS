import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyHomeComponent } from './company-home/company-home.component';
import { CompanyInfoComponent } from './company-info/company-info.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';

// Routes under /company (guard in app-routing-module.ts: user with an active company).
// Pages for some roles only add myAuthGuard with myAuthData({ companyRoles: [...] }).
const routes: Routes = [
  {
    path: '',
    component: CompanyLayoutComponent,
    children: [
      { path: '', component: CompanyHomeComponent, pathMatch: 'full' },
      // every member can see it; only the Owner can edit (the form is read-only for others)
      { path: 'info', component: CompanyInfoComponent },
      { path: 'profile', component: MyProfileComponent },
      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CompanyRoutingModule { }
