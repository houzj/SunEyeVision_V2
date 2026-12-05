// rea decompile_all
// name: FUN_18001f2a0
// address: 0x18001f2a0
// body: available
// range: 0x18001f2a0-0x18001f3fc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001f2f7 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18001f3fc with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_18001f2a0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,ulonglong param_4,
             ulonglong param_5)

{
  longlong lVar1;
  code *pcVar2;
  char cVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  
  if ((ulonglong)param_3[2] < param_4) {
    std::_Xout_of_range("invalid string position");
    pcVar2 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar2)();
    return puVar5;
  }
  uVar4 = param_3[2] - param_4;
  if (uVar4 < param_5) {
    param_5 = uVar4;
  }
  if (-param_1[2] - 1 <= param_5) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar2)();
    return puVar5;
  }
  if (param_5 != 0) {
    lVar1 = param_1[2] + param_5;
    cVar3 = FUN_180006630(param_1,lVar1);
    if (cVar3 != '\0') {
      puVar6 = param_1;
      puVar5 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
        puVar5 = (undefined8 *)*param_1;
      }
      if (param_1[2] != 0) {
        memmove((void *)((longlong)puVar6 + param_5),puVar5,param_1[2]);
      }
      if (param_1 == param_3) {
        if (param_4 != 0) {
          param_4 = param_4 + param_5;
        }
        puVar6 = param_1;
        puVar5 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar6 = (undefined8 *)*param_1;
          puVar5 = (undefined8 *)*param_1;
        }
        if (param_5 != 0) {
          memmove(puVar6,(void *)((longlong)puVar5 + param_4),param_5);
        }
      }
      else {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        puVar5 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
        }
        if (param_5 != 0) {
          memcpy(puVar5,(void *)((longlong)param_3 + param_4),param_5);
        }
      }
      param_1[2] = lVar1;
      puVar5 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
      }
      *(undefined1 *)((longlong)puVar5 + lVar1) = 0;
    }
  }
  return param_1;
}

