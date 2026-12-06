// rea decompile_all
// name: FUN_180025500
// address: 0x180025500
// body: available
// range: 0x180025500-0x180025723 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002559b with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x1800255d4 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18002564b with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong *
FUN_180025500(ulonglong *param_1,ulonglong param_2,ulonglong param_3,void *param_4,ulonglong param_5
             )

{
  code *pcVar1;
  ulonglong *puVar2;
  ulonglong *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  size_t _Size;
  
  if (param_4 != (void *)0x0) {
    uVar4 = param_1[3];
    puVar2 = param_1;
    if (0xf < uVar4) {
      puVar2 = (ulonglong *)*param_1;
    }
    if (puVar2 <= param_4) {
      puVar2 = param_1;
      if (0xf < uVar4) {
        puVar2 = (ulonglong *)*param_1;
      }
      if (param_4 < (void *)((longlong)puVar2 + param_1[2])) {
        puVar2 = param_1;
        if (0xf < uVar4) {
          puVar2 = (ulonglong *)*param_1;
        }
        puVar2 = (ulonglong *)
                 FUN_180025180((longlong *)param_1,param_2,param_3,(longlong *)param_1,
                               (longlong)param_4 - (longlong)puVar2,param_5);
        return puVar2;
      }
    }
  }
  uVar4 = param_1[2];
  if (uVar4 < param_2) {
    std::_Xout_of_range("invalid string position");
    pcVar1 = (code *)swi(3);
    puVar2 = (ulonglong *)(*pcVar1)();
    return puVar2;
  }
  uVar5 = uVar4 - param_2;
  if (uVar5 < param_3) {
    param_3 = uVar5;
  }
  if (uVar4 - param_3 < -param_5 - 1) {
    _Size = uVar5 - param_3;
    if (param_5 < param_3) {
      puVar3 = param_1;
      puVar2 = param_1;
      if (0xf < param_1[3]) {
        puVar3 = (ulonglong *)*param_1;
        puVar2 = (ulonglong *)*param_1;
      }
      if (_Size != 0) {
        memmove((void *)((longlong)puVar3 + param_5 + param_2),
                (void *)((longlong)puVar2 + param_3 + param_2),_Size);
      }
    }
    if ((param_5 != 0) || (param_3 != 0)) {
      uVar4 = (param_1[2] - param_3) + param_5;
      if (uVar4 == 0xffffffffffffffff) {
        std::_Xlength_error("string too long");
        pcVar1 = (code *)swi(3);
        puVar2 = (ulonglong *)(*pcVar1)();
        return puVar2;
      }
      if (param_1[3] < uVar4) {
        FUN_180002220(param_1,uVar4,param_1[2]);
        if (uVar4 == 0) {
          return param_1;
        }
      }
      else if (uVar4 == 0) {
        param_1[2] = 0;
        if (0xf < param_1[3]) {
          *(undefined1 *)*param_1 = 0;
          return param_1;
        }
        *(undefined1 *)param_1 = 0;
        return param_1;
      }
      if (param_3 < param_5) {
        puVar3 = param_1;
        puVar2 = param_1;
        if (0xf < param_1[3]) {
          puVar3 = (ulonglong *)*param_1;
          puVar2 = (ulonglong *)*param_1;
        }
        if (_Size != 0) {
          memmove((void *)((longlong)puVar3 + param_5 + param_2),
                  (void *)((longlong)puVar2 + param_3 + param_2),_Size);
        }
      }
      puVar2 = param_1;
      if (0xf < param_1[3]) {
        puVar2 = (ulonglong *)*param_1;
      }
      if (param_5 != 0) {
        memcpy((void *)((longlong)puVar2 + param_2),param_4,param_5);
      }
      param_1[2] = uVar4;
      puVar2 = param_1;
      if (0xf < param_1[3]) {
        puVar2 = (ulonglong *)*param_1;
      }
      *(undefined1 *)((longlong)puVar2 + uVar4) = 0;
    }
    return param_1;
  }
  std::_Xlength_error("string too long");
  pcVar1 = (code *)swi(3);
  puVar2 = (ulonglong *)(*pcVar1)();
  return puVar2;
}

