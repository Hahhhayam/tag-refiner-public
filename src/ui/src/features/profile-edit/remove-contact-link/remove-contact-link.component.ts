import { Component, inject, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { UserApiService } from '../../../entities/user';
import { ContactLinkDto } from '../../../entities/user/model/user.model';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-remove-contact-link',
  standalone: true,
  imports: [MatButtonModule, MatIconModule],
  template: `
    <button mat-icon-button color="warn" (click)="remove()">
      <mat-icon>delete</mat-icon>
    </button>
  `,
})
export class RemoveContactLinkComponent {
  readonly link = input.required<ContactLinkDto>();
  readonly removed = output<void>();

  private readonly api = inject(UserApiService);
  private readonly dialog = inject(MatDialog);

  protected remove() {
    this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Remove link', message: `Remove ${this.link().kind} link?` },
    }).afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.api.removeContactLink(this.link().kind, this.link().value)
        .subscribe(() => this.removed.emit());
    });
  }
}
