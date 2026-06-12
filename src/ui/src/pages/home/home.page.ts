import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [RouterLink, MatButtonModule],
  template: `
    <div style="max-width:600px; margin: 64px auto; text-align:center;">
      <h1>TagRefiner</h1>
      <p>Find candidates by skill and proficiency level. Upload your resume to get your skills automatically recognised.</p>
      <div style="display:flex; gap:16px; justify-content:center; margin-top:32px;">
        <a mat-raised-button color="primary" routerLink="/register">Get started</a>
        <a mat-stroked-button routerLink="/search">Search candidates</a>
      </div>
    </div>
  `,
})
export class HomePageComponent {}
