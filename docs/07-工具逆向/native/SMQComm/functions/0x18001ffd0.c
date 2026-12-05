// rea decompile_all
// name: FUN_18001ffd0
// address: 0x18001ffd0
// body: available
// range: 0x18001ffd0-0x18002010b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x00018002005b) */
/* WARNING: Removing unreachable block (ram,0x000180020061) */

undefined8 *
FUN_18001ffd0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 *param_5)

{
  longlong lVar1;
  undefined8 local_58;
  longlong lStack_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined1 local_38 [16];
  undefined8 local_28;
  undefined8 local_20;
  
  *(undefined4 *)(param_1 + 1) = 1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *param_1 = std::_Ref_count_obj<spdlog::async_logger>::vftable;
  if (param_1 + 2 != (undefined8 *)0x0) {
    lStack_50 = param_4[1];
    local_58 = *param_4;
    if (lStack_50 != 0) {
      LOCK();
      *(int *)(lStack_50 + 0xc) = *(int *)(lStack_50 + 0xc) + 1;
      UNLOCK();
    }
    local_48 = *param_3;
    local_40 = param_3[1];
    *param_3 = 0;
    param_3[1] = 0;
    local_20 = 0xf;
    local_28 = 0;
    local_38[0] = 0;
    if (*(char *)*param_2 != '\0') {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (((char *)*param_2)[lVar1] != '\0');
    }
    FUN_180006430(local_38);
    FUN_180018e30(param_1 + 2,local_38,&local_48,&local_58,*param_5);
  }
  return param_1;
}

