// rea decompile_all
// name: FUN_180006180
// address: 0x180006180
// body: available
// range: 0x180006180-0x180006291 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180006180(longlong *param_1,longlong *param_2,longlong param_3)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  byte *pbVar4;
  longlong lVar5;
  
  if (((undefined8 *)param_2[2] == (undefined8 *)0x0) ||
     (lVar2 = (*(code *)**(undefined8 **)param_2[2])(), lVar2 == 0)) {
    cVar1 = *(char *)((longlong)param_1 + 0x89);
  }
  else {
    cVar1 = (**(code **)(*param_1 + 0x50))(param_1,lVar2);
  }
  lVar2 = (**(code **)(*param_2 + 0x30))(param_2);
  if (lVar2 == 0) {
    lVar2 = FUN_180003340((uint *)(param_2 + 3));
  }
  else {
    lVar2 = 0;
  }
  uVar3 = FUN_180005c90(param_1,lVar2,cVar1);
  for (; param_3 != 0; param_3 = *(longlong *)(param_3 + 0x40)) {
    pbVar4 = (byte *)FUN_180003340((uint *)(param_3 + 0x20));
    lVar2 = FUN_180003340((uint *)(param_3 + 8));
    (**(code **)(*param_1 + 0x70))(param_1,0x20);
    lVar5 = -1;
    do {
      lVar5 = lVar5 + 1;
    } while (*(char *)(lVar2 + lVar5) != '\0');
    (**(code **)(*param_1 + 0x68))(param_1,lVar2);
    (**(code **)(*param_1 + 0x68))(param_1,&DAT_18002ddf0);
    FUN_180005b10(param_1,pbVar4,'\0');
    uVar3 = (**(code **)(*param_1 + 0x70))(param_1,0x22);
  }
  return CONCAT71((int7)((ulonglong)uVar3 >> 8),1);
}

