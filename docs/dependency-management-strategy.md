# Dependency Management Strategy

**Last Updated:** January 1, 2027

## Overview

This document explains the multi-layered approach to preventing NuGet dependency conflicts in the HomeInventory project.

## Dependency Management Tool

The project uses **Renovate** for all dependency updates.

| Tool | Handles | Configuration File | Why |
|------|---------|-------------------|-----|
| **Renovate** | NuGet packages, Docker images, GitHub Actions, tools in workflows | `renovate.json` | Supports sophisticated package grouping to prevent transitive conflicts |

**Note:** Dependabot was previously configured but has been removed to avoid duplicate PRs and leverage Renovate's superior grouping capabilities.

## The Problem

Automated dependency bots create individual PRs for each package update. When packages share transitive dependencies with incompatible version requirements, both PRs fail with `NU1107` or `NU1608` errors, and neither can merge independently.

### Example Conflict (December 2025)

Two separate PRs:
- Update `Reqnroll.xUnit` 3.2.1 → 3.3.0 (requires Reqnroll 3.3.0)
- Update `Expressium.LivingDoc.ReqnrollPlugin` 1.1.4 → 1.1.6 (requires Reqnroll.CustomPlugin 3.3.0)

**Error:** `NU1107: Version conflict detected for Reqnroll`

**Root cause:** Each update individually creates incompatible transitive dependency requirements.

## Why Renovate?

**Advantages over other tools:**
- ✅ Sophisticated regex-based package grouping
- ✅ Supports grouping by patterns, dependencies, update types
- ✅ Handles NuGet, Docker, and GitHub Actions in one tool
- ✅ More flexible configuration options
- ✅ Better handling of monorepos and transitive dependencies
- ✅ Can group packages with completely different names based on shared dependencies

**Example:** Renovate can group `Reqnroll.xUnit` with `Expressium.LivingDoc.ReqnrollPlugin` (different package names, shared transitive dependency) - other tools cannot.

## Multi-Layered Solution

### Layer 1: Renovate Package Grouping (Primary Prevention)

**File:** `renovate.json`

**Purpose:** Automatically group related packages so Renovate creates a single PR updating all of them together.

**Configuration:**

```json
{
  "extends": ["config:recommended", ":approveMajorUpdates"],
  "dockerfile": { "enabled": true },
  "docker-compose": { "enabled": true },
  "github-actions": { "enabled": true },
  "packageRules": [
    {
      "groupName": "GitHub Actions",
      "matchManagers": ["github-actions"],
      "description": "Group GitHub Actions updates together"
    },
    {
      "groupName": "Reqnroll ecosystem",
      "matchPackagePatterns": ["^Reqnroll", "^Expressium\\.LivingDoc\\.ReqnrollPlugin$"],
      "description": "Group Reqnroll packages to prevent transitive dependency conflicts"
    },
    {
      "groupName": "Entity Framework Core",
      "matchPackagePatterns": ["^Microsoft\\.EntityFrameworkCore"],
      "description": "Group EF Core packages - must stay on same version"
    }
    // + 6 more package groups (see renovate.json for complete list)
  ]
}
```

**Benefits:**
- ✅ Prevents conflicts proactively
- ✅ Automated - no manual intervention needed
- ✅ Scales to any number of related packages

### Approval of Updates

Renovate opens pull requests for updates by itself, except for major versions (`:approveMajorUpdates`). A major update is listed under "Pending Approval" on the Dependency Dashboard. Select its checkbox there to get the pull request.

Renovate does not merge pull requests.

### Minimum Release Age

`"minimumReleaseAge": "3 days"` in `renovate.json` makes Renovate wait until a release is 3 days old before it offers the update. This leaves time for a broken or malicious release to be found and withdrawn.

- Updates that are still too new are listed under "Pending Status Checks" on the Dependency Dashboard. Selecting the checkbox there opens the pull request at once and skips the wait.
- Security updates do not wait.
- Images from `mcr.microsoft.com` do not wait, because that registry has no release timestamps and Renovate would hold their updates forever.
- Pins, replacements and rollbacks do not wait, because Renovate does not support a minimum release age for them.

### Pinning by Hash

A tag such as `v7` or `11.0` can be moved to different content, a hash cannot. Renovate therefore offers to pin every GitHub Action (`helpers:pinGitHubActionDigests`) and container image (`docker:pinDigests`) that has no hash yet, and updates the hashes later.

### Tools in Workflows

A step of a workflow can install a tool whose version is in a variable that ends with `_VERSION`. Renovate updates the version (`customManagers:githubActionsVersions`) if the line above it names the package:

```yaml
# renovate: datasource=rubygems depName=[package]
TOOL_VERSION: 1.2.3
```

### Renovate Configuration

When Renovate renames or replaces a setting, it opens a pull request that updates `renovate.json` (`:configMigration`).

### Dependency Dashboard

Renovate keeps the [Dependency Dashboard](https://github.com/gritcsenko/HomeInventory/issues/4) issue up to date. Besides the updates, it lists:

- **Abandoned packages:** packages with no release for more than a year (`abandonments:recommended`). This is only a report. Some of these packages may be finished rather than abandoned.
- **Known vulnerabilities:** CVEs from [OSV.dev](https://osv.dev/) for direct dependencies, with and without a fix (`osvVulnerabilitySummary`).

Renovate also pins the issue and sets its labels. Change the labels in `renovate.json`, because Renovate restores them on each run.

### Alternatives to Abandoned Packages

What to use instead of an abandoned package when it has to be replaced. Each package has one entry, in alphabetical order:

- **Issue:** says when to replace the package and why it has not been replaced yet.
- **Alternatives:** the preferred one first, each with what the switch takes.

Remove the entry together with the package.

#### Bogus

**Issue:** [#1821](https://github.com/gritcsenko/HomeInventory/issues/1821)

**Alternatives:**

1. [Phoney](https://github.com/Quattordici/Phoney): a separate library, not a fork, so the code that uses Bogus has to change. See its [migration guide](https://github.com/Quattordici/Phoney/blob/main/docs/coming-from-bogus.md).
2. Our own generator in `HomeInventory.Tests.Framework`: needs lists of names and words that we maintain.

### Layer 2: Explicit Transitive Dependency Pinning (Fallback)

**File:** `src/HomeInventory/Directory.Packages.props`

**Purpose:** Override transitive dependency versions by explicitly listing them in Central Package Management.

**Configuration:**

```xml
<ItemGroup Label="Testing packages">
  <!-- Explicitly pin transitive dependency -->
  <PackageVersion Include="Reqnroll" Version="3.3.0" />
  <!-- Direct dependencies -->
  <PackageVersion Include="Reqnroll.xUnit" Version="3.3.0" />
  <PackageVersion Include="Expressium.LivingDoc.ReqnrollPlugin" Version="1.1.6" />
</ItemGroup>
```

**How it works:** When you explicitly list a transitive dependency in `Directory.Packages.props`, Central Package Management uses that version and overrides any conflicting transitive requirements.

**Benefits:**
- ✅ Provides a safety net if Renovate grouping is misconfigured
- ✅ Makes version dependencies explicit and visible
- ✅ Prevents individual package updates from breaking transitive resolution

### Layer 3: Central Package Management (Foundation)

**File:** `src/HomeInventory/Directory.Packages.props`

**Purpose:** Centralize all package versions in one file, ensuring consistency across all projects.

**Configuration:**

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup Label="Testing packages">
    <PackageVersion Include="Reqnroll.xUnit" Version="3.3.0" />
    <!-- All package versions defined here -->
  </ItemGroup>
</Project>
```

**Benefits:**
- ✅ Single source of truth for all package versions
- ✅ Prevents version mismatches across projects in the solution
- ✅ Easier to audit and update dependencies

## Known Dependency Groups

These package groups must be updated together because they share transitive dependencies:

### 1. Reqnroll Ecosystem
- `Reqnroll` (transitive, now explicit)
- `Reqnroll.xunit.v3`
- `Expressium.LivingDoc.ReqnrollPlugin`

**Reason:** All depend on core Reqnroll package.

### 2. Entity Framework Core
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.Relational`
- `Microsoft.EntityFrameworkCore.Analyzers`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.EntityFrameworkCore.InMemory` (testing)

**Reason:** Must all be on the same version for API compatibility.

### 3. Microsoft Extensions
- All `Microsoft.Extensions.*` packages
- Grouped for major/minor updates only

**Reason:** Part of ASP.NET Core framework, coordinated releases.

### 4. xUnit
- `xunit.v3`
- `xunit.v3.extensibility.core`

**Reason:** Test framework components must be compatible.

### 5. TngTech ArchUnit
- `TngTech.ArchUnitNET`
- `TngTech.ArchUnitNET.xUnitV3`

**Reason:** xUnit extension requires specific version of core package.

### 6. Ardalis Specification
- `Ardalis.Specification`
- `Ardalis.Specification.EntityFrameworkCore`

**Reason:** Tight coupling between core and EF Core implementation.

### 7. Health Checks
- All `DotNetDiag.HealthChecks.*` packages

**Reason:** Related packages from same ecosystem.

### 8. Serilog
- All `Serilog*` packages (core, sinks, enrichers)

**Reason:** Logging ecosystem with shared dependencies.

## Troubleshooting

### Detecting Version Conflicts

```powershell
# Show all transitive dependencies
dotnet list package --include-transitive

# Show version conflicts
dotnet restore --verbosity detailed 2>&1 | Select-String "NU1107|NU1608"

# Show outdated packages
dotnet list package --outdated
```

### Verifying Package Alignment

After updating packages, verify all transitive versions are aligned:

```powershell
dotnet list package --include-transitive | Select-String -Pattern "PackageName"
```

Example for Reqnroll:
```powershell
dotnet list package --include-transitive | Select-String -Pattern "Reqnroll"
```

Expected output (all 3.3.0):
```
> Reqnroll.xUnit                           3.3.0
> Expressium.LivingDoc.ReqnrollPlugin      1.1.6
> Reqnroll                                 3.3.0  (transitive)
> Reqnroll.CustomPlugin                    3.3.0  (transitive)
```

### Manual Conflict Resolution

If a conflict slips through:

1. **Identify the conflicting packages:**
   ```powershell
   dotnet restore 2>&1 | Select-String "NU1107|NU1608"
   ```

2. **Check what versions are required:**
   ```powershell
   dotnet list package --include-transitive | Select-String "ConflictingPackage"
   ```

3. **Update both packages together** in `Directory.Packages.props`

4. **Consider adding explicit transitive dependency** to prevent future conflicts

5. **Update `renovate.json`** to group these packages if not already grouped

## Maintenance

### Adding New Dependencies

When adding a new package that has transitive dependencies shared with existing packages:

1. **Check transitive dependencies:**
   ```powershell
   dotnet add package NewPackage
   dotnet list package --include-transitive | Select-String "NewPackage"
   ```

2. **If it shares dependencies with existing packages:**
   - Add to appropriate group in `renovate.json`
   - Consider adding transitive dependency explicitly to `Directory.Packages.props`

3. **Document the group** in this file if it represents a new ecosystem

### Lock Files

Each project has a `packages.lock.json` with the exact version and content hash of every package, including transitive ones. CI and the Docker build restore with `--locked-mode` and fail if a lock file does not match the project or a package does not match its hash.

After changing a package or a project reference, update the lock files and commit them:

```bash
cd src/HomeInventory
dotnet restore
```

If lock files conflict during a merge, resolve the `.props` and `.csproj` files first, then run `dotnet restore --force-evaluate`.

### Reviewing Renovate PRs

Before merging a grouped package update PR:

1. ✅ Verify all packages in the group are updated together
2. ✅ Check CI passes (build, tests, restore)
3. ✅ Review transitive dependencies are aligned
4. ✅ Check for any new transitive dependencies that might need explicit pinning

## Benefits of This Approach

1. **Automated:** Renovate handles grouping, no manual intervention needed
2. **Scalable:** Add new groups as needed, existing groups work automatically
3. **Resilient:** Multiple layers prevent conflicts even if one layer fails
4. **Explicit:** Transitive dependencies are visible in `Directory.Packages.props`
5. **Maintainable:** Clear documentation of dependency relationships

## References

- [NuGet Central Package Management](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management)
- [Renovate Package Rules](https://docs.renovatebot.com/configuration-options/#packagerules)
- [Renovate Minimum Release Age](https://docs.renovatebot.com/key-concepts/minimum-release-age/)
- [NU1107 Error Documentation](https://learn.microsoft.com/en-us/nuget/reference/errors-and-warnings/nu1107)

---

**Key Takeaway:** This multi-layered approach ensures dependency conflicts are prevented proactively (Layer 1), caught early (Layer 2), and easy to resolve if they slip through (Layer 3).

