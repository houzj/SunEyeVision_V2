// rea decompile_all
// name: FUN_180006820
// address: 0x180006820
// body: available
// range: 0x180006820-0x180006931 inclusive
// range: 0x180006934-0x180006954 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_180006820(undefined8 *param_1,wchar_t *param_2,ulonglong param_3,ulonglong param_4)

{
  bool bVar1;
  int iVar2;
  undefined8 *puVar3;
  wchar_t *pwVar4;
  wchar_t *local_28;
  ulonglong local_18;
  
  if (param_4 == 0) {
    if ((ulonglong)param_1[2] <= param_3) {
      param_3 = param_1[2];
    }
  }
  else {
    if (param_4 <= (ulonglong)param_1[2]) {
      local_18 = param_3;
      if (param_1[2] - param_4 <= param_3) {
        local_18 = param_1[2] - param_4;
      }
      puVar3 = Myptr(param_1);
      local_28 = (wchar_t *)((longlong)puVar3 + local_18 * 2);
      while( true ) {
        bVar1 = eq_int_type(local_28,param_2);
        if ((bVar1) && (iVar2 = FUN_1800015a0(local_28,param_2,param_4), iVar2 == 0)) {
          puVar3 = Myptr(param_1);
          return (longlong)local_28 - (longlong)puVar3 >> 1;
        }
        pwVar4 = (wchar_t *)Myptr(param_1);
        if (local_28 == pwVar4) break;
        local_28 = local_28 + -1;
      }
    }
    param_3 = 0xffffffffffffffff;
  }
  return param_3;
}

