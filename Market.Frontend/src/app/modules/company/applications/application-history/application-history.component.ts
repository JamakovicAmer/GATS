import { Component, DestroyRef, inject, Input, OnChanges } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslateService } from '@ngx-translate/core';
import { StageHistoryDto } from '../../../../api-services/applications/applications-api.model';
import { ApplicationsApiService } from '../../../../api-services/applications/applications-api.service';
import { PipelineStageType } from '../../../../api-services/pipeline-stages/pipeline-stages-api.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/** Stage history on the application page: the application itself, then every move with the member and the time. */
@Component({
  selector: 'app-application-history',
  standalone: false,
  templateUrl: './application-history.component.html',
  styleUrl: './application-history.component.scss'
})
export class ApplicationHistoryComponent implements OnChanges {
  private api = inject(ApplicationsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  @Input({ required: true }) applicationId!: number;
  /** The parent changes it after a decision, so the history loads again */
  @Input() version = 0;

  rows: StageHistoryDto[] = [];

  ngOnChanges(): void {
    this.api
      .getHistory(this.applicationId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (rows) => (this.rows = rows),
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }

  /** System stages are translated; custom stages keep the name the company gave them */
  stageName(name: string | null, type: PipelineStageType | null): string {
    if (type === null) {
      return '';
    }
    return type === PipelineStageType.Custom ? (name ?? '') : this.translate.instant('PIPELINE.SYSTEM.' + type);
  }
}
