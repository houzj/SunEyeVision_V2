// rea decompile_all
// name: FUN_180030470
// address: 0x180030470
// body: available
// range: 0x180030470-0x180030ea6 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180030470(longlong param_1,
             basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_2,char param_3)

{
  byte bVar1;
  char cVar2;
  bool bVar3;
  int iVar4;
  uint uVar5;
  longlong *plVar6;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar7;
  uint *puVar8;
  longlong lVar9;
  ulonglong uVar10;
  byte *pbVar11;
  char *pcVar12;
  undefined8 *puVar13;
  undefined1 *puVar14;
  undefined1 auStack_668 [32];
  char local_637 [7];
  undefined8 *local_630;
  shared_ptr<__ExceptionPtr> local_628 [16];
  ulonglong local_618;
  int local_610;
  ulonglong local_608;
  ulonglong local_600;
  undefined8 *local_5f8;
  undefined8 *local_5f0;
  undefined8 *local_5e8;
  undefined8 *local_5e0;
  undefined8 *local_5d8;
  undefined4 local_5d0;
  longlong local_5c8;
  undefined8 *local_5c0;
  undefined8 *local_5b8;
  undefined8 *local_5b0;
  shared_ptr<__ExceptionPtr> *local_5a8;
  undefined8 *local_5a0;
  longlong local_598;
  longlong *local_590;
  undefined8 *local_588;
  undefined8 local_580;
  undefined8 *local_578;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_570;
  undefined8 *local_568;
  shared_ptr<__ExceptionPtr> *local_560;
  undefined8 local_548;
  undefined8 local_540;
  undefined8 local_538;
  undefined8 local_530;
  undefined8 local_528;
  shared_ptr<__ExceptionPtr> local_520 [16];
  shared_ptr<__ExceptionPtr> local_510 [24];
  longlong local_4f8 [98];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_1e8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_1c8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_1a8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_188 [32];
  shared_ptr<class___ExceptionPtr> local_168 [16];
  CRecentDockSiteInfo local_158 [320];
  ulonglong local_18;
  
  local_540 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_668;
  FUN_180011300(local_4f8,1,0);
  local_588 = FUN_180011740((longlong)local_4f8,(char *)0x0);
  FUN_18000f400((longlong)local_4f8,(longlong)local_588);
  local_5f0 = FUN_180011650((longlong)local_4f8,&DAT_180059310);
  FUN_18000d9a0((longlong)local_5f0,"Version",&DAT_180059318);
  FUN_18000f320((longlong)local_4f8,(longlong)local_5f0);
  local_5b8 = (undefined8 *)(param_1 + 0xf8);
  plVar6 = FUN_180006d70(local_5b8,&local_528);
  local_598 = *plVar6;
  plVar6 = FUN_18000b560(local_5b8,&local_530);
  local_5c8 = *plVar6;
  do {
    bVar3 = FUN_180016070(&local_5c8,&local_598);
    if (!bVar3) {
      lVar9 = FUN_1800047a0((longlong *)(param_1 + 0x105c8));
      if (lVar9 != 0) {
        FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                      (param_1 + 0x105a8));
        local_600 = 0;
        while( true ) {
          uVar10 = FUN_1800047a0((longlong *)(param_1 + 0x105c8));
          if (uVar10 <= local_600) break;
          pbVar7 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                   FUN_180035730((longlong *)(param_1 + 0x105c8),local_600);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
                    ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                     (param_1 + 0x105a8),pbVar7);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                    ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                     (param_1 + 0x105a8),"\v");
          local_600 = local_600 + 1;
        }
        local_5b0 = FUN_180011650((longlong)local_4f8,"GroupInfo");
        puVar14 = (undefined1 *)
                  FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)(param_1 + 0x105a8));
        FUN_180010b20((longlong)local_5b0,puVar14);
        FUN_18000f320((longlong)local_5f0,(longlong)local_5b0);
      }
      FUN_180012010((undefined8 *)local_158,0,0,0);
      FUN_180011bb0(local_4f8,(longlong)local_158);
      pcVar12 = (char *)FUN_18001b7d0((longlong)local_158);
      FUN_180003c40(param_2,pcVar12);
      local_5d0 = 0;
      CRecentDockSiteInfo::~CRecentDockSiteInfo(local_158);
      FUN_180011470(local_4f8);
      return local_5d0;
    }
    pbVar7 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
             FUN_180016710(&local_5c8);
    FUN_18001f840(local_188,pbVar7);
    std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>(local_628,local_168);
    local_560 = local_520;
    local_578 = (undefined8 *)
                std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                          (local_560,(shared_ptr<class___ExceptionPtr> *)local_628);
    FUN_18002c730(param_1,local_578,'\0',-1,'\0');
    local_630 = FUN_180011650((longlong)local_4f8,"VarItem");
    puVar8 = (uint *)FUN_180009510((undefined8 *)local_628);
    FUN_18001b6f0((longlong)local_630,"Index",*puVar8);
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18000d9a0((longlong)local_630,"Name",(undefined1 *)(lVar9 + 0x29));
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18000d9a0((longlong)local_630,"Type",(undefined1 *)(lVar9 + 0x129));
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18001b770((longlong)local_630,"CommEnable",*(char *)(lVar9 + 0x28));
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18001b770((longlong)local_630,"Combination",*(char *)(lVar9 + 0x448));
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18000d9a0((longlong)local_630,"Remark",(undefined1 *)(lVar9 + 0x239));
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18000d9a0((longlong)local_630,"GroupInfo",(undefined1 *)(lVar9 + 0x339));
    lVar9 = FUN_180009510((undefined8 *)local_628);
    FUN_18000d9a0((longlong)local_630,"Guid",(undefined1 *)(lVar9 + 4));
    basic_string<>(local_1e8,"");
    local_5a8 = local_510;
    local_568 = (undefined8 *)
                std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                          (local_5a8,(shared_ptr<class___ExceptionPtr> *)local_628);
    iVar4 = FUN_18002b9e0(param_1,local_568,
                          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_1e8,'\0');
    if (iVar4 == 0) {
      local_5d8 = FUN_180011650((longlong)local_4f8,"Value");
      basic_string<>(local_1c8,
                     (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *
                     )local_1e8);
      uVar10 = FUN_180003ee0((longlong)local_1e8);
      if (1 < uVar10) {
        lVar9 = FUN_180009510((undefined8 *)local_628);
        pbVar11 = (byte *)(lVar9 + 0x129);
        lVar9 = (longlong)"string" - (longlong)pbVar11;
        do {
          bVar1 = *pbVar11;
          if (bVar1 != pbVar11[lVar9]) {
            uVar5 = -(uint)(bVar1 < pbVar11[lVar9]) | 1;
            goto LAB_180030835;
          }
          pbVar11 = pbVar11 + 1;
        } while (bVar1 != 0);
        uVar5 = 0;
LAB_180030835:
        if (uVar5 == 0) {
          pcVar12 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                              ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                               local_1e8,0);
          cVar2 = *pcVar12;
          if ((((cVar2 != ' ') && (cVar2 != '\t')) && (cVar2 != '\r')) && (cVar2 != '\n')) {
            local_637[0] = '\r';
            local_590 = (longlong *)
                        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::end
                                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                    *)local_1e8);
            local_5a0 = (undefined8 *)
                        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::end
                                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                    *)local_1e8);
            puVar13 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_1e8,
                                         &local_548);
            plVar6 = FUN_18003fcb0(&local_538,*puVar13,*local_5a0,local_637);
            bVar3 = FID_conflict_operator__(plVar6,local_590);
            if (!bVar3) goto LAB_180030997;
          }
          local_580 = FUN_180003ee0((longlong)local_1e8);
          pbVar11 = (byte *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_1e8);
          local_570 = FUN_180003080(local_1a8,pbVar11,(int)local_580);
          FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_1c8
                        ,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                         local_570);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_1a8);
          FUN_18001b770((longlong)local_5d8,"Base64",'\x01');
        }
      }
LAB_180030997:
      puVar14 = (undefined1 *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_1c8);
      FUN_180010b20((longlong)local_5d8,puVar14);
      FUN_18000f320((longlong)local_630,(longlong)local_5d8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_1c8);
    }
    lVar9 = FUN_180009510((undefined8 *)local_628);
    if ((0 < *(int *)(lVar9 + 0x43c)) && (param_3 != '\0')) {
      local_5e8 = FUN_180011650((longlong)local_4f8,"LinkInfo");
      local_610 = 0;
      local_618 = 0;
      while( true ) {
        lVar9 = FUN_180009510((undefined8 *)local_628);
        if ((ulonglong)(longlong)*(int *)(lVar9 + 0x43c) <= local_618) break;
        lVar9 = FUN_180009510((undefined8 *)local_628);
        if (*(int *)(*(longlong *)(lVar9 + 0x440) + local_618 * 0x94) < 0) {
          local_610 = local_610 + 1;
        }
        else {
          local_5f8 = FUN_180011650((longlong)local_4f8,"LinkItem");
          lVar9 = FUN_180009510((undefined8 *)local_628);
          FUN_18001b6f0((longlong)local_5f8,"ModuleID",
                        *(uint *)(*(longlong *)(lVar9 + 0x440) + local_618 * 0x94));
          lVar9 = FUN_180009510((undefined8 *)local_628);
          FUN_18000d9a0((longlong)local_5f8,"Name",
                        (undefined1 *)(*(longlong *)(lVar9 + 0x440) + 0x14 + local_618 * 0x94));
          lVar9 = FUN_180009510((undefined8 *)local_628);
          FUN_18000d9a0((longlong)local_5f8,"Type",
                        (undefined1 *)(*(longlong *)(lVar9 + 0x440) + 4 + local_618 * 0x94));
          FUN_18000f320((longlong)local_5e8,(longlong)local_5f8);
        }
        local_618 = local_618 + 1;
      }
      lVar9 = FUN_180009510((undefined8 *)local_628);
      if (local_610 < *(int *)(lVar9 + 0x43c)) {
        lVar9 = FUN_180009510((undefined8 *)local_628);
        FUN_18001b6f0((longlong)local_5e8,"LinkCount",*(uint *)(lVar9 + 0x43c));
        FUN_18000f320((longlong)local_630,(longlong)local_5e8);
      }
    }
    lVar9 = FUN_180009510((undefined8 *)local_628);
    if (*(char *)(lVar9 + 0x448) != '\0') {
      local_5e0 = FUN_180011650((longlong)local_4f8,"SubIOInfo");
      FUN_18000f320((longlong)local_630,(longlong)local_5e0);
      lVar9 = FUN_180009510((undefined8 *)local_628);
      FUN_18001b730((longlong)local_5e0,"SubCount",*(uint *)(lVar9 + 0x450));
      local_608 = 0;
      while( true ) {
        lVar9 = FUN_180009510((undefined8 *)local_628);
        if (*(uint *)(lVar9 + 0x450) <= local_608) break;
        local_5c0 = FUN_180011650((longlong)local_4f8,"IOItem");
        lVar9 = FUN_180009510((undefined8 *)local_628);
        FUN_18000d9a0((longlong)local_5c0,"Name",
                      (undefined1 *)(*(longlong *)(lVar9 + 0x470) + local_608 * 0x130));
        lVar9 = FUN_180009510((undefined8 *)local_628);
        FUN_18001b6f0((longlong)local_5c0,"Type",
                      *(uint *)(*(longlong *)(lVar9 + 0x470) + 0x100 + local_608 * 0x130));
        FUN_18000f320((longlong)local_5e0,(longlong)local_5c0);
        local_608 = local_608 + 1;
      }
    }
    FUN_18000f320((longlong)local_5f0,(longlong)local_630);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_1e8);
    FUN_180016480((longlong)local_628);
    FUN_18001f890((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_188);
    FUN_18000b860(&local_5c8);
  } while( true );
}

