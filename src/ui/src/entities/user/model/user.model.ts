import { Level } from '../../../shared/utils/level.utils';
import { ContactLinkKind } from '../../../shared/utils/contact-link.utils';
import { ShortAnalysisDto } from '../../resume-analysis';

export interface TagDto {
  skillId: string;
  skillName: string;
  level: Level;
  provenance: 'Auto' | 'Manual';
}

export interface ContactLinkDto {
  kind: ContactLinkKind;
  value: string;
}

export interface BaseProfileDto {
  userId: string;
  displayName: string;
  avatarUrl: string | null;
  contactLinks: ContactLinkDto[];
  resumeText: string | null;
  tags: TagDto[];
}

export interface ProfileDto extends BaseProfileDto {
  analysis: ShortAnalysisDto | null;
}

export interface PublicProfileDto extends BaseProfileDto {}

// Shape returned by candidate search — a lighter summary than the full public
// profile (no contact links / résumé text), matching the backend's CandidateSummaryDto.
export interface CandidateSummaryDto {
  userId: string;
  displayName: string;
  avatarUrl: string | null;
  tags: TagDto[];
}
