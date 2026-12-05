// rea decompile_all
// name: FUN_180037220
// address: 0x180037220
// body: available
// range: 0x180037220-0x1800372a2 inclusive
// range: 0x1800372a5-0x180037323 inclusive
// range: 0x180037329-0x180037537 inclusive
// range: 0x18003753a-0x180037605 inclusive
// range: 0x180037614-0x18003762b inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180037220(basic_streambuf<char,std::char_traits<char>_> *param_1)

{
  undefined1 uVar1;
  bool bVar2;
  char *pcVar3;
  undefined7 extraout_var;
  ulonglong uVar4;
  undefined7 extraout_var_00;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined7 extraout_var_01;
  void *_Src;
  undefined7 extraout_var_02;
  undefined1 auStackY_108 [32];
  char local_c8;
  char local_c7 [3];
  int local_c4;
  int local_c0;
  int local_bc;
  uint local_b8;
  uint local_b4;
  uint local_b0;
  uint local_ac;
  uint local_a8;
  char *local_a0;
  char *local_98;
  char *local_90;
  longlong local_88;
  char *local_80;
  char *local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_68 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_108;
  pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
  if (pcVar3 != (char *)0x0) {
    local_98 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
    pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::egptr(param_1);
    if (local_98 < pcVar3) {
      pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::_Gninc(param_1);
      uVar1 = FUN_180001980(pcVar3);
      return CONCAT71(extraout_var,uVar1);
    }
  }
  if (*(longlong *)(param_1 + 0x90) == 0) {
    uVar4 = FUN_180001a20();
  }
  else {
    FUN_18003ae00(param_1);
    if (*(longlong *)(param_1 + 0x78) == 0) {
      local_c7[1] = 0;
      bVar2 = FUN_18001be70(local_c7 + 1,*(FILE **)(param_1 + 0x90));
      if (bVar2) {
        uVar1 = FUN_180001980(local_c7 + 1);
        local_b8 = (uint)CONCAT71(extraout_var_00,uVar1);
      }
      else {
        uVar5 = FUN_180001a20();
        local_b8 = (uint)uVar5;
      }
      uVar4 = (ulonglong)local_b8;
    }
    else {
      basic_string<>(local_38);
LAB_180037337:
      do {
        local_bc = fgetc(*(FILE **)(param_1 + 0x90));
        if (local_bc == -1) {
          uVar5 = FUN_180001a20();
          local_a8 = (uint)uVar5;
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_38);
          return (ulonglong)local_a8;
        }
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,1,
                   (char)local_bc);
        local_78 = local_c7;
        puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_38,&local_40);
        local_88 = FUN_180009510(puVar6);
        lVar7 = FUN_180003ee0((longlong)local_38);
        local_90 = (char *)(local_88 + lVar7);
        puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_38,&local_50);
        pcVar3 = (char *)FUN_180009510(puVar6);
        local_c0 = std::codecvt<char,char,int>::in
                             (*(codecvt<char,char,int> **)(param_1 + 0x78),(int *)(param_1 + 0x84),
                              pcVar3,local_90,&local_a0,&local_c8,local_78,&local_80);
        if (local_c0 < 0) {
LAB_1800375e5:
          uVar5 = FUN_180001a20();
          local_ac = (uint)uVar5;
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_38);
          return (ulonglong)local_ac;
        }
        if (local_c0 < 2) {
          if (local_80 != &local_c8) {
            puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_38,&local_60
                                       );
            local_70 = FUN_180009510(puVar6);
            uVar5 = FUN_180003ee0((longlong)local_38);
            local_c4 = ((int)local_70 + (int)uVar5) - (int)local_a0;
            while (0 < local_c4) {
              local_c4 = local_c4 + -1;
              ungetc((int)local_a0[local_c4],*(FILE **)(param_1 + 0x90));
            }
            uVar1 = FUN_180001980(&local_c8);
            local_b4 = (uint)CONCAT71(extraout_var_01,uVar1);
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_38);
            return (ulonglong)local_b4;
          }
          puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_38,&local_58);
          lVar7 = FUN_180009510(puVar6);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::erase
                    ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,0,
                     (longlong)local_a0 - lVar7);
          goto LAB_180037337;
        }
        if (local_c0 != 3) goto LAB_1800375e5;
        lVar7 = FUN_180003ee0((longlong)local_38);
      } while (lVar7 == 0);
      puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_38,&local_48);
      _Src = (void *)FUN_180009510(puVar6);
      memcpy_s(&local_c8,1,_Src,1);
      uVar1 = FUN_180001980(&local_c8);
      local_b0 = (uint)CONCAT71(extraout_var_02,uVar1);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
      uVar4 = (ulonglong)local_b0;
    }
  }
  return uVar4;
}

