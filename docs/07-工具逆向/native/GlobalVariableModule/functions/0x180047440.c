// rea decompile_all
// name: FUN_180047440
// address: 0x180047440
// body: available
// range: 0x180047440-0x1800475e8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_180047440(longlong *param_1,longlong param_2,undefined8 param_3,undefined1 param_4)

{
  char *pcVar1;
  undefined1 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined1 local_58 [8];
  longlong local_50;
  longlong local_48;
  longlong *local_40;
  longlong *local_38;
  longlong local_28;
  longlong local_20;
  longlong *local_18;
  undefined8 local_10;
  
  local_10 = 0xfffffffffffffffe;
  local_48 = *param_1;
  pcVar1 = (char *)FUN_1800081a0(param_2);
  if (*pcVar1 == '\0') {
    puVar2 = local_58;
    for (lVar4 = 1; puVar2 = puVar2 + 1, lVar4 != 0; lVar4 = lVar4 + -1) {
      *puVar2 = 0;
    }
    puVar2 = local_58;
    for (lVar4 = 1; lVar4 != 0; lVar4 = lVar4 + -1) {
      *puVar2 = 0;
      puVar2 = puVar2 + 1;
    }
    local_50 = FUN_18004b720(param_1,param_2);
    *(undefined8 *)(local_50 + 8) = param_3;
    puVar2 = (undefined1 *)FUN_18000b830(param_2);
    *(undefined1 *)(local_50 + 0x18) = *puVar2;
    pcVar1 = (char *)FUN_1800081a0(local_48);
    if (*pcVar1 != '\0') {
      local_48 = local_50;
    }
    local_18 = (longlong *)FUN_180002550(param_2);
    local_28 = FUN_180047440(param_1,*local_18,local_50,param_4);
    local_40 = (longlong *)FUN_180002550(local_50);
    *local_40 = local_28;
    local_38 = (longlong *)FUN_1800081b0(param_2);
    local_20 = FUN_180047440(param_1,*local_38,local_50,param_4);
    plVar3 = (longlong *)FUN_1800081b0(local_50);
    *plVar3 = local_20;
  }
  return local_48;
}

