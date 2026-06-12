import { Component, input } from '@angular/core';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { LevelBadgeComponent } from '../../../shared/ui/level-badge/level-badge.component';
import { TagDto } from '../model/user.model';

@Component({
  selector: 'app-tag-chip',
  standalone: true,
  imports: [MatChipsModule, MatIconModule, MatTooltipModule, LevelBadgeComponent],
  styles: [`
    .tag-chip { 
      display: flex; 
      align-items: center; 
      gap: 6px;
      background-color: rgba(0, 0, 0, 0.05);
      padding: 0 6px;
      border-radius: .3rem;
    }
  `],
  template: `
    <span class="tag-chip">
      <span>{{ tag().skillName }}</span>
      <app-level-badge [level]="tag().level" />
      @if (tag().provenance === 'Manual') {
        <mat-icon matTooltip="Manually set" style="font-size:14px; width:14px; height:14px;">edit</mat-icon>
      }
    </span>
  `,
})
export class TagChipComponent {
  readonly tag = input.required<TagDto>();
}
