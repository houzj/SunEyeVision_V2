// rea decompile_all
// name: FUN_180004810
// address: 0x180004810
// body: available
// range: 0x180004810-0x180004920 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_180004810(longlong *param_1,int *param_2)

{
  bool bVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined1 local_48;
  undefined1 local_47 [7];
  longlong local_40;
  undefined8 local_38;
  int *local_30;
  longlong local_28;
  undefined8 local_20;
  undefined8 local_18;
  undefined8 local_10 [2];
  
  FUN_180006da0(param_1,&local_40,param_2);
  plVar2 = FUN_180006d70(param_1,&local_20);
  bVar1 = FUN_180007050(&local_40,plVar2);
  if (!bVar1) {
    lVar3 = FUN_180007090(&local_40);
    local_30 = (int *)FUN_180006de0(param_1,lVar3);
    uVar4 = FUN_180001580(param_1,local_47);
    bVar1 = FUN_180006e10(uVar4,param_2,local_30);
    if (!bVar1) goto LAB_18000490e;
  }
  local_28 = local_40;
  local_38 = FUN_180002550(&local_48);
  puVar5 = FUN_180008890(&local_18,param_2);
  plVar2 = FUN_1800088c0(param_1,local_10,local_28,&DAT_180068173,puVar5,local_38);
  local_40 = *plVar2;
LAB_18000490e:
  lVar3 = FUN_180007030(&local_40);
  return lVar3 + 4;
}

