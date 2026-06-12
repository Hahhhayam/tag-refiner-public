import { Component, input } from '@angular/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-loading-overlay',
  standalone: true,
  imports: [MatProgressSpinnerModule],
  styles: [`
    .overlay {
      position: absolute;
      inset: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      background: rgba(255,255,255,0.6);
      z-index: 10;
    }
  `],
  template: `
    @if (loading()) {
      <div class="overlay">
        <mat-spinner diameter="48" />
      </div>
    }
  `,
})
export class LoadingOverlayComponent {
  readonly loading = input<boolean>(false);
}
