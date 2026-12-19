import {NgModule} from '@angular/core';

import {PublicRoutingModule} from './public-routing-module';
import {PublicLayoutComponent} from './public-layout/public-layout.component';
import {LandingComponent} from './landing/landing.component';
import {SharedModule} from '../shared/shared-module';
import {ConverterComponent} from './converter/converter.component';
import {JobDetailComponent} from './job-detail/job-detail.component';
import {JobSearchComponent} from './job-search/job-search.component';
import {JobApplyComponent} from './job-apply/job-apply.component';


@NgModule({
  declarations: [
    PublicLayoutComponent,
    LandingComponent,
    ConverterComponent,
    JobDetailComponent,
    JobSearchComponent,
    JobApplyComponent
  ],
  imports: [
    SharedModule,
    PublicRoutingModule,
  ]
})
export class PublicModule { }
