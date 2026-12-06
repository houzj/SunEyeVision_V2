// rea decompile_all
// name: FUN_180039e30
// address: 0x180039e30
// body: available
// range: 0x180039e30-0x180039ef3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180039e30(undefined8 param_1,void *param_2)

{
  void *pvVar1;
  char *pcVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 local_28;
  undefined1 local_27 [7];
  void *local_20;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_18;
  
  local_20 = param_2;
  while( true ) {
    pvVar1 = local_20;
    pcVar2 = (char *)FUN_1800081a0((longlong)local_20);
    if (*pcVar2 != '\0') break;
    puVar3 = (undefined8 *)FUN_1800081b0((longlong)local_20);
    FUN_180039e30(param_1,(void *)*puVar3);
    puVar3 = (undefined8 *)FUN_180002550(local_20);
    local_20 = (void *)*puVar3;
    lVar4 = FUN_180016de0((longlong)pvVar1);
    local_18 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
               FUN_180002550(lVar4);
    uVar5 = Getal(param_1,&local_28);
    FUN_1800407c0(uVar5,local_18);
    uVar5 = Getal(param_1,local_27);
    deallocate(uVar5,pvVar1);
  }
  return;
}

