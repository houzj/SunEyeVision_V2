// rea decompile_all
// name: FUN_180026f30
// address: 0x180026f30
// body: available
// range: 0x180026f30-0x18002706b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180026fc6 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_180026f30(longlong *param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  char cVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  uVar1 = param_1[3];
  plVar4 = param_1;
  if (0xf < uVar1) {
    plVar4 = (longlong *)*param_1;
  }
  if (plVar4 < (longlong *)0x18002f331) {
    plVar4 = param_1;
    if (0xf < uVar1) {
      plVar4 = (longlong *)*param_1;
    }
    if ("VisionMaster_GetCameraImageByParams_Mutex" < (char *)((longlong)plVar4 + param_1[2])) {
      plVar4 = param_1;
      if (0xf < uVar1) {
        plVar4 = (longlong *)*param_1;
      }
      plVar4 = FUN_180027070(param_1,uVar1,param_1,
                             (longlong)"VisionMaster_GetCameraImageByParams_Mutex" -
                             (longlong)plVar4,param_4);
      return plVar4;
    }
  }
  if (-param_1[2] - 1U <= param_4) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    plVar4 = (longlong *)(*pcVar2)();
    return plVar4;
  }
  if (param_4 != 0) {
    uVar1 = param_1[2] + param_4;
    cVar3 = FUN_180001e30(param_1,uVar1,'\0');
    if (cVar3 != '\0') {
      plVar5 = param_1;
      plVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar5 = (longlong *)*param_1;
        plVar4 = (longlong *)*param_1;
      }
      if (param_1[2] != 0) {
        memmove((void *)((longlong)plVar5 + param_4),plVar4,param_1[2]);
      }
      plVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar4 = (longlong *)*param_1;
      }
      if (param_4 != 0) {
        memcpy(plVar4,"VisionMaster_GetCameraImageByParams_Mutex",param_4);
      }
      param_1[2] = uVar1;
      plVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar4 = (longlong *)*param_1;
      }
      *(undefined1 *)((longlong)plVar4 + uVar1) = 0;
    }
  }
  return param_1;
}

