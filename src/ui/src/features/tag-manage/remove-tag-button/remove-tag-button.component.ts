import { Component, inject, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { TagApiService } from '../../../entities/user';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-remove-tag-button',
  standalone: true,
  imports: [MatButtonModule, MatIconModule],
  template: `
    <button mat-icon-button color="warn" (click)="remove()">
      <mat-icon>delete</mat-icon>
    </button>
  `,
})
export class RemoveTagButtonComponent {
  readonly skillId = input.required<string>();
  readonly skillName = input.required<string>();
  readonly removed = output<void>();

  private readonly tagApi = inject(TagApiService);
  private readonly dialog = inject(MatDialog);

  protected remove() {
    this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Remove tag', message: `Remove "${this.skillName()}" from your profile?` },
    }).afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.tagApi.removeTag(this.skillId()).subscribe(() => this.removed.emit());
    });
  }
}
