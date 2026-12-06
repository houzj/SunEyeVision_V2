// rea decompile_all
// name: FUN_180028190
// address: 0x180028190
// body: available
// range: 0x180028190-0x1800282bc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180028190(longlong param_1,longlong param_2,undefined *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined1 auStackY_88 [32];
  void *local_50 [2];
  longlong local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_30 = DAT_18003c000 ^ (ulonglong)auStackY_88;
  lVar4 = param_2 - param_1 >> 5;
  lVar2 = lVar4 - (param_2 - param_1 >> 0x3f) >> 1;
  if (0 < lVar2) {
    plVar3 = (longlong *)(param_1 + 0x10 + lVar2 * 0x20);
    do {
      lVar2 = lVar2 + -1;
      plVar1 = plVar3 + -4;
      local_38 = 0xf;
      local_40 = 0;
      local_50[0] = (void *)((ulonglong)local_50[0] & 0xffffffffffffff00);
      if ((ulonglong)plVar3[-3] < 0x10) {
        if (*plVar1 + 1U != 0) {
          memmove(local_50,plVar3 + -6,*plVar1 + 1U);
        }
      }
      else {
        local_50[0] = (void *)plVar3[-6];
        plVar3[-6] = 0;
      }
      local_40 = *plVar1;
      local_38 = plVar3[-3];
      plVar3[-3] = 0xf;
      *plVar1 = 0;
      *(undefined1 *)(plVar3 + -6) = 0;
      FUN_180028890(param_1,lVar2,lVar4,local_50,param_3);
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
      plVar3 = plVar1;
    } while (0 < lVar2);
  }
  return;
}

