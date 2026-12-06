// rea decompile_all
// name: FUN_18003b870
// address: 0x18003b870
// body: available
// range: 0x18003b870-0x18003b945 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18003b870(_Container_base0 *param_1,undefined8 *param_2)

{
  char cVar1;
  _Container_base0 *p_Var2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined1 *puVar5;
  undefined1 local_48 [8];
  undefined8 *local_40;
  undefined8 local_38;
  undefined8 local_30;
  undefined8 local_28;
  undefined8 local_20;
  undefined8 local_18 [2];
  
  local_38 = FID_conflict_get_allocator(param_2,local_48 + 1);
  FID_conflict_get_allocator(param_1,local_48 + 2);
  cVar1 = operator==<>();
  if (cVar1 == '\0') {
    puVar3 = FUN_180035700((longlong)param_2,&local_20);
    local_40 = FUN_18003b250(&local_30,*puVar3);
    puVar3 = FUN_180016770(param_2,&local_28);
    puVar3 = FUN_18003b250(local_18,*puVar3);
    FUN_180040b30((longlong *)param_1,*puVar3,*local_40);
  }
  else {
    puVar5 = local_48;
    for (lVar4 = 1; lVar4 != 0; lVar4 = lVar4 + -1) {
      *puVar5 = 0;
      puVar5 = puVar5 + 1;
    }
    p_Var2 = (_Container_base0 *)FUN_180002550(param_2);
    FUN_180006ad0(param_1,p_Var2);
  }
  return;
}

