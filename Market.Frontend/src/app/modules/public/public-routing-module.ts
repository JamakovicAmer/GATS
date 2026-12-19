import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PublicLayoutComponent } from './public-layout/public-layout.component';
import { LandingComponent } from './landing/landing.component';
import { ConverterComponent } from './converter/converter.component';
import { JobDetailComponent } from './job-detail/job-detail.component';
import { JobSearchComponent } from './job-search/job-search.component';
import { JobApplyComponent } from './job-apply/job-apply.component';

const routes: Routes = [
  {
    path: '',
    component: PublicLayoutComponent,
    // children are rendered in the <router-outlet> inside PublicLayoutComponent
    children: [
      {
        path: '',
        component: LandingComponent
      },
      {
        path: 'converter',
        component: ConverterComponent
      },
      {
        path: 'jobs',
        component: JobSearchComponent
      },
      // public job page; the link uses the random token, not the Id
      {
        path: 'jobs/:token',
        component: JobDetailComponent
      },
      // application without an account
      {
        path: 'jobs/:token/apply',
        component: JobApplyComponent
      },

      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicRoutingModule {}
