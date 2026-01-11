import { Component, OnInit, OnDestroy } from '@angular/core';
import { SuggestMeService } from '@proxy/food';
import { SuggestMeDto } from '@proxy/food/dtos/models';
import { RecipeStateService } from '../shared/services/recipe-state.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-suggest-me',
  standalone: false,
  templateUrl: './suggest-me.component.html',
  styleUrls: ['./suggest-me.component.scss']
})
export class SuggestMeComponent implements OnInit, OnDestroy {
  recipes: SuggestMeDto[] = [];
  favoritedIds: string[] = [];
  selectedIngredients: string[] = [];
  isLoading = false;

  private favoritesSubscription?: Subscription;

  constructor(
    private suggestMeService: SuggestMeService,
    private stateService: RecipeStateService
  ) {}

  ngOnInit(): void {
    // Load favorites once
    this.stateService.loadFavorites();

    // Subscribe to favorite IDs
    this.favoritesSubscription = this.stateService.favoritedIds$.subscribe(ids => {
      this.favoritedIds = ids;
    });

    const savedState = this.stateService.getSuggestMeState();
    
    if (savedState) {
      this.recipes = savedState.recipes;
      this.selectedIngredients = savedState.selectedIngredients;
    } else {
       this.loadRecommendations();
    }
  }

  ngOnDestroy(): void {
    this.favoritesSubscription?.unsubscribe();
    
    this.stateService.setSuggestMeState({
      recipes: this.recipes,
      selectedIngredients: this.selectedIngredients
    });
  }

  loadRecommendations(): void {
    this.isLoading = true;
    this.suggestMeService.getPersonalizedRecommendations({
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
