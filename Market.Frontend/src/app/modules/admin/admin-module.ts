import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {AdminLayoutComponent} from './admin-layout/admin-layout.component';
import {SharedModule} from '../shared/shared-module';
import {AdminHomeComponent} from './admin-home/admin-home.component';
import {LicensePlansComponent} from './license-plans/license-plans.component';
import {LicensePlanUpsertComponent} from './license-plans/license-plan-upsert/license-plan-upsert.component';


@NgModule({
  declarations: [
    AdminLayoutComponent,
    AdminHomeComponent,
    LicensePlansComponent,
    LicensePlanUpsertComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
  ]
})
export class AdminModule { }
