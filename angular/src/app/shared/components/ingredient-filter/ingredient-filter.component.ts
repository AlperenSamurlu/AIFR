import { Component, EventEmitter, OnDestroy, Output, Input, OnChanges, SimpleChanges } from '@angular/core';
import { IngredientDetailService } from '@proxy/food';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

@Component({
  selector: 'app-ingredient-filter',
  standalone: false,
  templateUrl: './ingredient-filter.component.html',
  styleUrl: './ingredient-filter.component.scss'
})
export class IngredientFilterComponent implements OnDestroy, OnChanges {
  @Input() initialSelectedIngredients: string[] = [];
  @Output() ingredientsSelected = new EventEmitter<string[]>();
  
  ingredients: string[] = [];
  selectedIngredients: string[] = [];
  isLoading = false;
  searchQuery: string = '';
  isWaitingForDebounce = false;
  
  private searchSubject = new Subject<string>();

  constructor(private ingredientDetailService: IngredientDetailService) {
    this.searchSubject.pipe(
      debounceTime(2000),
      distinctUntilChanged()
    ).subscribe(query => {
      this.isWaitingForDebounce = false;
      this.isLoading = true;
      this.performSearch(query);
    });
  }

  ngOnDestroy(): void {
    this.searchSubject.complete();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['initialSelectedIngredients'] && changes['initialSelectedIngredients'].currentValue) {
      this.selectedIngredients = [...changes['initialSelectedIngredients'].currentValue];
    }
  }

  onSearchQueryChange(): void {
    if (!this.searchQuery.trim() || this.searchQuery.trim().length < 2) {
      this.isLoading = false;
      this.isWaitingForDebounce = false;
      this.ingredients = [];
      return;
    }
    
    this.isWaitingForDebounce = true;
    this.searchSubject.next(this.searchQuery);
  }

  private performSearch(query: string): void {
    if (!query.trim() || query.trim().length < 2) {
      this.ingredients = [];
      this.isLoading = false;
      return;
    }

    this.ingredientDetailService.searchIngredients(query, 20).subscribe({
      next: (res) => {
        this.ingredients = res || [];
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error searching ingredients:', err);
        this.isLoading = false;
      }
    });
  }

  toggleIngredient(ingredient: string): void {
    const index = this.selectedIngredients.indexOf(ingredient);
    if (index > -1) {
      this.selectedIngredients.splice(index, 1);
    } else {
      this.selectedIngredients.push(ingredient);
    }
    this.ingredientsSelected.emit(this.selectedIngredients);
  }

  isSelected(ingredient: string): boolean {
    return this.selectedIngredients.includes(ingredient);
  }

  clearSelection(): void {
    this.selectedIngredients = [];
    this.ingredientsSelected.emit(this.selectedIngredients);
  }

  removeSelectedIngredient(ingredient: string): void {
    this.toggleIngredient(ingredient);
  }
}
