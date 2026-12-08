import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminHomeComponent } from './admin-home/admin-home.component';
import { LicensePlansComponent } from './license-plans/license-plans.component';
import { LicensePlanUpsertComponent } from './license-plans/license-plan-upsert/license-plan-upsert.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // HOME (work in progress placeholder)
      {
        path: '',
        component: AdminHomeComponent,
        pathMatch: 'full',
      },

      // LICENSE PLANS
      { path: 'license-plans', component: LicensePlansComponent },
      { path: 'license-plans/add', component: LicensePlanUpsertComponent },
      { path: 'license-plans/:id/edit', component: LicensePlanUpsertComponent },

      // unknown admin routes → /admin
      {
        path: '**',
        redirectTo: '',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
