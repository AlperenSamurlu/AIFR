import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { RecipeCrudService } from '@proxy/food/recipe-management';
import { RecipeDto } from '@proxy/food/dtos/models';
import { RecipeStateService } from '../shared/services/recipe-state.service';

@Component({
  selector: 'app-recipe',
  standalone: false,
  templateUrl: './recipe.component.html',
  styleUrls: ['./recipe.component.scss']
})
export class RecipeComponent implements OnInit {
  recipe: RecipeDto | null = null;
  recipeId: string | null = null;
  isFavorite: boolean = false;
  isLoading: boolean = false;
  currentImageIndex: number = 0;

  get currentImageUrl(): string {
    if (this.recipe && this.recipe.recipeImages && this.recipe.recipeImages.length > 0) {
      return this.recipe.recipeImages[this.currentImageIndex]?.imageUrl || 'assets/images/fail.jpg';
    }
    return 'assets/images/fail.jpg';
  }

  constructor(
    private route: ActivatedRoute,
    private recipeCrudService: RecipeCrudService,
    private stateService: RecipeStateService
  ) {}

  ngOnInit(): void {
    window.scrollTo(0, 0);
    
    this.recipeId = this.route.snapshot.paramMap.get('id');
    
    if (this.recipeId) {
      this.loadRecipe(this.recipeId);
      
      // Load favorites first
      this.stateService.loadFavorites();
      
      // Subscribe to global favorites
      this.stateService.favoritedIds$.subscribe(ids => {
        this.isFavorite = ids.includes(this.recipeId || '');
      });
    }
  }

  loadRecipe(id: string): void {
    this.isLoading = true;
    this.recipeCrudService.get(id).subscribe({
      next: (recipe) => {
        this.recipe = recipe;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error loading recipe:', err);
        this.isLoading = false;
      }
    });
  }

  toggleFavorite(): void {
    if (!this.recipeId) return;

    if (this.isFavorite) {
      this.stateService.removeFromFavorites(this.recipeId).subscribe({
        next: () => {
          this.isFavorite = false;
        },
        error: (err) => console.error('Error removing from favorites:', err)
      });
    } else {
      this.stateService.addToFavorites(this.recipeId).subscribe({
        next: () => {
          this.isFavorite = true;
        },
        error: (err) => console.error('Error adding to favorites:', err)
      });
    }
  }

  // Image navigation methods
  previousImage(): void {
    if (this.recipe && this.recipe.recipeImages && this.recipe.recipeImages.length > 0) {
      this.currentImageIndex = 
        (this.currentImageIndex - 1 + this.recipe.recipeImages.length) % this.recipe.recipeImages.length;
    }
  }

  nextImage(): void {
    if (this.recipe && this.recipe.recipeImages && this.recipe.recipeImages.length > 0) {
      this.currentImageIndex = 
        (this.currentImageIndex + 1) % this.recipe.recipeImages.length;
    }
  }

  prevImage(): void {
    this.previousImage();
  }

  onImageError(event: Event): void {
    const img = event.target as HTMLImageElement;
    img.src = 'assets/images/fail.jpg';
  }
}
