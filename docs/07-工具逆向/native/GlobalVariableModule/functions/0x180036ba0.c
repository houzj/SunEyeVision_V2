// rea decompile_all
// name: FUN_180036ba0
// address: 0x180036ba0
// body: available
// range: 0x180036ba0-0x180036c01 inclusive
// range: 0x180036c07-0x180036c7c inclusive
// range: 0x180036c7f-0x180036d00 inclusive
// range: 0x180036d06-0x180036fb6 inclusive
// range: 0x180036fc5-0x180036fdc inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180036ba0(basic_streambuf<char,std::char_traits<char>_> *param_1,uint param_2)

{
  bool bVar1;
  char cVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined4 extraout_var;
  char *pcVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  void *_Str;
  size_t sVar9;
  uint local_res10 [6];
  undefined1 auStackY_f8 [32];
  char local_b8;
  char local_b7;
  char local_b6;
  int local_b4;
  uint local_b0;
  uint local_ac;
  size_t local_a8;
  int local_a0;
  uint local_9c;
  uint local_98;
  uint local_94;
  uint local_90;
  uint local_8c;
  undefined4 local_88;
  char *local_80;
  char *local_78;
  char *local_70;
  longlong local_68;
  char *local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined8 local_38;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_30 [32];
  ulonglong local_10;
  
  local_58 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStackY_f8;
  local_res10[0] = param_2;
  uVar4 = FUN_180001a20();
  local_a0 = (int)uVar4;
  bVar1 = eq_int_type(&local_a0,(int *)local_res10);
  if (bVar1) {
    uVar3 = not_eof(local_res10);
    uVar6 = CONCAT44(extraout_var,uVar3);
  }
  else {
    pcVar5 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
    if (pcVar5 != (char *)0x0) {
      local_78 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
      pcVar5 = std::basic_streambuf<char,std::char_traits<char>_>::epptr(param_1);
      if (local_78 < pcVar5) {
        local_b6 = FUN_180001980((undefined1 *)local_res10);
        pcVar5 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
        *pcVar5 = local_b6;
        return (ulonglong)local_res10[0];
      }
    }
    if (*(longlong *)(param_1 + 0x90) == 0) {
      uVar6 = FUN_180001a20();
    }
    else {
      FUN_18003ae00(param_1);
      if (*(longlong *)(param_1 + 0x78) == 0) {
        cVar2 = FUN_180001980((undefined1 *)local_res10);
        bVar1 = FUN_18001beb0(cVar2,*(FILE **)(param_1 + 0x90));
        if (bVar1) {
          local_ac = local_res10[0];
        }
        else {
          uVar4 = FUN_180001a20();
          local_ac = (uint)uVar4;
        }
        uVar6 = (ulonglong)local_ac;
      }
      else {
        local_88 = 8;
        local_b8 = FUN_180001980((undefined1 *)local_res10);
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
        basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_30,8,'\0');
        while( true ) {
          puVar7 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_48);
          local_68 = FUN_180009510(puVar7);
          lVar8 = FUN_180003ee0((longlong)local_30);
          local_80 = (char *)(local_68 + lVar8);
          puVar7 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_38);
          pcVar5 = (char *)FUN_180009510(puVar7);
          local_b4 = std::codecvt<char,char,int>::out
                               (*(codecvt<char,char,int> **)(param_1 + 0x78),(int *)(param_1 + 0x84)
                                ,&local_b8,&local_b7,&local_60,pcVar5,local_80,&local_70);
          if (local_b4 < 0) break;
          if (1 < local_b4) {
            if (local_b4 == 3) {
              bVar1 = FUN_18001beb0(local_b8,*(FILE **)(param_1 + 0x90));
              if (bVar1) {
                local_b0 = local_res10[0];
              }
              else {
                uVar4 = FUN_180001a20();
                local_b0 = (uint)uVar4;
              }
              local_9c = local_b0;
              ~basic_string<>(local_30);
              return (ulonglong)local_9c;
            }
            break;
          }
          puVar7 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_50);
          lVar8 = FUN_180009510(puVar7);
          local_a8 = (longlong)local_70 - lVar8;
          if (local_a8 != 0) {
            puVar7 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_40
                                       );
            _Str = (void *)FUN_180009510(puVar7);
            sVar9 = fwrite(_Str,1,local_a8,*(FILE **)(param_1 + 0x90));
            if (local_a8 != sVar9) {
              uVar4 = FUN_180001a20();
              local_8c = (uint)uVar4;
              ~basic_string<>(local_30);
              return (ulonglong)local_8c;
            }
          }
          param_1[0x81] = (basic_streambuf<char,std::char_traits<char>_>)0x1;
          if (local_60 != &local_b8) {
            local_98 = local_res10[0];
            ~basic_string<>(local_30);
            return (ulonglong)local_98;
          }
          if (local_a8 == 0) {
            uVar6 = FUN_180003ee0((longlong)local_30);
            if (0x1f < uVar6) {
              uVar4 = FUN_180001a20();
              local_90 = (uint)uVar4;
              ~basic_string<>(local_30);
              return (ulonglong)local_90;
            }
            std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
                      (local_30,8,'\0');
          }
        }
        uVar4 = FUN_180001a20();
        local_94 = (uint)uVar4;
        ~basic_string<>(local_30);
        uVar6 = (ulonglong)local_94;
      }
    }
  }
  return uVar6;
}

