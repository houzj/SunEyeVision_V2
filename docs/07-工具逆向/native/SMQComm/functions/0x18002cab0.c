// rea decompile_all
// name: FUN_18002cab0
// address: 0x18002cab0
// body: available
// range: 0x18002cab0-0x18002cc60 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002cab0(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  void *pvVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined1 auStack_68 [32];
  longlong *local_48;
  undefined8 local_40;
  ulonglong local_38;
  
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_68;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x10);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  lVar1 = *(longlong *)(param_1 + 0x40);
  for (lVar7 = *(longlong *)(param_1 + 0x38); lVar7 != lVar1; lVar7 = lVar7 + 0x10) {
    local_48 = (longlong *)0x0;
    local_40 = 0;
    FUN_18002d530(&local_48,lVar7);
    plVar6 = local_48;
    for (plVar4 = (longlong *)*local_48; plVar4 != plVar6; plVar4 = (longlong *)*plVar4) {
      pvVar2 = (void *)plVar4[2];
      if ((pvVar2 != (void *)0x0) && (operator_delete__(pvVar2), pvVar2 != (void *)0x0)) {
        plVar4[2] = 0x8123;
      }
    }
    plVar4 = (longlong *)*local_48;
    *local_48 = (longlong)local_48;
    local_48[1] = (longlong)local_48;
    local_40 = 0;
    if (plVar4 != local_48) {
      do {
        plVar6 = (longlong *)*plVar4;
        operator_delete(plVar4);
        plVar4 = plVar6;
      } while (plVar6 != local_48);
    }
    operator_delete(local_48);
  }
  plVar4 = *(longlong **)(param_1 + 0x40);
  for (plVar6 = *(longlong **)(param_1 + 0x38); plVar6 != plVar4; plVar6 = plVar6 + 2) {
    plVar3 = (longlong *)*plVar6;
    plVar5 = (longlong *)*plVar3;
    *plVar3 = (longlong)plVar3;
    *(longlong *)(*plVar6 + 8) = *plVar6;
    plVar6[1] = 0;
    if (plVar5 != (longlong *)*plVar6) {
      do {
        plVar3 = (longlong *)*plVar5;
        operator_delete(plVar5);
        plVar5 = plVar3;
      } while (plVar3 != (longlong *)*plVar6);
    }
    operator_delete((void *)*plVar6);
  }
  *(undefined8 *)(param_1 + 0x40) = *(undefined8 *)(param_1 + 0x38);
  *(undefined8 *)(param_1 + 0x58) = *(undefined8 *)(param_1 + 0x50);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return;
}

