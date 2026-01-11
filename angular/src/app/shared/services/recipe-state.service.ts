import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { UserFavoriteRecipeService } from '@proxy/food';
import { ConfigStateService } from '@abp/ng.core';

export interface ExploreState {
  recipes: any[];
  selectedIngredients: string[];
}

export interface SearchState {
  recipes: any[];
  selectedIngredients: string[];
  query: string;
}

export interface SuggestMeState {
  recipes: any[];
  selectedIngredients: string[];
}

export interface FavoriteChange {
  recipeId: string;
  isFavorite: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class RecipeStateService {
  private exploreState: ExploreState | null = null;
  private searchState: SearchState | null = null;
  private suggestMeState: SuggestMeState | null = null;

  private favoritedIdsSubject = new BehaviorSubject<string[]>([]);
  public favoritedIds$ = this.favoritedIdsSubject.asObservable();
  private isLoadingFavorites = false;
  private favoritesLoaded = false;

  private favoriteChangeSubject = new BehaviorSubject<FavoriteChange | null>(null);
  public favoriteChanges$ = this.favoriteChangeSubject.asObservable();

  constructor(
    private favoriteService: UserFavoriteRecipeService,
    private configState: ConfigStateService
  ) {}

  // Load favorites from backend (only once)
  loadFavorites(): void {
    if (this.isLoadingFavorites || this.favoritesLoaded) {
      return;
    }

    const userId = this.configState.getOne('currentUser')?.id;
    if (!userId) return;

    this.isLoadingFavorites = true;
    this.favoriteService.getByUserId(userId).subscribe({
      next: (favorites) => {
       // console.log('Raw favorites from API:', favorites);
        
        const ids = favorites.map(f => {
          const recipeId = (f as any).recipeId || (f as any).recipe?.id || f.id;
          return String(recipeId).toLowerCase();
        });
        
        this.favoritedIdsSubject.next(ids);
        this.isLoadingFavorites = false;
        this.favoritesLoaded = true;
       // console.log('Loaded recipe IDs from favorites:', ids);
      },
      error: (err) => {
        console.error('Error loading favorites:', err);
        this.isLoadingFavorites = false;
      }
    });
  }

  reloadFavorites(): void {
    this.favoritesLoaded = false;
    this.isLoadingFavorites = false;
    this.loadFavorites();
  }

  getFavoriteIds(): string[] {
    return this.favoritedIdsSubject.value;
  }

  // Add to favorites
  addToFavorites(recipeId: string | number): Observable<void> {
    const userId = this.configState.getOne('currentUser')?.id;
    if (!userId) throw new Error('User not logged in');

    const recipeIdStr = String(recipeId).toLowerCase();

    return new Observable(observer => {
      this.favoriteService.addToFavorites(userId, String(recipeId)).subscribe({
        next: () => {
          const currentIds = this.favoritedIdsSubject.value;
          if (!currentIds.includes(recipeIdStr)) {
            this.favoritedIdsSubject.next([...currentIds, recipeIdStr]);
          }
          this.notifyFavoriteChange(recipeIdStr, true);
          //console.log('Added to favorites:', recipeIdStr);
          observer.next(undefined);
          observer.complete();
        },
        error: (err) => {
          observer.error(err);
        }
      });
    });
  }

  // Remove from favorites
  removeFromFavorites(recipeId: string | number): Observable<void> {
    const userId = this.configState.getOne('currentUser')?.id;
    if (!userId) throw new Error('User not logged in');

    const recipeIdStr = String(recipeId).toLowerCase();

    return new Observable(observer => {
      this.favoriteService.removeFromFavorites(userId, String(recipeId)).subscribe({
        next: () => {
          const currentIds = this.favoritedIdsSubject.value;
          this.favoritedIdsSubject.next(currentIds.filter(id => id !== recipeIdStr));
          this.notifyFavoriteChange(recipeIdStr, false);
          //console.log('Removed from favorites:', recipeIdStr);
          observer.next(undefined);
          observer.complete();
        },
        error: (err) => {
          observer.error(err);
        }
      });
    });
  }

  notifyFavoriteChange(recipeId: string, isFavorite: boolean): void {
    this.favoriteChangeSubject.next({ recipeId, isFavorite });
  }

  // Explore State
  setExploreState(state: ExploreState): void {
    this.exploreState = state;
  }

  getExploreState(): ExploreState | null {
    return this.exploreState;
  }

  clearExploreState(): void {
    this.exploreState = null;
  }

  // Search State
  setSearchState(state: SearchState): void {
    this.searchState = state;
  }

  getSearchState(): SearchState | null {
    return this.searchState;
  }

  clearSearchState(): void {
    this.searchState = null;
  }

  // Suggest Me State
  setSuggestMeState(state: SuggestMeState): void {
    this.suggestMeState = state;
  }

  getSuggestMeState(): SuggestMeState | null {
    return this.suggestMeState;
  }

  clearSuggestMeState(): void {
    this.suggestMeState = null;
  }
}
