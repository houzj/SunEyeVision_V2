// rea decompile_all
// name: FUN_1800052d0
// address: 0x1800052d0
// body: available
// range: 0x1800052d0-0x1800053d8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800052d0(longlong param_1)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  
  FUN_180003ad0(param_1);
  iVar1 = *(int *)(param_1 + 0x104);
  while (iVar1 != 0) {
    plVar2 = (longlong *)**(undefined8 **)(param_1 + 0xa8);
    lVar3 = plVar2[2];
    if (lVar3 == 0) {
      (**(code **)(*(longlong *)plVar2[0xc] + 0x20))();
    }
    else {
      if (plVar2 == *(longlong **)(lVar3 + 0x38)) {
        *(longlong *)(lVar3 + 0x38) = (*(longlong **)(lVar3 + 0x38))[10];
      }
      if (plVar2 == *(longlong **)(lVar3 + 0x40)) {
        *(longlong *)(lVar3 + 0x40) = (*(longlong **)(lVar3 + 0x40))[9];
      }
      if (plVar2[9] != 0) {
        *(longlong *)(plVar2[9] + 0x50) = plVar2[10];
      }
      if (plVar2[10] != 0) {
        *(longlong *)(plVar2[10] + 0x48) = plVar2[9];
      }
      plVar2[10] = 0;
      plVar2[9] = 0;
      plVar2[2] = 0;
    }
    FUN_180003ef0(plVar2);
    iVar1 = *(int *)(param_1 + 0x104);
  }
  *(undefined4 *)(param_1 + 0x6c) = 0;
  *(undefined4 *)(param_1 + 0x90) = 0;
  if ((*(uint *)(param_1 + 0x78) & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 0x80));
  }
  *(undefined4 *)(param_1 + 0x78) = 0;
  *(undefined8 *)(param_1 + 0x80) = 0;
  *(undefined8 *)(param_1 + 0x88) = 0;
  operator_delete__(*(void **)(param_1 + 0x98));
  *(undefined8 *)(param_1 + 0x98) = 0;
  *(undefined4 *)(param_1 + 0xa4) = 0;
  return;
}

