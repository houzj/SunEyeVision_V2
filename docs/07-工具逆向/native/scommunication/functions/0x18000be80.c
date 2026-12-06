// rea decompile_all
// name: FUN_18000be80
// address: 0x18000be80
// body: available
// range: 0x18000be80-0x18000bf34 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000beaf with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_18000be80(longlong *param_1,ulonglong param_2,char param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  code *pcVar3;
  char cVar4;
  longlong *plVar5;
  
  if (param_2 < -param_1[2] - 1U) {
    if (param_2 != 0) {
      uVar1 = param_1[2] + param_2;
      cVar4 = FUN_1800067d0(param_1,uVar1);
      if (cVar4 != '\0') {
        lVar2 = param_1[2];
        if (param_2 == 1) {
          if ((ulonglong)param_1[3] < 0x10) {
            *(char *)((longlong)param_1 + lVar2) = param_3;
          }
          else {
            *(char *)(*param_1 + lVar2) = param_3;
          }
        }
        else {
          plVar5 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            plVar5 = (longlong *)*param_1;
          }
          memset((void *)(lVar2 + (longlong)plVar5),(int)param_3,param_2);
        }
        param_1[2] = uVar1;
        plVar5 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          plVar5 = (longlong *)*param_1;
        }
        *(undefined1 *)((longlong)plVar5 + uVar1) = 0;
      }
    }
    return param_1;
  }
  std::_Xlength_error("string too long");
  pcVar3 = (code *)swi(3);
  plVar5 = (longlong *)(*pcVar3)();
  return plVar5;
}

