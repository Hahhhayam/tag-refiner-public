import { inject, Injectable, OnDestroy } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject, Observable, filter, shareReplay } from 'rxjs';
import { API_URL } from '../../../shared/api/api-url.token';
import { AuthService } from '../../../shared/auth/auth.service';
import { ProcessingState } from '../model/analysis.model';
import { TagDto } from '../../user';

export interface AnalysisStateChangedDto {
  analysisId: string;
  state: ProcessingState;
  startedAt: string | null;
  completedAt: string | null;
  failureReason: string | null;
}

export interface SkillSuggestedDto {
  analysisId: string;
  tag: TagDto;
}

@Injectable({ providedIn: 'root' })
export class AnalysisHubService implements OnDestroy {
  private readonly apiUrl = inject(API_URL);
  private readonly auth = inject(AuthService);

  private connection: signalR.HubConnection | null = null;
  private startPromise: Promise<void> | null = null;

  private stateChanged$ = new Subject<AnalysisStateChangedDto>();
  private analysisObservables = new Map<string, Observable<AnalysisStateChangedDto>>();

  private tagSuggested$ = new Subject<SkillSuggestedDto>();
  private tagSuggestionObservables = new Map<string, Observable<SkillSuggestedDto>>();

  private ensureConnected(): Promise<void> {
    if (this.startPromise) return this.startPromise;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.apiUrl}/hubs/analysis`, {
        accessTokenFactory: () => this.auth.accessToken() ?? '',
      })
      .withAutomaticReconnect()
      .build();

    this.connection.on('AnalysisStateChanged', (dto: AnalysisStateChangedDto) => {
      this.stateChanged$.next(dto);
    });

    this.connection.on('AnalysisSkillSuggested', (dto: SkillSuggestedDto) => {
      this.tagSuggested$.next(dto);
    });

    this.startPromise = this.connection.start().catch(err => {
      console.error('SignalR connection failed:', err);
      this.startPromise = null;
    });

    return this.startPromise;
  }

  joinAnalysis(analysisId: string)
    : { state: Observable<AnalysisStateChangedDto>, suggestions: Observable<SkillSuggestedDto> } {
    const state = this.scopedStream(this.stateChanged$, this.analysisObservables, analysisId);
    const suggestions = this.scopedStream(this.tagSuggested$, this.tagSuggestionObservables, analysisId);

    this.ensureConnected().then(() => {
      this.connection?.invoke('JoinAnalysis', analysisId);
    });

    return { state, suggestions };
  }

  async leaveAnalysis(analysisId: string): Promise<void> {
    if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) return;
    await this.connection.invoke('LeaveAnalysis', analysisId);
    this.analysisObservables.delete(analysisId);
    this.tagSuggestionObservables.delete(analysisId);
  }

  ngOnDestroy() {
    this.connection?.stop();
    this.stateChanged$.complete();
    this.tagSuggested$.complete();
  }

  private scopedStream<T extends { analysisId: string }>(
    source$: Observable<T>,
    cache: Map<string, Observable<T>>,
    analysisId: string
  ): Observable<T> {
    if (!cache.has(analysisId)) {
      cache.set(
        analysisId,
        source$.pipe(
          filter(dto => dto.analysisId === analysisId),
          shareReplay({ bufferSize: 0, refCount: true })
        )
      );
    }

    return cache.get(analysisId)!;
  }
}
