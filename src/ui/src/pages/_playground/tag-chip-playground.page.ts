import { Component } from '@angular/core';
import { TagChipComponent } from '../../entities/user/ui/tag-chip.component';
import { TagDto } from '../../entities/user/model/user.model';

const MOCK_TAGS: TagDto[] = [
  { skillId: '1', skillName: 'TypeScript', level: 'Expert', provenance: 'Manual' },
  { skillId: '2', skillName: 'Angular', level: 'Senior', provenance: 'Auto' },
  { skillId: '3', skillName: 'C#', level: 'Middle', provenance: 'Manual' },
  { skillId: '4', skillName: 'Docker', level: 'Junior', provenance: 'Auto' },
  { skillId: '5', skillName: 'Kubernetes', level: 'Senior', provenance: 'Manual' },
  { skillId: '6', skillName: 'SQL', level: 'Expert', provenance: 'Auto' },
];

@Component({
  selector: 'app-tag-chip-playground-page',
  standalone: true,
  imports: [TagChipComponent],
  template: `
    <div style="max-width: 640px; margin: 48px auto; display: flex; flex-direction: column; gap: 16px;">
      <h2>Tag chip playground</h2>
      <div style="display: flex; flex-wrap: wrap; gap: 12px;">
        @for (tag of tags; track tag.skillId) {
          <app-tag-chip [tag]="tag" />
        }
      </div>
    </div>
  `,
})
export class TagChipPlaygroundPageComponent {
  readonly tags = MOCK_TAGS;
}
