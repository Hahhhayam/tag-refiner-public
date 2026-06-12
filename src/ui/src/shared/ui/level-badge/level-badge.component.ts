import { Component, input } from '@angular/core';
import { MatChipsModule } from '@angular/material/chips';
import { Level } from '../../utils/level.utils';

const COLOR: Record<Level, string> = {
  Junior: '#1565c0',
  Middle: '#2e7d32',
  Senior: '#e65100',
  Expert: '#b71c1c',
};

@Component({
  selector: 'app-level-badge',
  standalone: true,
  imports: [MatChipsModule],
  template: `
    <div [style.background-color]="color()">
      {{ level()[0].toUpperCase() }}
    </div>
  `,
  styles: [`
    div {
      color: #fff;
      font-size: .75rem;
      padding: .5rem;
      border-radius: .3rem;
    }
    `]
})
export class LevelBadgeComponent {
  readonly level = input.required<Level>();
  readonly color = () => COLOR[this.level()];
}
