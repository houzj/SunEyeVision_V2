// rea decompile_all
// name: FUN_180004dd0
// address: 0x180004dd0
// body: available
// range: 0x180004dd0-0x180004ef6 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180004dd0(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  void *pvVar3;
  char *pcVar4;
  undefined8 *puVar5;
  void *_Dst;
  longlong lVar6;
  longlong lVar7;
  
  if (param_2 == 0) {
    param_2 = param_1[1];
  }
  lVar1 = (**(code **)(*param_1 + 0x30))();
  pvVar3 = (void *)0x0;
  if (lVar1 == 0) {
    pvVar3 = (void *)FUN_180003340((uint *)(param_1 + 3));
  }
  puVar2 = FUN_180006e70(param_2,(longlong *)(param_2 + 0x108));
  FUN_180003030((uint *)(puVar2 + 3),pvVar3);
  for (lVar1 = param_1[0xe]; lVar1 != 0; lVar1 = *(longlong *)(lVar1 + 0x40)) {
    pvVar3 = (void *)FUN_180003340((uint *)(lVar1 + 0x20));
    pcVar4 = (char *)FUN_180003340((uint *)(lVar1 + 8));
    puVar5 = FUN_1800048f0((longlong)puVar2,pcVar4);
    if ((*(uint *)(puVar5 + 4) & 0x200) != 0) {
      operator_delete__((void *)puVar5[5]);
    }
    *(undefined4 *)(puVar5 + 4) = 0;
    puVar5[5] = 0;
    puVar5[6] = 0;
    lVar6 = -1;
    do {
      lVar7 = lVar6;
      lVar6 = lVar7 + 1;
    } while (*(char *)(lVar6 + (longlong)pvVar3) != '\0');
    _Dst = operator_new__(lVar7 + 2);
    puVar5[5] = _Dst;
    memcpy(_Dst,pvVar3,lVar7 + 2);
    *(undefined4 *)(puVar5 + 4) = 0x200;
    puVar5[6] = puVar5[5] + lVar6;
  }
  return puVar2;
}

