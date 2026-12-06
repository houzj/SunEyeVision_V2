// rea decompile_all
// name: FUN_180006500
// address: 0x180006500
// body: available
// range: 0x180006500-0x1800065d0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180006500(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  if (*(longlong *)(param_1 + 0x68) == 0) {
    puVar2 = operator_new(0xff0);
    if (puVar2 == (void *)0x0) {
      puVar2 = (undefined8 *)0x0;
    }
    else {
      memset(puVar2,0,0xff0);
    }
    FUN_180006b60((undefined8 *)(param_1 + 8),*(int *)(param_1 + 100) + 1);
    iVar4 = 1;
    *(undefined8 **)(*(longlong *)(param_1 + 8) + (longlong)*(int *)(param_1 + 100) * 8) = puVar2;
    *(int *)(param_1 + 100) = *(int *)(param_1 + 100) + 1;
    lVar6 = 0x21;
    puVar5 = puVar2;
    do {
      lVar3 = (longlong)iVar4;
      iVar4 = iVar4 + 1;
      *puVar5 = puVar2 + lVar3 * 0xf;
      lVar6 = lVar6 + -1;
      puVar5 = puVar5 + 0xf;
    } while (lVar6 != 0);
    puVar2[0x1ef] = 0;
    *(undefined8 **)(param_1 + 0x68) = puVar2;
  }
  puVar2 = *(undefined8 **)(param_1 + 0x68);
  uVar1 = *puVar2;
  *(int *)(param_1 + 0x70) = *(int *)(param_1 + 0x70) + 1;
  *(undefined8 *)(param_1 + 0x68) = uVar1;
  if (*(int *)(param_1 + 0x78) < *(int *)(param_1 + 0x70)) {
    *(int *)(param_1 + 0x78) = *(int *)(param_1 + 0x70);
  }
  *(int *)(param_1 + 0x74) = *(int *)(param_1 + 0x74) + 1;
  *(int *)(param_1 + 0x7c) = *(int *)(param_1 + 0x7c) + 1;
  return puVar2;
}

