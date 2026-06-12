import { TagDto } from '../../user/model/user.model';

export type ProcessingState = 'Queued' | 'Running' | 'Completed' | 'Failed' | 'Cancelled';

export interface AnalysisStatusDto {
  id: string;
  state: ProcessingState;
  completedAt: string | null;
  failureReason: string | null;
  appliedTags: TagDto[];
  startedAt: string | null;
}

export interface ShortAnalysisDto {
  id: string;
  state: ProcessingState;
  dateTime: string | null;
  failureReason: string | null;
}
