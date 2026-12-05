// rea decompile_all
// name: FUN_180011a40
// address: 0x180011a40
// body: available
// range: 0x180011a40-0x180011ba9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_180011a40(longlong *param_1,char *param_2,longlong param_3)

{
  bool bVar1;
  undefined4 uVar2;
  void *pvVar3;
  longlong lVar4;
  char *pcVar5;
  longlong local_res18;
  longlong local_38;
  
  FUN_1800115b0((longlong)param_1);
  if (((param_3 == 0) || (param_2 == (char *)0x0)) || (*param_2 == '\0')) {
    FUN_180011cb0((longlong)param_1,0xd,0,(char *)0x0);
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
  }
  else {
    local_res18 = param_3;
    if (param_3 == -1) {
      local_38 = -1;
      do {
        local_res18 = local_38 + 1;
        local_38 = local_res18;
      } while (param_2[local_res18] != '\0');
    }
    pvVar3 = operator_new(local_res18 + 1);
    param_1[0x13] = (longlong)pvVar3;
    pcVar5 = (char *)param_1[0x13];
    for (lVar4 = local_res18; lVar4 != 0; lVar4 = lVar4 + -1) {
      *pcVar5 = *param_2;
      param_2 = param_2 + 1;
      pcVar5 = pcVar5 + 1;
    }
    *(undefined1 *)(param_1[0x13] + local_res18) = 0;
    FUN_180011ec0(param_1);
    bVar1 = FUN_18000da20((longlong)param_1);
    if (bVar1) {
      FUN_18000f1d0((longlong)param_1);
      FUN_180013060((longlong)(param_1 + 0x21));
      FUN_180013060((longlong)(param_1 + 0x31));
      FUN_180013060((longlong)(param_1 + 0x41));
      FUN_180013060((longlong)(param_1 + 0x51));
    }
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
  }
  return uVar2;
}

