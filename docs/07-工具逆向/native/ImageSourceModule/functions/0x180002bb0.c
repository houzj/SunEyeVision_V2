// rea decompile_all
// name: FUN_180002bb0
// address: 0x180002bb0
// body: available
// range: 0x180002bb0-0x180002c4e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_180002bb0(longlong param_1,int param_2,int param_3)

{
  undefined1 auVar1 [16];
  longlong *plVar2;
  ulonglong uVar3;
  uint uVar4;
  
  if ((param_2 < 0) || (0x7fffffff - param_2 < 1)) {
    return (longlong *)0x0;
  }
  uVar4 = param_2 + 8U & 0xfffffff8;
  if (param_2 + 1 <= (int)uVar4) {
    if (uVar4 == 0) {
      uVar3 = 0;
    }
    else {
      auVar1._8_8_ = 0;
      auVar1._0_8_ = (longlong)(int)uVar4;
      if (SUB168((ZEXT416(0) << 0x40 | ZEXT816(0xffffffffffffffff)) / auVar1,0) <
          (ulonglong)(longlong)param_3) {
        return (longlong *)0x0;
      }
      uVar3 = (longlong)(int)uVar4 * (longlong)param_3;
      if (0xffffffffffffffe7 < uVar3) {
        return (longlong *)0x0;
      }
    }
    plVar2 = (longlong *)
             (**(code **)**(undefined8 **)(param_1 + 8))(*(undefined8 **)(param_1 + 8),uVar3 + 0x18)
    ;
    if (plVar2 != (longlong *)0x0) {
      *plVar2 = param_1;
      *(undefined4 *)(plVar2 + 2) = 1;
      *(uint *)((longlong)plVar2 + 0xc) = uVar4 - 1;
      *(undefined4 *)(plVar2 + 1) = 0;
      return plVar2;
    }
  }
  return (longlong *)0x0;
}

