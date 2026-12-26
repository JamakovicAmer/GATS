import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyHomeComponent } from './company-home/company-home.component';
import { CompanyInfoComponent } from './company-info/company-info.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { LicensePlansPageComponent } from './license-plans/license-plans-page.component';
import { PaymentsComponent } from './payments/payments.component';
import { CompanySettingsComponent } from './company-settings/company-settings.component';
import { JobPostsComponent } from './job-posts/job-posts.component';
import { JobPostUpsertComponent } from './job-posts/job-post-upsert/job-post-upsert.component';
import { JobPipelineComponent } from './job-posts/job-pipeline/job-pipeline.component';
import { JobBoardComponent } from './job-posts/job-board/job-board.component';
import { ApplicationDetailComponent } from './applications/application-detail/application-detail.component';
import { myAuthData, myAuthGuard } from '../../core/guards/my-auth-guard';
import { CompanyRole } from '../../api-services/companies/companies-api.model';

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
      // every member sees the list; Owner and Recruiter add and edit (the backend checks the role again)
      { path: 'jobs', component: JobPostsComponent },
      // every member sees the stages; changes are shown to Owner and Recruiter only
      { path: 'jobs/:id/stages', component: JobPipelineComponent },
      // Kanban board; every member sees it, Owner and Recruiter move the cards
      { path: 'jobs/:id/board', component: JobBoardComponent },
      // one application: applicant data, CV download
      { path: 'applications/:id', component: ApplicationDetailComponent },
      {
        path: 'jobs/add',
        component: JobPostUpsertComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, companyRoles: [CompanyRole.Owner, CompanyRole.Recruiter] })
      },
      {
        path: 'jobs/:id/edit',
        component: JobPostUpsertComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, companyRoles: [CompanyRole.Owner, CompanyRole.Recruiter] })
      },
      // licenses are managed by the owner only (the backend checks the role again)
      {
        path: 'plans',
        component: LicensePlansPageComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, companyRoles: [CompanyRole.Owner] })
      },
      {
        path: 'payments',
        component: PaymentsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, companyRoles: [CompanyRole.Owner] })
      },
      {
        path: 'settings',
        component: CompanySettingsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, companyRoles: [CompanyRole.Owner] })
      },
      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CompanyRoutingModule { }
