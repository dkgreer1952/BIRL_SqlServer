declare module 'search_lib' {
    export function GoodReads(title: string, AuthorName: string): Promise<void>;
    export function WikiName(AuthorName: string): Promise<void>;
    export function BookSearch(title: string, AuthorName: string): Promise<void>;
}