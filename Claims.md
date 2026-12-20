# Claims

This document describes how claims currently work in ThetaCat Fun, with a focus on catalog access.

## Overview

- Authentication issues a JWT containing user identity and access claims.
- Request authorization has two layers:
  - **Middleware-level claim presence/value checks** via `[Authorize(...)]`.
  - **Flow-level access checks** via claim helper methods in `src/Controller/FunctionAuthentication/Claims.cs`.

## Core Claim Types

Defined in `src/Controller/FunctionAuthentication/TCoreClaimTypes.cs`:

- `CatalogId`
- `CatalogAccess`
- `CatalogMediaAccess`
- Access values: `read`, `write`, `create`, `delete`

Also present for identity/auth flow:

- `ClaimTypes.NameIdentifier` (user id)
- `ClaimTypes.Email`

## Claims Table (Current Direction)

The claims table now includes `catalogId` in the primary key (as a `Guid`), enabling per-catalog claim scoping.

This is the intended shape for catalog-specific authorization:

- A user can have different `CatalogAccess` / `CatalogMediaAccess` values per catalog.
- Authorization logic should evaluate access for the target catalog id.

Some claims are catalog-agnostic (for example database repair and create-tests capabilities).
Those are stored with the root catalog id (`TCoreClaimTypes.s_rootCatalogId`).

## Middleware Behavior

`JwtValidation` middleware:

- Validates JWT.
- Adds parsed claims to `FunctionContext.Items["Claims"]`.
- Enforces `[Authorize]` required claims using `DoesClaimContain`.

Important: middleware checks only whether required claims/values exist in the token; it does not by itself resolve catalog-targeted authorization decisions.

## Catalog Access Helpers

Implemented in `src/Controller/FunctionAuthentication/Claims.cs`:

- `VerifyCatalogReadAccess(...)`
- `VerifyCatalogWriteAccess(...)`
- `VerifyCatalogMediaReadAccess(...)`
- `VerifyCatalogMediaWriteAccess(...)`

Each has:

- `Guid catalogId` overload
- `string catalogId, out Guid parsedId` overload

All of these use the shared `VerifyAccess(...)` core helper.

## Own vs Other Rule for Catalogs

Catalogs do **not** have own/other semantics.

So the catalog helpers intentionally map:

- read-own/read-other -> `read`
- write-own/write-other -> `write`

In code, both "own" and "other" parameters passed to `VerifyAccess` are the same value.

## What Exists vs What Is Next

Implemented now:

- Claim constants for catalog access.
- Core catalog verification helpers.

Still to be completed as catalog work continues:

- Full claim persistence/query behavior that uses catalog-scoped rows end-to-end.
- Claims-building logic that always queries root-catalog claims and merges them into effective claims.
- Catalog and catalog-membership tables and enforcement against those relationships.
