import { ValidationError } from '../models/Errors/ValidationError';

export const getErrorMessage = (error: unknown): string => {
  if (typeof error === 'object' && error !== null) {
    const validationError = error as ValidationError;
    
    if (validationError.errors) {
      const errorMessages = Object.values(validationError.errors)
        .flat()
        .join('\n');
        
      return errorMessages || validationError.title;
    }
  }
  
  if (error instanceof Error) return error.message;
  if (typeof error === 'string') return error;
  
  return 'An unexpected error occurred';
};

export const getValidationErrorMessage = (error: any): string => {
  if (typeof error === 'object' && error !== null) {
    error = error.response?.data;
    const validationError = error as ValidationError;
    
    if (validationError.errors) {
      const errorMessages = Object.values(validationError.errors)
        .flat()
        .join('\n');
        
      return errorMessages || validationError.title;
    }
  }
  
  if (error instanceof Error) return error.message;
  if (typeof error === 'string') return error;
  
  return 'An unexpected error occurred';
};