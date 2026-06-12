import { Component, inject, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { BaseProfileDto, ContactLinkDto } from '../../entities/user';
import { EditDisplayNameComponent } from '../../features/profile-edit/edit-display-name/edit-display-name.component';
import { EditAvatarComponent } from '../../features/profile-edit/edit-avatar/edit-avatar.component';
import { AddContactLinkComponent } from '../../features/profile-edit/add-contact-link/add-contact-link.component';
import { RemoveContactLinkComponent } from '../../features/profile-edit/remove-contact-link/remove-contact-link.component';
import { iconFor } from '../../shared/utils/contact-link.utils';

@Component({
  selector: 'app-profile-card',
  standalone: true,
  imports: [
    MatCardModule, MatButtonModule, MatIconModule, MatListModule,
    RemoveContactLinkComponent,
  ],
  styles: [`
    .avatar { width: 80px; height: 80px; border-radius: 50%; object-fit: cover; }
    .link-row { display: flex; align-items: center; gap: 8px; }
  `],
  template: `
    <mat-card>
      <mat-card-content>
        <div style="display:flex; align-items:center; gap:16px; margin-bottom:12px;">
          @if (profile().avatarUrl) {
            <img class="avatar" [src]="profile().avatarUrl" alt="avatar" />
          }
          @if (editable()) {
            <button mat-icon-button (click)="editAvatar()"><mat-icon>photo_camera</mat-icon></button>
          }

          <div>
            <h2 style="margin:0">{{ profile().displayName }}</h2>
            @if (editable()) {
              <button mat-icon-button (click)="editName()"><mat-icon>edit</mat-icon></button>
            }
          </div>
        </div>

        <mat-list>
          @for (link of profile().contactLinks; track link.value) {
            <mat-list-item>
              <div class="link-row">
                <mat-icon>{{ iconFor(link.kind) }}</mat-icon>
                <span>{{ link.value }}</span>
                @if (editable()) {
                  <app-remove-contact-link [link]="link" (removed)="changed.emit()" />
                }
              </div>
            </mat-list-item>
          }
        </mat-list>

        @if (editable()) {
          <button mat-button (click)="addLink()">
            <mat-icon>add</mat-icon> Add contact link
          </button>
        }
      </mat-card-content>
    </mat-card>
  `,
})
export class ProfileCardComponent {
  readonly profile = input.required<BaseProfileDto>();
  readonly editable = input<boolean>(false);
  readonly changed = output<void>();

  private readonly dialog = inject(MatDialog);

  protected iconFor = iconFor;

  protected editName() {
    this.dialog.open(EditDisplayNameComponent, { data: this.profile().displayName })
      .afterClosed().subscribe(saved => { if (saved) this.changed.emit(); });
  }

  protected editAvatar() {
    this.dialog.open(EditAvatarComponent, { data: this.profile().avatarUrl })
      .afterClosed().subscribe(saved => { if (saved) this.changed.emit(); });
  }

  protected addLink() {
    this.dialog.open(AddContactLinkComponent)
      .afterClosed().subscribe(saved => { if (saved) this.changed.emit(); });
  }
}
