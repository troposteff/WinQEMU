# Microsoft Store

What WinQEMU needs on the Store, prepared but not submitted. The background is in
[`docs/distribution.md`](../../docs/distribution.md#microsoft-store).

| File | For |
|---|---|
| `identity.json` | The Store identity, copied from Partner Center (to create, see below). Read by `tools/Build-StorePackage.ps1`. |
| `listing.en.md`, `listing.fr.md` | Store listings: description, short description, features, search terms, links. |
| `New-ListingImport.ps1` | Fills Partner Center's exported listing (.csv) from the two files above, with the screenshots: a folder to import. |
| `certification-notes.md` | Notes for certification: QEMU, `runFullTrust`, elevated actions, optional drivers, how to test. |
| [`PRIVACY.md`](../../PRIVACY.md) | Privacy policy, its URL given in the listing. |

## Steps, all in Partner Center (https://partner.microsoft.com/dashboard), by the author

1. Create an individual developer account (free; identity check with a government ID and a selfie).
2. Apps and games, New product, MSIX or PWA app: reserve the name **WinQEMU**.
3. Product management, Product identity: copy the three values into `packaging/store/identity.json`:

   ```json
   {
     "Name": "<Package/Identity/Name>",
     "Publisher": "<Package/Identity/Publisher, CN=…>",
     "PublisherDisplayName": "<Package/Properties/PublisherDisplayName>"
   }
   ```

   They are public (they appear in every installed package): the file can be committed.
4. Build: `pwsh ./tools/Build-StorePackage.ps1`, which writes `artifacts\store\v<version>\WinQEMU_<version>_x64.msix`
   (unsigned: the Store signs it).
5. Start a submission:
   - Pricing and availability: free, the markets wanted.
   - Properties: category Developer tools; privacy policy URL; "This product accesses, collects, or transmits personal
     information": no.
   - Age ratings: the questionnaire (no user-generated content shared, no purchases).
   - Packages: the `.msix`.
   - Store listings: English (United States) and French (France), from the two listing files. Screenshots at least
     1366 x 768: `docs/images/summary-*.png`, `console-*.png`, `wizard-*.png` and `snapshots-*.png` (1924 x 1130).
     Rather than pasting: **Export listings**, then
     `pwsh ./packaging/store/New-ListingImport.ps1 -Export <exported .csv>`, then **Import listings**, **Import folder**,
     `artifacts\store\listing\WinQEMU-listing`. The export comes first because its Field, ID and Type columns must come
     back unchanged (the IDs are Partner Center's); website, support and privacy policy are not listing fields: they go
     in Properties.
   - Submission options: restricted capability `runFullTrust`, the short block at the top of `certification-notes.md`
     (the field is short: the long notes did not fit). The rest of that file goes on the product's Additional Testing
     Info page (link under "Notes for certification"), not in the submission.
6. Submit. Certification takes a few days; a refusal comes with the policy and the reason.

## After publication

- The README and the readiness assistant can point at the Store; WinGet installs it by its Store id (`msstore` source).
- PCs that had the GitHub version: WinQEMU from the Store takes their settings over at its first start and asks for the
  GitHub version to be uninstalled.
- Each version: raise `Version` in `Package.appxmanifest`, write the "What's new" sections of both listings, commit and
  push, then `pwsh ./tools/Publish-Store.ps1` (builds, uploads a draft, submits after confirmation). Once certified and
  published, `pwsh ./tools/New-GitHubRelease.ps1` prepares the GitHub release with the Store's package and licence. See
  `docs/distribution.md`, Releasing a version.
