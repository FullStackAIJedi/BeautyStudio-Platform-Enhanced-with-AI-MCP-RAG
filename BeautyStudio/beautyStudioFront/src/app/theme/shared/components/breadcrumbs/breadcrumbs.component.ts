import {
  Component,
  inject,
  input,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
} from '@angular/core';

import { NavigationEnd, Router, RouterModule, Event } from '@angular/router';

import {
  NavigationItem,
  NavigationItems,
} from '../../../../core/layout/berry-layout/navigation/navigation';
import { SHARED_IMPORTS } from '../../shared.module';

interface titleType {
  url: string | boolean | any | undefined;
  title: string;
  breadcrumbs: unknown;
  type: string;
}

@Component({
  selector: 'app-breadcrumb',
  imports: [...SHARED_IMPORTS, RouterModule],
  templateUrl: './breadcrumbs.component.html',
  styleUrl: './breadcrumbs.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BreadcrumbComponent {
  private route = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  type = input<string>('icon');

  navigations: NavigationItem[];
  breadcrumbList: Array<string> = [];
  navigationList!: titleType[];

  constructor() {
    this.navigations = NavigationItems;
    this.setBreadcrumb();
  }

  setBreadcrumb() {
    this.route.events.subscribe((router: Event) => {
      if (router instanceof NavigationEnd) {
        const activeLink = router.url;
        const breadcrumbList = this.filterNavigation(this.navigations, activeLink);
        this.navigationList = breadcrumbList.splice(-2);
        this.cdr.markForCheck();
      }
    });
  }

  filterNavigation(navItems: NavigationItem[], activeLink: string): titleType[] {
    for (const navItem of navItems) {
      if (navItem.type === 'item' && 'url' in navItem && navItem.url === activeLink) {
        return [
          {
            url: 'url' in navItem ? navItem.url : false,
            title: navItem.title,
            breadcrumbs: 'breadcrumbs' in navItem ? navItem.breadcrumbs : true,
            type: navItem.type,
          },
        ];
      }
      if ((navItem.type === 'group' || navItem.type === 'collapse') && 'children' in navItem) {
        const breadcrumbList = this.filterNavigation(navItem.children!, activeLink);

        if (breadcrumbList.length > 0) {
          breadcrumbList.unshift({
            url: 'url' in navItem ? navItem.url : false,
            title: navItem.title,
            breadcrumbs: 'breadcrumbs' in navItem ? navItem.breadcrumbs : true,
            type: navItem.type,
          });
          return breadcrumbList;
        }
      }
    }
    return [];
  }
}
