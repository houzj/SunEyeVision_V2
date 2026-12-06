// rea decompile_all
// name: FUN_180025030
// address: 0x180025030
// body: available
// range: 0x180025030-0x180025174 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800250a2 to 0x180024f10 FUN_180024f10 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Ghidra Listing reports a terminal call at 0x1800250c4 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x1800250ea with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong * FUN_180025030(ulonglong *param_1,void *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  size_t sVar2;
  code *pcVar3;
  ulonglong *puVar4;
  
  if (param_2 != (void *)0x0) {
    uVar1 = param_1[3];
    puVar4 = param_1;
    if (0xf < uVar1) {
      puVar4 = (ulonglong *)*param_1;
    }
    if (puVar4 <= param_2) {
      puVar4 = param_1;
      if (0xf < uVar1) {
        puVar4 = (ulonglong *)*param_1;
      }
      if (param_2 < (void *)((longlong)puVar4 + param_1[2])) {
        puVar4 = param_1;
        if (0xf < uVar1) {
          puVar4 = (ulonglong *)*param_1;
        }
        puVar4 = (ulonglong *)
                 FUN_180024f10((longlong *)param_1,param_1,(longlong)param_2 - (longlong)puVar4,
                               param_3);
        return puVar4;
      }
    }
  }
  sVar2 = param_1[2];
  if (-sVar2 - 1 <= param_3) {
    std::_Xlength_error("string too long");
    pcVar3 = (code *)swi(3);
    puVar4 = (ulonglong *)(*pcVar3)();
    return puVar4;
  }
  if (param_3 != 0) {
    uVar1 = sVar2 + param_3;
    if (uVar1 == 0xffffffffffffffff) {
      std::_Xlength_error("string too long");
      pcVar3 = (code *)swi(3);
      puVar4 = (ulonglong *)(*pcVar3)();
      return puVar4;
    }
    if (param_1[3] < uVar1) {
      FUN_180002220(param_1,uVar1,sVar2);
      if (uVar1 == 0) {
        return param_1;
      }
    }
    else if (uVar1 == 0) {
      param_1[2] = 0;
      if (0xf < param_1[3]) {
        *(undefined1 *)*param_1 = 0;
        return param_1;
      }
      *(undefined1 *)param_1 = 0;
      return param_1;
    }
    puVar4 = param_1;
    if (0xf < param_1[3]) {
      puVar4 = (ulonglong *)*param_1;
    }
    if (param_3 != 0) {
      memcpy((void *)((longlong)puVar4 + param_1[2]),param_2,param_3);
    }
    param_1[2] = uVar1;
    puVar4 = param_1;
    if (0xf < param_1[3]) {
      puVar4 = (ulonglong *)*param_1;
    }
    *(undefined1 *)((longlong)puVar4 + uVar1) = 0;
  }
  return param_1;
}

