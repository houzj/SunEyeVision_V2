// rea decompile_all
// name: FUN_18004dfb0
// address: 0x18004dfb0
// body: available
// range: 0x18004dfb0-0x18004e58c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_18004dfb0(longlong *param_1)

{
  byte bVar1;
  bool bVar2;
  char cVar3;
  int iVar4;
  uint uVar5;
  longlong lVar6;
  undefined8 *puVar7;
  wchar_t *_Filename;
  byte *pbVar8;
  char *pcVar9;
  undefined8 uVar10;
  undefined1 auStack_6a8 [32];
  char local_688;
  longlong *local_680;
  undefined4 local_678;
  FILE *local_670;
  longlong local_668;
  longlong local_660;
  longlong local_658;
  _Container_base0 *local_650;
  _String_val<std::_Simple_types<char>_> *local_648;
  longlong local_640;
  longlong local_638;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_630;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_628;
  undefined8 local_620;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_618;
  undefined8 local_610;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_608;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_600;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_5f8;
  longlong local_5f0;
  _Container_base0 local_5e8 [24];
  undefined8 local_5d0;
  undefined8 local_5c8 [2];
  undefined8 local_5b8 [2];
  longlong local_5a8 [98];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_298 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_278 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_258 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_238 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_218 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_1f8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_1d8 [64];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_198 [64];
  CRecentDockSiteInfo local_158 [320];
  ulonglong local_18;
  
  local_5d0 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_6a8;
  local_678 = 0;
  FUN_180002c00(local_278);
  lVar6 = FUN_180003ee0((longlong)local_278);
  FID_conflict_erase((undefined8 *)local_278,lVar6 - 4,4);
  local_630 = FUN_180002a00(local_1f8);
  local_5f8 = local_630;
  local_628 = FUN_180008600(local_238,(undefined8 *)local_630,(short *)&DAT_180057f7c);
  local_600 = local_628;
  local_618 = FUN_18004f3f0(local_218,(undefined8 *)local_628,(undefined8 *)local_278);
  local_608 = local_618;
  FUN_180008600(local_258,(undefined8 *)local_618,L".xml");
  ~basic_string<>((undefined8 *)local_218);
  ~basic_string<>((undefined8 *)local_238);
  ~basic_string<>((undefined8 *)local_1f8);
  vector<>((undefined8 *)local_5e8);
  puVar7 = FUN_18004f450(local_5c8,"Input","DynamicInData");
  FUN_18004f4a0(local_198,(longlong)puVar7);
  FUN_18004ed30(local_5e8,local_198);
  FUN_180032df0((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_198);
  puVar7 = FUN_18004f450(local_5b8,"Output","DynamicOutData");
  FUN_18004f4a0(local_1d8,(longlong)puVar7);
  FUN_18004ed30(local_5e8,local_1d8);
  FUN_180032df0((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_1d8);
  local_650 = local_5e8;
  FUN_180016770((undefined8 *)local_650,&local_668);
  FUN_180035700((longlong)local_650,&local_638);
  do {
    bVar2 = FID_conflict_operator__(&local_668,&local_638);
    if (!bVar2) {
      FUN_18004eeb0(local_5e8);
      ~basic_string<>((undefined8 *)local_258);
      ~basic_string<>((undefined8 *)local_278);
      return local_678;
    }
    local_648 = (_String_val<std::_Simple_types<char>_> *)FUN_180009510(&local_668);
    local_670 = (FILE *)0x0;
    _Filename = (wchar_t *)FUN_180004450((undefined8 *)local_258);
    local_670 = _wfopen(_Filename,L"rb");
    if (local_670 == (FILE *)0x0) {
      local_678 = 0xe0000201;
    }
    else {
      basic_string<>(local_298,"");
      FUN_180011300(local_5a8,1,0);
      iVar4 = FUN_180011860(local_5a8,local_670);
      if (iVar4 == 0) {
        local_660 = FUN_18001b7b0((longlong)local_5a8);
        if (local_660 == 0) {
          FUN_180011470(local_5a8);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_298);
        }
        else {
          local_658 = FUN_18001b690(local_660,(char *)0x0);
          if (local_658 == 0) {
            FUN_180011470(local_5a8);
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_298);
          }
          else {
            local_680 = (longlong *)FUN_18001b690(local_658,(char *)0x0);
            if (local_680 == (longlong *)0x0) {
              FUN_180011470(local_5a8);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_298);
            }
            else {
              local_688 = '\0';
              for (; local_680 != (longlong *)0x0;
                  local_680 = (longlong *)FUN_18001b6c0((longlong)local_680,(char *)0x0)) {
                lVar6 = FUN_1800109a0((longlong)local_680,"Name",(char *)0x0);
                if (lVar6 != 0) {
                  local_640 = FUN_180003ec0(local_648);
                  pbVar8 = (byte *)FUN_1800109a0((longlong)local_680,"Name",(char *)0x0);
                  lVar6 = local_640 - (longlong)pbVar8;
                  do {
                    bVar1 = *pbVar8;
                    if (bVar1 != pbVar8[lVar6]) {
                      uVar5 = -(uint)(bVar1 < pbVar8[lVar6]) | 1;
                      goto LAB_18004e3b3;
                    }
                    pbVar8 = pbVar8 + 1;
                  } while (bVar1 != 0);
                  uVar5 = 0;
LAB_18004e3b3:
                  if (uVar5 == 0) {
                    local_688 = '\x01';
                    break;
                  }
                }
              }
              if (local_688 == '\0') {
                FUN_180011470(local_5a8);
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_298);
              }
              else {
                FUN_180012010((undefined8 *)local_158,0,0,0);
                cVar3 = (**(code **)(*local_680 + 0x70))(local_680,local_158);
                if (cVar3 != '\0') {
                  FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_298,"<ParamRoot>\n<Categorys>\n");
                  pcVar9 = (char *)FUN_18001b7d0((longlong)local_158);
                  FUN_180008b90((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_298,pcVar9);
                  FUN_180008b90((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_298,"</Categorys>\n</ParamRoot>\n");
                  local_620 = FUN_180003ee0((longlong)local_298);
                  local_610 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_298);
                  uVar10 = FUN_180003ec0(local_648 + 0x20);
                  local_5f0 = *param_1;
                  (**(code **)(local_5f0 + 0x18))(param_1,uVar10);
                }
                CRecentDockSiteInfo::~CRecentDockSiteInfo(local_158);
                FUN_180011470(local_5a8);
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_298);
              }
            }
          }
        }
      }
      else {
        local_678 = 0xe0000201;
        FUN_180011470(local_5a8);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_298
                       );
      }
    }
    if (local_670 != (FILE *)0x0) {
      fclose(local_670);
    }
    FUN_18004ef20(&local_668);
  } while( true );
}

