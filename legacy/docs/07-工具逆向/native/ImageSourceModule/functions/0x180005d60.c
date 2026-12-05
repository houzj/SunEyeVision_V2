// rea decompile_all
// name: FUN_180005d60
// address: 0x180005d60
// body: available
// range: 0x180005d60-0x180005e4c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180005d60(longlong *param_1,char param_2)

{
  longlong lVar1;
  undefined7 in_register_00000011;
  undefined *puVar2;
  undefined8 uVar3;
  longlong lVar4;
  
  *(int *)(param_1 + 0x10) = (int)param_1[0x10] + -1;
  *(int *)((longlong)param_1 + 0x6c) = *(int *)((longlong)param_1 + 0x6c) + -1;
  lVar1 = *(longlong *)(param_1[2] + (longlong)*(int *)((longlong)param_1 + 0x6c) * 8);
  if ((char)param_1[1] == '\0') {
    if ((*(int *)((longlong)param_1 + 0x84) < 0) && (param_2 == '\0')) {
      (**(code **)(*param_1 + 0x70))(param_1,CONCAT71(in_register_00000011,10));
      (**(code **)(*param_1 + 0x58))(param_1,(int)param_1[0x10]);
    }
    (**(code **)(*param_1 + 0x68))(param_1,&DAT_18002ddf8);
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(lVar1 + lVar4) != '\0');
    (**(code **)(*param_1 + 0x68))(param_1,lVar1);
    uVar3 = 1;
    puVar2 = &DAT_18002db38;
  }
  else {
    uVar3 = 2;
    puVar2 = &DAT_18002ddf4;
  }
  (**(code **)(*param_1 + 0x68))(param_1,puVar2,uVar3);
  if (*(int *)((longlong)param_1 + 0x84) == (int)param_1[0x10]) {
    *(undefined4 *)((longlong)param_1 + 0x84) = 0xffffffff;
  }
  if (((int)param_1[0x10] == 0) && (param_2 == '\0')) {
    (**(code **)(*param_1 + 0x70))(param_1,10);
  }
  *(undefined1 *)(param_1 + 1) = 0;
  return;
}

