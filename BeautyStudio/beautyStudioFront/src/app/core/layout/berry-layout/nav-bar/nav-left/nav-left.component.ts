import { Component, output } from '@angular/core';

@Component({
  selector: 'app-nav-left',
  templateUrl: './nav-left.component.html',
  styleUrl: './nav-left.component.scss',
})
export class NavLeftComponent {
  NavCollapsedMob = output();

  navCollapsedMob() {
    this.NavCollapsedMob.emit();
  }
}
