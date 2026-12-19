export type Guid = `${string}-${string}-${string}-${string}-${string}`;

export type ParameterlessAction = () => void;

export type ErrorProps =
  | {
    isError: true;
    error: Error;
  }
  | {
    isError: false;
    error?: null;
  };

export interface Page<T> {
  pageNumber: number;
  pageSize: number;
  items: T[];
  totalItems: number;
};
