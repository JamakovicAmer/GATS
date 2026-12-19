import { Component, computed, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, filter, map, Observable, switchMap, tap } from 'rxjs';
import { CompanyRole } from '../../../api-services/companies/companies-api.model';
import {
  GetPublishingStatusQueryDto,
  JobPostStatus,
  ListJobPostsQueryDto,
  ListJobPostsRequest
} from '../../../api-services/job-posts/job-posts-api.model';
import { JobPostsApiService } from '../../../api-services/job-posts/job-posts-api.service';
import { CityLookupDto, LookupItemDto } from '../../../api-services/lookups/lookups-api.model';
import { LookupsApiService } from '../../../api-services/lookups/lookups-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { currencyLabel } from '../../../core/locale/currency-label';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

/**
 * Job posts of the active company (/company/jobs): search, filters (status, city, category), paging and
 * delete of a draft with a confirmation dialog. Owner and Recruiter can add and edit; a Viewer only reads.
 */
@Component({
  selector: 'app-job-posts',
  standalone: false,
  templateUrl: './job-posts.component.html',
  styleUrl: './job-posts.component.scss'
})
export class JobPostsComponent
  extends BaseListPagedComponent<ListJobPostsQueryDto, ListJobPostsRequest>
  implements OnInit
{
  private api = inject(JobPostsApiService);
  private lookupsApi = inject(LookupsApiService);
  private auth = inject(AuthFacadeService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly JobPostStatus = JobPostStatus;
  protected readonly statuses = [JobPostStatus.Draft, JobPostStatus.Published, JobPostStatus.Closed, JobPostStatus.Archived];
  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;

  /** Owner and Recruiter manage job posts (the backend checks the role again) */
  readonly canManage = computed(() => {
    const role = this.auth.companyRole();
    return role === CompanyRole.Owner || role === CompanyRole.Recruiter;
  });

  readonly displayedColumns = ['title', 'status', 'city', 'salary', 'positions', 'deadline', 'createdBy', 'actions'];

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly statusControl = new FormControl<JobPostStatus | null>(null);
  readonly cityControl = new FormControl<number | null>(null);
  readonly categoryControl = new FormControl<number | null>(null);

  readonly isOwner = computed(() => this.auth.companyRole() === CompanyRole.Owner);

  /** license usage shown above the list; null until loaded */
  publishing: GetPublishingStatusQueryDto | null = null;

  cities: CityLookupDto[] = [];
  categories: LookupItemDto[] = [];

  constructor() {
    super();
    this.request = new ListJobPostsRequest();
  }

  ngOnInit(): void {
    this.initList();

    this.lookupsApi
      .getAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (lookups) => {
          this.cities = lookups.cities;
          this.categories = lookups.jobCategories;
        },
        // the list works without the filter options
        error: () => {}
      });

    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((search) => {
        this.request.search = search || null;
        this.goToFirstPage();
      });

    this.statusControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((status) => {
      this.request.status = status;
      this.goToFirstPage();
    });

    this.cityControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((cityId) => {
      this.request.cityId = cityId;
      this.goToFirstPage();
    });

    this.categoryControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((categoryId) => {
      this.request.jobCategoryId = categoryId;
      this.goToFirstPage();
    });
  }

  protected loadPagedData(): void {
    this.startLoading();
    this.loadPublishingStatus();

    this.api
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  /** Closed and archived posts cannot be changed (the backend returns 409) */
  canEdit(post: ListJobPostsQueryDto): boolean {
    return this.canManage() && (post.status === JobPostStatus.Draft || post.status === JobPostStatus.Published);
  }

  onDelete(post: ListJobPostsQueryDto): void {
    this.dialogHelper
      .confirmDelete(post.title, 'JOB_POSTS.DELETE_CONFIRM')
      .pipe(
        filter((result) => result?.button === DialogButton.DELETE),
        tap(() => this.startLoading()),
        switchMap(() => this.api.delete(post.id))
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('JOB_POSTS.DELETED'));
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  /** Publish, close or archive after a confirmation; the server checks that the step is allowed */
  changeStatus(post: ListJobPostsQueryDto, action: 'publish' | 'close' | 'archive'): void {
    const key = action.toUpperCase();
    const requests: Record<typeof action, () => Observable<void>> = {
      publish: () => this.api.publish(post.id),
      close: () => this.api.close(post.id),
      archive: () => this.api.archive(post.id)
    };

    this.dialogHelper
      .confirm(`JOB_POSTS.ACTIONS.${key}_TITLE`, `JOB_POSTS.ACTIONS.${key}_CONFIRM`, { name: post.title })
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        tap(() => this.startLoading()),
        switchMap(() => requests[action]())
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant(`JOB_POSTS.ACTIONS.${key}_DONE`));
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  private loadPublishingStatus(): void {
    this.api
      .getPublishingStatus()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (status) => (this.publishing = status),
        // the list works without it; the server still checks the license when publishing
        error: () => (this.publishing = null)
      });
  }

  /** Public link of a published post (the candidate page is /jobs/{token}) */
  publicUrl(post: ListJobPostsQueryDto): string {
    return `${window.location.origin}/jobs/${post.publicToken}`;
  }

  copyPublicLink(post: ListJobPostsQueryDto): void {
    navigator.clipboard
      .writeText(this.publicUrl(post))
      .then(() => this.toaster.success(this.translate.instant('JOB_POSTS.LINK_COPIED')))
      .catch(() => this.toaster.error(this.publicUrl(post)));
  }

  private goToFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
