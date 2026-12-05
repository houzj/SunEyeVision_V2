// rea decompile_all
// name: FUN_180025f70
// address: 0x180025f70
// body: available
// range: 0x180025f70-0x180026081 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180025fe9 to 0x180025e80 FUN_180025e80 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Ghidra Listing reports a terminal call at 0x18002600b with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong * FUN_180025f70(ulonglong *param_1,void *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  char cVar3;
  ulonglong *puVar4;
  
  if (param_2 != (void *)0x0) {
    uVar1 = param_1[3];
    puVar4 = param_1;
    if (7 < uVar1) {
      puVar4 = (ulonglong *)*param_1;
    }
    if (puVar4 <= param_2) {
      puVar4 = param_1;
      if (7 < uVar1) {
        puVar4 = (ulonglong *)*param_1;
      }
      if (param_2 < (void *)((longlong)puVar4 + param_1[2] * 2)) {
        puVar4 = param_1;
        if (7 < uVar1) {
          puVar4 = (ulonglong *)*param_1;
        }
        puVar4 = (ulonglong *)
                 FUN_180025e80((longlong *)param_1,param_1,(longlong)param_2 - (longlong)puVar4 >> 1
                               ,param_3);
        return puVar4;
      }
    }
  }
  if (param_3 < -param_1[2] - 1) {
    if (param_3 != 0) {
      uVar1 = param_1[2] + param_3;
      cVar3 = FUN_1800024e0(param_1,uVar1);
      if (cVar3 != '\0') {
        puVar4 = param_1;
        if (7 < param_1[3]) {
          puVar4 = (ulonglong *)*param_1;
        }
        if (param_3 != 0) {
          memcpy((void *)((longlong)puVar4 + param_1[2] * 2),param_2,param_3 * 2);
        }
        param_1[2] = uVar1;
        puVar4 = param_1;
        if (7 < param_1[3]) {
          puVar4 = (ulonglong *)*param_1;
        }
        *(undefined2 *)((longlong)puVar4 + uVar1 * 2) = 0;
      }
    }
    return param_1;
  }
  std::_Xlength_error("string too long");
  pcVar2 = (code *)swi(3);
  puVar4 = (ulonglong *)(*pcVar2)();
  return puVar4;
}

