import {NgModule} from '@angular/core';

import {PublicRoutingModule} from './public-routing-module';
import {PublicLayoutComponent} from './public-layout/public-layout.component';
import {LandingComponent} from './landing/landing.component';
import {SharedModule} from '../shared/shared-module';
import {ConverterComponent} from './converter/converter.component';
import {JobDetailComponent} from './job-detail/job-detail.component';


@NgModule({
  declarations: [
    PublicLayoutComponent,
    LandingComponent,
    ConverterComponent,
    JobDetailComponent
  ],
  imports: [
    SharedModule,
    PublicRoutingModule,
  ]
})
export class PublicModule { }
