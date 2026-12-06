// rea decompile_all
// name: FUN_180005810
// address: 0x180005810
// body: available
// range: 0x180005810-0x180005968 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180005810(undefined8 *param_1)

{
  int iVar1;
  undefined1 *puVar2;
  void *_Dst;
  longlong lVar3;
  
  *param_1 = tinyxml2::XMLPrinter::vftable;
  *(undefined1 *)(param_1 + 1) = 0;
  param_1[2] = param_1 + 3;
  *(undefined4 *)(param_1 + 0xd) = 10;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  *(undefined1 *)(param_1 + 0xe) = 1;
  param_1[0xf] = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  *(undefined4 *)((longlong)param_1 + 0x84) = 0xffffffff;
  *(undefined2 *)(param_1 + 0x11) = 1;
  param_1[0x22] = param_1 + 0x23;
  *(undefined8 *)((longlong)param_1 + 300) = 0x14;
  puVar2 = (undefined1 *)((longlong)param_1 + 0xca);
  lVar3 = 0x40;
  do {
    puVar2[-0x40] = 0;
    *puVar2 = 0;
    puVar2 = puVar2 + 1;
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  *(undefined1 *)((longlong)param_1 + 0xac) = 1;
  *(undefined2 *)(param_1 + 0x16) = 0x101;
  *(undefined1 *)((longlong)param_1 + 0xc6) = 1;
  *(undefined1 *)(param_1 + 0x19) = 1;
  *(undefined1 *)(param_1 + 0x1e) = 1;
  *(undefined1 *)((longlong)param_1 + 0x106) = 1;
  *(undefined1 *)(param_1 + 0x21) = 1;
  if (*(int *)((longlong)param_1 + 300) < *(int *)(param_1 + 0x26) + 1) {
    iVar1 = (*(int *)(param_1 + 0x26) + 1) * 2;
    _Dst = operator_new__((longlong)iVar1);
    memcpy(_Dst,(void *)param_1[0x22],(longlong)*(int *)(param_1 + 0x26));
    if ((undefined8 *)param_1[0x22] != param_1 + 0x23) {
      operator_delete__((undefined8 *)param_1[0x22]);
    }
    param_1[0x22] = _Dst;
    *(int *)((longlong)param_1 + 300) = iVar1;
  }
  *(undefined1 *)((longlong)*(int *)(param_1 + 0x26) + param_1[0x22]) = 0;
  *(int *)(param_1 + 0x26) = *(int *)(param_1 + 0x26) + 1;
  return param_1;
}

