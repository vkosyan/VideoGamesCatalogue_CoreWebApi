# prompts.md

## API Questions
- How to use Postman with my API?
- What is the correct JSON for CreateGame?

## Angular Setup
- How to set API base URL in Angular?
  1. Open or create `src/environments/environment.ts` and `src/environments/environment.prod.ts` in your Angular project.
  2. Add an `apiUrl` property:
     ```typescript
     export const environment = {
     production: false,
     apiUrl: 'https://localhost:7282/api' // Use your ASP.NET Core API URL
   };
     3. In your Angular services, import and use the value:
     ```typescript
     import { environment } from '../../environments/environment';
   // Use environment.apiUrl for HTTP requests
     ```