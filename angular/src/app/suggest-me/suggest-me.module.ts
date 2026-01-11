import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SuggestMeRoutingModule } from './suggest-me-routing.module';
import { SuggestMeComponent } from './suggest-me.component';
import { SharedModule } from '../shared/shared.module';

@NgModule({
  declarations: [
    SuggestMeComponent
  ],
  imports: [
    CommonModule,
    SuggestMeRoutingModule,
    SharedModule
  ]
})
export class SuggestMeModule { }
