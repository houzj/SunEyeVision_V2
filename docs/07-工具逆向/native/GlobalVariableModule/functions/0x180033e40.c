// rea decompile_all
// name: FUN_180033e40
// address: 0x180033e40
// body: available
// range: 0x180033e40-0x18003406c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180033e40(longlong param_1,char *param_2,undefined4 *param_3)

{
  bool bVar1;
  longlong *plVar2;
  longlong lVar3;
  int *piVar4;
  undefined4 *puVar5;
  undefined1 auStack_e8 [32];
  int local_c8;
  int local_c4;
  int local_c0;
  longlong local_b8;
  longlong local_b0;
  longlong local_a8;
  undefined8 *local_a0;
  longlong local_98;
  undefined8 local_90;
  undefined8 local_88;
  longlong local_80 [2];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_70 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_50 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_30 [32];
  ulonglong local_10;
  
  local_88 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStack_e8;
  FUN_18001b1e0(local_80,(LPCRITICAL_SECTION)(param_1 + 0x105f8));
  basic_string<>(local_70,param_2);
  FUN_180035ce0((longlong *)(param_1 + 0x105e8),&local_a8,
                (_String_val<std::_Simple_types<char>_> *)local_70);
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70);
  plVar2 = FUN_180006d70((undefined8 *)(param_1 + 0x105e8),&local_90);
  bVar1 = FUN_180016070(&local_a8,plVar2);
  if (bVar1) {
    lVar3 = FUN_1800166f0(&local_a8);
    *param_3 = *(undefined4 *)(lVar3 + 0x20);
  }
  else {
    local_c8 = -1;
    local_a0 = (undefined8 *)(param_1 + 0x105e8);
    FUN_18000b560(local_a0,&local_b8);
    FUN_180006d70(local_a0,&local_98);
    while( true ) {
      bVar1 = FUN_180016070(&local_b8,&local_98);
      if (!bVar1) break;
      local_b0 = FUN_180016030(&local_b8);
      if (*(int *)(local_b0 + 0x20) < local_c8) {
        local_c4 = local_c8;
      }
      else {
        local_c4 = *(int *)(local_b0 + 0x20);
      }
      local_c8 = local_c4;
      FUN_180016050(&local_b8);
    }
    basic_string<>(local_50,param_2);
    local_c0 = local_c8 + 1;
    piVar4 = (int *)FUN_180035e00((longlong *)(param_1 + 0x105e8),
                                  (_String_val<std::_Simple_types<char>_> *)local_50);
    *piVar4 = local_c0;
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_50);
    basic_string<>(local_30,param_2);
    puVar5 = (undefined4 *)
             FUN_180035e00((longlong *)(param_1 + 0x105e8),
                           (_String_val<std::_Simple_types<char>_> *)local_30);
    *param_3 = *puVar5;
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_30);
  }
  FUN_18001b230(local_80);
  return;
}

