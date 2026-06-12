import { Component, input } from '@angular/core';
import { MatChipsModule } from '@angular/material/chips';
import { TagDto } from '../../entities/user';
import { TagChipComponent } from '../../entities/user/ui/tag-chip.component';

@Component({
  selector: 'app-tag-list-readonly',
  standalone: true,
  imports: [MatChipsModule, TagChipComponent],
  styles: [`.chips { display: flex; flex-wrap: wrap; gap: 8px; }`],
  template: `
    <div class="chips">
      @for (tag of tags(); track tag.skillId) {
        <app-tag-chip [tag]="tag" />
      }
      @empty {
        <span style="color: #888">No tags</span>
      }
    </div>
  `,
})
export class TagListReadonlyComponent {
  readonly tags = input<TagDto[]>([]);
}
