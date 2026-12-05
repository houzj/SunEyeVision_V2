// rea decompile_all
// name: FUN_180039b60
// address: 0x180039b60
// body: available
// range: 0x180039b60-0x180039c43 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180039b60(void)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined8 *puVar3;
  
  EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f448);
  if (DAT_18005f328 == 1) {
    EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
    if (DAT_18005f320 != (void *)0x0) {
      free(DAT_18005f320);
      DAT_18005f320 = (void *)0x0;
      DAT_18005f32c = 0;
    }
    puVar1 = DAT_18005f330;
    if (DAT_18005f2dc == 0) {
      FUN_18003b820();
    }
    else {
      puVar3 = (undefined8 *)(DAT_18005f330 + 4);
      for (lVar2 = 100000; lVar2 != 0; lVar2 = lVar2 + -1) {
        *puVar3 = 0;
        puVar3 = puVar3 + 1;
      }
      *(undefined8 *)(puVar1 + 1) = 0;
      *puVar1 = 0;
      if (puVar1 != (undefined4 *)0x0) {
        operator_delete(puVar1);
      }
      DAT_18005f330 = (undefined4 *)0x0;
      DAT_18005f2dc = 0;
    }
    LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
    DeleteCriticalSection((LPCRITICAL_SECTION)&DAT_18005f2f8);
    DeleteCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
    DAT_18005f328 = 0;
  }
                    /* WARNING: Could not recover jumptable at 0x000180039c3d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f448);
  return;
}

