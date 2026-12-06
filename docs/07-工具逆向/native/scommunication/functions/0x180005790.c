// rea decompile_all
// name: FUN_180005790
// address: 0x180005790
// body: available
// range: 0x180005790-0x180005970 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000582b with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x180005864 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong *
FUN_180005790(ulonglong *param_1,ulonglong param_2,ulonglong param_3,void *param_4,ulonglong param_5
             )

{
  code *pcVar1;
  char cVar2;
  ulonglong *puVar3;
  ulonglong *puVar4;
  ulonglong uVar5;
  size_t _Size;
  ulonglong uVar6;
  
  if (param_4 != (void *)0x0) {
    uVar6 = param_1[3];
    puVar3 = param_1;
    if (0xf < uVar6) {
      puVar3 = (ulonglong *)*param_1;
    }
    if (puVar3 <= param_4) {
      puVar3 = param_1;
      if (0xf < uVar6) {
        puVar3 = (ulonglong *)*param_1;
      }
      if (param_4 < (void *)((longlong)puVar3 + param_1[2])) {
        puVar3 = param_1;
        if (0xf < uVar6) {
          puVar3 = (ulonglong *)*param_1;
        }
        puVar3 = (ulonglong *)
                 FUN_180005a40((longlong *)param_1,param_2,param_3,(longlong *)param_1,
                               (longlong)param_4 - (longlong)puVar3,param_5);
        return puVar3;
      }
    }
  }
  uVar6 = param_1[2];
  if (uVar6 < param_2) {
    std::_Xout_of_range("invalid string position");
    pcVar1 = (code *)swi(3);
    puVar3 = (ulonglong *)(*pcVar1)();
    return puVar3;
  }
  uVar5 = uVar6 - param_2;
  if (uVar5 < param_3) {
    param_3 = uVar5;
  }
  if (-param_5 - 1 <= uVar6 - param_3) {
    std::_Xlength_error("string too long");
    pcVar1 = (code *)swi(3);
    puVar3 = (ulonglong *)(*pcVar1)();
    return puVar3;
  }
  _Size = uVar5 - param_3;
  if (param_5 < param_3) {
    puVar4 = param_1;
    puVar3 = param_1;
    if (0xf < param_1[3]) {
      puVar4 = (ulonglong *)*param_1;
      puVar3 = (ulonglong *)*param_1;
    }
    if (_Size != 0) {
      memmove((void *)((longlong)puVar4 + param_5 + param_2),
              (void *)((longlong)puVar3 + param_3 + param_2),_Size);
    }
  }
  if ((param_5 != 0) || (param_3 != 0)) {
    uVar6 = (param_5 - param_3) + param_1[2];
    cVar2 = FUN_1800067d0(param_1,uVar6);
    if (cVar2 != '\0') {
      if (param_3 < param_5) {
        puVar4 = param_1;
        puVar3 = param_1;
        if (0xf < param_1[3]) {
          puVar4 = (ulonglong *)*param_1;
          puVar3 = (ulonglong *)*param_1;
        }
        if (_Size != 0) {
          memmove((void *)((longlong)puVar4 + param_5 + param_2),
                  (void *)((longlong)puVar3 + param_3 + param_2),_Size);
        }
      }
      puVar3 = param_1;
      if (0xf < param_1[3]) {
        puVar3 = (ulonglong *)*param_1;
      }
      if (param_5 != 0) {
        memcpy((void *)((longlong)puVar3 + param_2),param_4,param_5);
      }
      param_1[2] = uVar6;
      puVar3 = param_1;
      if (0xf < param_1[3]) {
        puVar3 = (ulonglong *)*param_1;
      }
      *(undefined1 *)((longlong)puVar3 + uVar6) = 0;
    }
  }
  return param_1;
}

