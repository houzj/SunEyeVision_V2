// rea decompile_all
// name: FUN_180027730
// address: 0x180027730
// body: available
// range: 0x180027730-0x1800277e5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_180027730(longlong *param_1,longlong *param_2)

{
  LPCRITICAL_SECTION p_Var1;
  int *piVar2;
  longlong lVar3;
  undefined8 *puVar4;
  
  if (*param_1 != *param_2) {
    p_Var1 = (LPCRITICAL_SECTION)(param_2 + 1);
    if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var1);
    }
    if (*param_2 != 0) {
      LOCK();
      piVar2 = (int *)(*param_2 + 8);
      *piVar2 = *piVar2 + 1;
      UNLOCK();
    }
    if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var1);
    }
    lVar3 = *param_2;
    p_Var1 = (LPCRITICAL_SECTION)(param_1 + 1);
    if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var1);
    }
    puVar4 = (undefined8 *)*param_1;
    *param_1 = lVar3;
    if (puVar4 != (undefined8 *)0x0) {
      LOCK();
      piVar2 = (int *)(puVar4 + 1);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if ((*piVar2 == 0) && (*(char *)((longlong)puVar4 + 0xc) == '\0')) {
        *(undefined1 *)((longlong)puVar4 + 0xc) = 1;
        (**(code **)*puVar4)(puVar4,1);
      }
    }
    if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var1);
    }
    return param_1;
  }
  return param_1;
}

