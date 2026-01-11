import { Component, OnInit, OnDestroy } from '@angular/core';
import { RecipeSearchService } from 'src/app/proxy/food/recipe-management/recipe-search.service';
import { RecipeSearchDto } from 'src/app/proxy/food/dtos/models';
import { RecipeStateService } from '../shared/services/recipe-state.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-search',
  standalone: false,
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.scss'],
})
export class SearchComponent implements OnInit, OnDestroy {
  query: string = '';
  recipes: RecipeSearchDto[] = [];
  isLoading = false;
  noResults = false;
  selectedIngredients: string[] = [];
  favoritedIds: string[] = [];
  
  private favoritesSubscription?: Subscription;

  constructor(
    private recipeSearchService: RecipeSearchService,
    private stateService: RecipeStateService
  ) {}

  ngOnInit(): void {
    // Load favorites once
    this.stateService.loadFavorites();

    // Subscribe to favorite IDs
    this.favoritesSubscription = this.stateService.favoritedIds$.subscribe(ids => {
      this.favoritedIds = ids;
      console.log('Search component - Updated favorite IDs:', ids);
      console.log('Favorite IDs detail:', JSON.stringify(ids));
    });

    // Restore saved state if exists
    const savedState = this.stateService.getSearchState();
    
    if (savedState) {
      this.recipes = savedState.recipes;
      this.selectedIngredients = savedState.selectedIngredients;
      this.query = savedState.query;
      this.noResults = savedState.recipes.length === 0 && savedState.query !== '';
    }
  }

  ngOnDestroy(): void {
    this.favoritesSubscription?.unsubscribe();
    
    // Save state when leaving component
    this.stateService.setSearchState({
      recipes: this.recipes,
      selectedIngredients: this.selectedIngredients,
      query: this.query
    });
  }

  search(): void {
    if (!this.query.trim()) {
      return;
    }

    this.isLoading = true;
    this.noResults = false;
    this.recipes = [];

    this.recipeSearchService.search({ 
      query: this.query,
      selectedIngredients: this.selectedIngredients
    }).subscribe({
      next: (results) => {
        this.recipes = results;
        this.noResults = results.length === 0;
        this.isLoading = false;
        console.log('Search results:', results.map(r => ({ id: r.id, type: typeof r.id })));
      },
      error: (err) => {
        console.error('Search error:', err);
        this.isLoading = false;
        this.noResults = true;
      },
    });
  }

  onIngredientsSelected(ingredients: string[]): void {
    this.selectedIngredients = ingredients;
  }

  convertToRecipeDto(searchResult: RecipeSearchDto): any {
    return {
      id: searchResult.id,
      title: searchResult.title,
      recipeImages: searchResult.imageUrl ? [{ imageUrl: searchResult.imageUrl }] : []
    };
  }

  addToFavorites(recipeId: string): void {
    this.stateService.addToFavorites(recipeId).subscribe({
      error: (err) => console.error('Error adding to favorites:', err)
    });
  }

  isAdded(recipeId: string | number): boolean {
    const recipeIdStr = String(recipeId).toLowerCase();
    const isInFavorites = this.favoritedIds.some(fav => String(fav).toLowerCase() === recipeIdStr);
    return isInFavorites;
  }
}