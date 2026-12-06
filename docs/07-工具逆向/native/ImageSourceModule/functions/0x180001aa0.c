// rea decompile_all
// name: FUN_180001aa0
// address: 0x180001aa0
// body: available
// range: 0x180001aa0-0x180001bce inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180001b12 to 0x180001ce0 FUN_180001ce0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Ghidra Listing reports a terminal call at 0x180001b2a with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong * FUN_180001aa0(ulonglong *param_1,void *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  ulonglong *puVar3;
  
  if (param_2 != (void *)0x0) {
    uVar1 = param_1[3];
    puVar3 = param_1;
    if (0xf < uVar1) {
      puVar3 = (ulonglong *)*param_1;
    }
    if (puVar3 <= param_2) {
      puVar3 = param_1;
      if (0xf < uVar1) {
        puVar3 = (ulonglong *)*param_1;
      }
      if (param_2 < (void *)((longlong)puVar3 + param_1[2])) {
        puVar3 = param_1;
        if (0xf < uVar1) {
          puVar3 = (ulonglong *)*param_1;
        }
        puVar3 = (ulonglong *)
                 FUN_180001ce0((longlong *)param_1,(longlong *)param_1,
                               (longlong)param_2 - (longlong)puVar3,param_3);
        return puVar3;
      }
    }
  }
  if (param_3 == 0xffffffffffffffff) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    puVar3 = (ulonglong *)(*pcVar2)();
    return puVar3;
  }
  if (param_1[3] < param_3) {
    FUN_180002220(param_1,param_3,param_1[2]);
  }
  else if (param_3 == 0) {
    param_1[2] = 0;
    if (param_1[3] < 0x10) {
      *(undefined1 *)param_1 = 0;
      return param_1;
    }
    *(undefined1 *)*param_1 = 0;
    return param_1;
  }
  if (param_3 != 0) {
    puVar3 = param_1;
    if (0xf < param_1[3]) {
      puVar3 = (ulonglong *)*param_1;
    }
    if (param_3 != 0) {
      memcpy(puVar3,param_2,param_3);
    }
    param_1[2] = param_3;
    puVar3 = param_1;
    if (0xf < param_1[3]) {
      puVar3 = (ulonglong *)*param_1;
    }
    *(undefined1 *)((longlong)puVar3 + param_3) = 0;
  }
  return param_1;
}

