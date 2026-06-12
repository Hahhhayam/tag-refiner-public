import { Component, inject, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { TagDto } from '../../entities/user';
import { TagChipComponent } from '../../entities/user/ui/tag-chip.component';
import { AddTagDialogComponent } from '../../features/tag-manage/add-tag-dialog/add-tag-dialog.component';
import { ChangeLevelDialogComponent } from '../../features/tag-manage/change-level-dialog/change-level-dialog.component';
import { RemoveTagButtonComponent } from '../../features/tag-manage/remove-tag-button/remove-tag-button.component';

@Component({
  selector: 'app-tag-list',
  standalone: true,
  imports: [
    MatListModule, MatButtonModule, MatIconModule,
    TagChipComponent, RemoveTagButtonComponent,
  ],
  styles: [`
    .tag-row { display: flex; align-items: center; justify-content: space-between; }
    .tag-actions { display: flex; gap: 4px; }
  `],
  template: `
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px;">
      <h3>Skills</h3>
      <button mat-button color="primary" (click)="openAdd()">
        <mat-icon>add</mat-icon> Add tag
      </button>
    </div>

    <mat-list>
      @for (tag of tags(); track tag.skillId) {
        <mat-list-item>
          <div class="tag-row">
            <app-tag-chip [tag]="tag" />
            <div class="tag-actions">
              <button mat-icon-button (click)="openChangeLevel(tag)">
                <mat-icon>edit</mat-icon>
              </button>
              <app-remove-tag-button
                [skillId]="tag.skillId"
                [skillName]="tag.skillName"
                (removed)="changed.emit()" />
            </div>
          </div>
        </mat-list-item>
      }
      @empty {
        <mat-list-item>No tags yet.</mat-list-item>
      }
    </mat-list>
  `,
})
export class TagListComponent {
  readonly tags = input<TagDto[]>([]);
  readonly changed = output<void>();

  private readonly dialog = inject(MatDialog);

  protected openAdd() {
    this.dialog.open(AddTagDialogComponent)
      .afterClosed()
      .subscribe(saved => { if (saved) this.changed.emit(); });
  }

  protected openChangeLevel(tag: TagDto) {
    this.dialog.open(ChangeLevelDialogComponent, { data: tag })
      .afterClosed()
      .subscribe(saved => { if (saved) this.changed.emit(); });
  }
}
