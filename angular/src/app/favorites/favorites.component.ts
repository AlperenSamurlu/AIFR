import { Component, OnInit } from '@angular/core';
import { UserFavoriteRecipeService } from '@proxy/food';
import { RecipeCrudService } from '@proxy/food/recipe-management';


import { RecipeDto, UserFavoriteRecipeDto } from '@proxy/food/dtos/models';
import { ConfigStateService } from '@abp/ng.core';

@Component({
  selector: 'app-favorites',
  standalone: false,
  templateUrl: './favorites.component.html',
  styleUrls: ['./favorites.component.scss']
})
export class FavoritesComponent implements OnInit {
  favoriteRecipes: RecipeDto[] = [];

  constructor(
    private favoriteService: UserFavoriteRecipeService,
    private recipeService: RecipeCrudService,
    private configState: ConfigStateService
  ) {}

  async ngOnInit(): Promise<void> {
    const userId = this.configState.getOne('currentUser')?.id;
    if (!userId) {
      console.warn("No login.");
      return;
    }

    const favorites = await this.favoriteService.getByUserId(userId).toPromise();

    const recipePromises = favorites.map(fav =>
      this.recipeService.get(fav.recipeId).toPromise()
    );

    this.favoriteRecipes = await Promise.all(recipePromises);
  }

  removeFromFavorites(recipeId: string): void {
    const userId = this.configState.getOne('currentUser')?.id;
  
    if (!userId) {
      console.warn("No user session.");
      return;
    }
  
    this.favoriteService.removeFromFavorites(userId, recipeId).subscribe({
      next: () => {
        this.favoriteRecipes = this.favoriteRecipes.filter(r => r.id !== recipeId);
        console.log('Removed from favorites:', recipeId);
      },
      error: (err) => console.error('Removal from favorites error:', err)
    });
  }
  
}
