import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { UserApiService, PublicProfileDto } from '../../entities/user';
import { ProfileCardComponent } from '../../widgets/profile-card/profile-card.component';
import { TagListReadonlyComponent } from '../../widgets/tag-list-readonly/tag-list-readonly.component';

@Component({
  selector: 'app-public-profile-page',
  standalone: true,
  imports: [ProfileCardComponent, TagListReadonlyComponent],
  styles: [`.page { max-width: 800px; margin: 32px auto; padding: 0 16px; }`],
  template: `
    @if (profile()) {
      <div class="page">
        <app-profile-card [profile]="profile()!" [editable]="false" />
        <div style="margin-top: 24px;">
          <h3>Skills</h3>
          <app-tag-list-readonly [tags]="profile()!.tags" />
        </div>
      </div>
    }
  `,
})
export class PublicProfilePageComponent implements OnInit {
  private readonly api = inject(UserApiService);
  private readonly route = inject(ActivatedRoute);

  protected readonly profile = signal<PublicProfileDto | null>(null);

  ngOnInit() {
    const userId = this.route.snapshot.paramMap.get('userId')!;
    this.api.getPublicProfile(userId).subscribe(p => this.profile.set(p));
  }
}
