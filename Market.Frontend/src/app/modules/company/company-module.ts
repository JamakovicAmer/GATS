import { DragDropModule } from '@angular/cdk/drag-drop';
import { NgModule } from '@angular/core';

import { CompanyRoutingModule } from './company-routing-module';
import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';
import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyHomeComponent } from './company-home/company-home.component';
import { CompanyInfoComponent } from './company-info/company-info.component';
import { LicensePlansPageComponent } from './license-plans/license-plans-page.component';
import { PaymentsComponent } from './payments/payments.component';
import { JobPostsComponent } from './job-posts/job-posts.component';
import { JobPostUpsertComponent } from './job-posts/job-post-upsert/job-post-upsert.component';
import { JobPipelineComponent } from './job-posts/job-pipeline/job-pipeline.component';
import { JobBoardComponent } from './job-posts/job-board/job-board.component';
import { ApplicationDetailComponent } from './applications/application-detail/application-detail.component';
import { ApplicationNotesComponent } from './applications/application-notes/application-notes.component';
import { ApplicationRatingComponent } from './applications/application-rating/application-rating.component';
import { ApplicationHistoryComponent } from './applications/application-history/application-history.component';
import { CompanySettingsComponent } from './company-settings/company-settings.component';

/**
 * Company area (/company/...): pages for members of the active company.
 * Lazy loaded (see app-routing-module.ts).
 */
@NgModule({
  declarations: [
    CompanyLayoutComponent,
    CompanyHomeComponent,
    CompanyInfoComponent,
    LicensePlansPageComponent,
    PaymentsComponent,
    JobPostsComponent,
    JobPostUpsertComponent,
    JobPipelineComponent,
    JobBoardComponent,
    ApplicationDetailComponent,
    ApplicationNotesComponent,
    ApplicationRatingComponent,
    ApplicationHistoryComponent,
    CompanySettingsComponent
  ],
  imports: [
    SharedModule,
    // Kanban board (drag and drop of applications)
    DragDropModule,
    CompanyRoutingModule,
    // "My profile" (/company/profile) – same page as /client/profile
    AccountModule
  ]
})
export class CompanyModule { }
