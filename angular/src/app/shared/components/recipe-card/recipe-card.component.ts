import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-recipe-card',
  standalone:false,
  templateUrl: './recipe-card.component.html',
  styleUrls: ['./recipe-card.component.scss']
})
export class RecipeCardComponent {
  @Input() recipe!: any; // Accept any recipe type (RecipeDto, RandomRecipeDto, SuggestMeDto)
  @Output() removeFavorite = new EventEmitter<string>();

  @Input() showAddButton: boolean = false;
  @Input() isAdded: boolean = false;
  @Output() addToFavorites = new EventEmitter<string>();

  imageLoaded = false;
  imageError = false;

  onImageLoad(): void {
    this.imageLoaded = true;
  }

  onImageError(event: Event): void {
    this.imageError = true;
    const img = event.target as HTMLImageElement;
    img.src = 'assets/images/fail.jpg';
  }
}
