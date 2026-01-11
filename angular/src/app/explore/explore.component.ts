import { Component, OnInit, OnDestroy } from '@angular/core';
import { UserFavoriteRecipeService } from '@proxy/food';
import { RandomRecipeDto } from '@proxy/food/dtos/models';
import { ConfigStateService } from '@abp/ng.core';
import { RecipeRecommendationService } from '@proxy/food/recipe-management';
import { RecipeStateService } from '../shared/services/recipe-state.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-explore',
  standalone: false,
  templateUrl: './explore.component.html',
  styleUrls: ['./explore.component.scss']
})
export class ExploreComponent implements OnInit, OnDestroy {
  recipes: RandomRecipeDto[] = [];
  favoritedIds: string[] = [];
  selectedIngredients: string[] = [];
  isLoading = false;

  private favoritesSubscription?: Subscription;

  constructor(
    private recipeRecommendationService: RecipeRecommendationService,
    private stateService: RecipeStateService
  ) {}

  ngOnInit(): void {
    // Load favorites once
    this.stateService.loadFavorites();

    // Subscribe to favorite IDs
    this.favoritesSubscription = this.stateService.favoritedIds$.subscribe(ids => {
      this.favoritedIds = ids;
    });

    // Check if we have saved state
    const savedState = this.stateService.getExploreState();
    
    if (savedState) {
      this.recipes = savedState.recipes;
      this.selectedIngredients = savedState.selectedIngredients;
    } else {
      this.loadRecipes();
    }
  }

  ngOnDestroy(): void {
    this.favoritesSubscription?.unsubscribe();
    
    // Save state when leaving component
    this.stateService.setExploreState({
      recipes: this.recipes,
      selectedIngredients: this.selectedIngredients
    });
  }

  loadRecipes(): void {
    this.isLoading = true;
    this.recipeRecommendationService.getRandomRecipes({ 
      selectedIngredients: this.selectedIngredients 
    }).subscribe({
      next: (res) => {
        this.recipes = res;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error loading recipes:', err);
        this.isLoading = false;
      }
    });
  }

  onIngredientsSelected(ingredients: string[]): void {
    this.selectedIngredients = ingredients;
  }

  addToFavorites(recipeId: string): void {
    this.stateService.addToFavorites(recipeId).subscribe({
      error: (err) => console.error('Error adding to favorites:', err)
    });
  }
}
