USAGE INSTRUCTIONS (to avoid FileNotFound DevExpress):

1) On the UI developer machine (with DevExpress installed):
   - Build the UiLibrary project (Debug/Release).
   - The project is configured with <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>,
     so all DevExpress runtime DLLs will be copied to UiLibrary/bin/... and automatically replicated to CoreApp/bin/...

2) Run CoreApp:
   - The MainWindow will try to load UiLibrary.dll from a "ui" subfolder (optional). 
     With the post-build target, the files will already be next to the exe, so this should work out of the box.

3) In production you can either keep UiLibrary.dll + DevExpress.*.dll next to CoreApp.exe or move them into a "ui" subfolder.
   The AssemblyResolve logic in CoreApp supports both.

If you still see 'Could not load DevExpress.Data.v25.1...':
- Check that the DevExpress DLLs are actually present next to CoreApp.exe (or in the ui subfolder).
- Ensure the version matches the one UiLibrary was built against (e.g. 25.1.4.0).
- Clean + Rebuild UiLibrary if necessary.

Notes:
- Only UiLibrary references DevExpress packages.
- CoreApp and CoreContracts do not need DevExpress and do not require a license.
- This allows backend developers to build/run CoreApp without DevExpress installed.
