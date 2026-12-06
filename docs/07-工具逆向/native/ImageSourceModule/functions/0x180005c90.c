// rea decompile_all
// name: FUN_180005c90
// address: 0x180005c90
// body: available
// range: 0x180005c90-0x180005d5c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180005c90(longlong *param_1,longlong param_2,char param_3)

{
  longlong lVar1;
  
  if ((char)param_1[1] != '\0') {
    *(undefined1 *)(param_1 + 1) = 0;
    (**(code **)(*param_1 + 0x70))(param_1,0x3e);
  }
  if (param_3 != '\0') goto LAB_180005ced;
  if ((char)param_1[0xe] == '\0') {
    if (*(int *)((longlong)param_1 + 0x84) < 0) {
      (**(code **)(*param_1 + 0x70))(param_1,10);
      goto LAB_180005cda;
    }
  }
  else {
LAB_180005cda:
    (**(code **)(*param_1 + 0x58))(param_1,(int)param_1[0x10]);
  }
  *(undefined1 *)(param_1 + 0xe) = 0;
LAB_180005ced:
  FUN_180006b60(param_1 + 2,*(int *)((longlong)param_1 + 0x6c) + 1);
  *(longlong *)(param_1[2] + (longlong)*(int *)((longlong)param_1 + 0x6c) * 8) = param_2;
  *(int *)((longlong)param_1 + 0x6c) = *(int *)((longlong)param_1 + 0x6c) + 1;
  (**(code **)(*param_1 + 0x68))(param_1,&DAT_18002daf8);
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (*(char *)(param_2 + lVar1) != '\0');
  (**(code **)(*param_1 + 0x68))(param_1,param_2);
  *(int *)(param_1 + 0x10) = (int)param_1[0x10] + 1;
  *(undefined1 *)(param_1 + 1) = 1;
  return;
}

