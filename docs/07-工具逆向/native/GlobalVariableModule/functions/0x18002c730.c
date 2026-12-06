// rea decompile_all
// name: FUN_18002c730
// address: 0x18002c730
// body: available
// range: 0x18002c730-0x18002d1f2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18002c730(longlong param_1,undefined8 *param_2,char param_3,int param_4,char param_5)

{
  byte bVar1;
  uint uVar2;
  longlong lVar3;
  byte *pbVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  _String_val<std::_Simple_types<char>_> *p_Var7;
  int local_138;
  uint local_134;
  uint local_130;
  int local_12c;
  undefined4 local_128 [2];
  ulonglong local_120;
  longlong *local_118;
  int local_110;
  longlong *local_108;
  int local_100;
  int local_fc;
  ulonglong local_f8;
  int local_f0;
  ulonglong local_e8;
  undefined8 *local_e0;
  int local_d8;
  int local_d4;
  int local_d0;
  int local_cc;
  int local_c8;
  int local_c4;
  int local_c0;
  int local_bc;
  _Container_base0 local_b8 [24];
  undefined8 local_a0;
  void *local_98;
  _Container_base0 local_90 [24];
  _Container_base0 local_78 [24];
  longlong local_60;
  longlong local_58;
  longlong local_50;
  undefined4 *local_48;
  undefined4 local_40;
  longlong local_38;
  longlong local_30;
  undefined4 local_28;
  undefined4 *local_20;
  longlong local_18;
  undefined8 local_10;
  
  local_10 = 0xfffffffffffffffe;
  local_40 = 0;
  local_28 = 0;
  local_138 = 0;
  lVar3 = FUN_180009510(param_2);
  pbVar4 = (byte *)(lVar3 + 0x129);
  lVar3 = (longlong)&DAT_180057b7c - (longlong)pbVar4;
  do {
    bVar1 = *pbVar4;
    if (bVar1 != pbVar4[lVar3]) {
      uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
      goto LAB_18002c7aa;
    }
    pbVar4 = pbVar4 + 1;
  } while (bVar1 != 0);
  uVar2 = 0;
LAB_18002c7aa:
  if (uVar2 == 0) {
    vector<>((undefined8 *)local_78);
    lVar3 = FUN_180009510(param_2);
    local_138 = FUN_18002eb10(param_1,lVar3 + 0x29,local_78);
    if ((local_138 == 0) && (lVar3 = FUN_180035220((longlong *)local_78), lVar3 != 0)) {
      lVar3 = FUN_180035220((longlong *)local_78);
      local_fc = (int)lVar3;
      local_18 = FUN_180009510(param_2);
      lVar3 = FUN_180009510(param_2);
      local_c4 = FUN_18003f950(param_1,(longlong *)(lVar3 + 0x458),*(int *)(local_18 + 0x450),
                               local_fc);
      if (local_c4 != 0) {
        FUN_1800351b0(local_78);
        FUN_180016480((longlong)param_2);
        return local_c4;
      }
      local_f8 = 0;
      while (uVar5 = FUN_180035220((longlong *)local_78), local_f8 < uVar5) {
        local_20 = (undefined4 *)FUN_180035240((longlong *)local_78,local_f8);
        lVar3 = FUN_180009510(param_2);
        *(undefined4 *)(*(longlong *)(lVar3 + 0x458) + local_f8 * 4) = *local_20;
        local_f8 = local_f8 + 1;
      }
      lVar3 = FUN_180009510(param_2);
      *(int *)(lVar3 + 0x450) = local_fc;
      local_138 = 0;
    }
    FUN_1800351b0(local_78);
  }
  else {
    lVar3 = FUN_180009510(param_2);
    pbVar4 = (byte *)(lVar3 + 0x129);
    lVar3 = (longlong)"float" - (longlong)pbVar4;
    do {
      bVar1 = *pbVar4;
      if (bVar1 != pbVar4[lVar3]) {
        uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
        goto LAB_18002c974;
      }
      pbVar4 = pbVar4 + 1;
    } while (bVar1 != 0);
    uVar2 = 0;
LAB_18002c974:
    if (uVar2 == 0) {
      vector<>((undefined8 *)local_90);
      lVar3 = FUN_180009510(param_2);
      local_138 = FUN_18002ec20(param_1,lVar3 + 0x29,local_90);
      if ((local_138 == 0) && (lVar3 = FUN_180035220((longlong *)local_90), lVar3 != 0)) {
        lVar3 = FUN_180035220((longlong *)local_90);
        local_110 = (int)lVar3;
        local_30 = FUN_180009510(param_2);
        lVar3 = FUN_180009510(param_2);
        local_bc = FUN_18003f950(param_1,(longlong *)(lVar3 + 0x460),*(int *)(local_30 + 0x450),
                                 local_110);
        if (local_bc != 0) {
          FUN_1800351b0(local_90);
          FUN_180016480((longlong)param_2);
          return local_bc;
        }
        local_e8 = 0;
        while (uVar5 = FUN_180035220((longlong *)local_90), local_e8 < uVar5) {
          local_48 = (undefined4 *)FUN_180035240((longlong *)local_90,local_e8);
          lVar3 = FUN_180009510(param_2);
          *(undefined4 *)(*(longlong *)(lVar3 + 0x460) + local_e8 * 4) = *local_48;
          local_e8 = local_e8 + 1;
        }
        lVar3 = FUN_180009510(param_2);
        *(int *)(lVar3 + 0x450) = local_110;
        local_138 = 0;
      }
      FUN_1800351b0(local_90);
    }
    else {
      lVar3 = FUN_180009510(param_2);
      pbVar4 = (byte *)(lVar3 + 0x129);
      lVar3 = (longlong)"string" - (longlong)pbVar4;
      do {
        bVar1 = *pbVar4;
        if (bVar1 != pbVar4[lVar3]) {
          uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
          goto LAB_18002cb54;
        }
        pbVar4 = pbVar4 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18002cb54:
      if (uVar2 == 0) {
        vector<>((undefined8 *)local_b8);
        lVar3 = FUN_180009510(param_2);
        local_138 = FUN_18002ed30(param_1,lVar3 + 0x29,local_b8);
        if ((local_138 == 0) && (lVar3 = FUN_1800047a0((longlong *)local_b8), lVar3 != 0)) {
          lVar3 = FUN_1800047a0((longlong *)local_b8);
          local_f0 = (int)lVar3;
          local_60 = FUN_180009510(param_2);
          lVar3 = FUN_180009510(param_2);
          local_c0 = FUN_1800338d0(param_1,(longlong *)(lVar3 + 0x468),*(int *)(local_60 + 0x450),
                                   local_f0);
          if (local_c0 != 0) {
            FUN_180004780(local_b8);
            FUN_180016480((longlong)param_2);
            return local_c0;
          }
          local_120 = 0;
          while (local_138 = 0, uVar5 = FUN_1800047a0((longlong *)local_b8), local_120 < uVar5) {
            lVar3 = FUN_180035730((longlong *)local_b8,local_120);
            uVar6 = FUN_180003ee0(lVar3);
            local_130 = (uint)uVar6;
            lVar3 = FUN_180009510(param_2);
            local_118 = (longlong *)(local_120 * 0x60 + *(longlong *)(lVar3 + 0x468));
            local_c8 = FUN_18003fb20(param_1,local_118,(uint *)((longlong)local_118 + 0xc),local_130
                                    );
            if (local_c8 != 0) {
              FUN_180004780(local_b8);
              FUN_180016480((longlong)param_2);
              return local_c8;
            }
            *(undefined4 *)(local_118 + 10) = 1;
            p_Var7 = (_String_val<std::_Simple_types<char>_> *)
                     FUN_180035730((longlong *)local_b8,local_120);
            uVar6 = FUN_180003ec0(p_Var7);
            _snprintf_s((char *)*local_118,(longlong)(int)local_130,(longlong)(int)(local_130 - 1),
                        "%s",uVar6);
            *(uint *)(local_118 + 1) = local_130;
            local_120 = local_120 + 1;
          }
          lVar3 = FUN_180009510(param_2);
          *(int *)(lVar3 + 0x450) = local_f0;
        }
        FUN_180004780(local_b8);
      }
      else {
        lVar3 = FUN_180009510(param_2);
        pbVar4 = (byte *)(lVar3 + 0x129);
        lVar3 = (longlong)&DAT_1800590a4 - (longlong)pbVar4;
        do {
          bVar1 = *pbVar4;
          if (bVar1 != pbVar4[lVar3]) {
            uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
            goto LAB_18002cde5;
          }
          pbVar4 = pbVar4 + 1;
        } while (bVar1 != 0);
        uVar2 = 0;
LAB_18002cde5:
        if (uVar2 == 0) {
          local_98 = (void *)0x0;
          local_134 = 0;
          local_12c = 0;
          lVar3 = FUN_180009510(param_2);
          local_138 = FUN_18002f430(param_1,lVar3 + 0x29,&local_98,&local_134,&local_12c);
          if (local_138 == 0) {
            local_38 = FUN_180009510(param_2);
            lVar3 = FUN_180009510(param_2);
            local_d8 = FUN_1800338d0(param_1,(longlong *)(lVar3 + 0x468),*(int *)(local_38 + 0x450),
                                     local_12c);
            if ((local_d8 != 0) || (local_12c < 1)) {
              FUN_180016480((longlong)param_2);
              return local_d8;
            }
            lVar3 = FUN_180009510(param_2);
            local_108 = *(longlong **)(lVar3 + 0x468);
            local_cc = FUN_18003fb20(param_1,local_108,(uint *)((longlong)local_108 + 0xc),local_134
                                    );
            if (local_cc != 0) {
              FUN_180016480((longlong)param_2);
              return local_cc;
            }
            *(undefined4 *)(local_108 + 10) = 1;
            memcpy_s((void *)*local_108,(longlong)(int)local_134,local_98,(longlong)(int)local_134);
            *(uint *)(local_108 + 1) = local_134;
            lVar3 = FUN_180009510(param_2);
            *(undefined4 *)(lVar3 + 0x450) = 1;
            local_138 = 0;
          }
        }
        else {
          lVar3 = FUN_180009510(param_2);
          pbVar4 = (byte *)(lVar3 + 0x129);
          lVar3 = (longlong)"pointset" - (longlong)pbVar4;
          do {
            bVar1 = *pbVar4;
            if (bVar1 != pbVar4[lVar3]) {
              uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
              goto LAB_18002cfdb;
            }
            pbVar4 = pbVar4 + 1;
          } while (bVar1 != 0);
          uVar2 = 0;
LAB_18002cfdb:
          if (uVar2 == 0) {
            local_a0 = 0;
            local_128[0] = 0;
            local_100 = 0;
            lVar3 = FUN_180009510(param_2);
            local_138 = FUN_18002f530(param_1,lVar3 + 0x29,&local_a0,local_128,&local_100,param_4);
            if (local_138 == 0) {
              local_58 = FUN_180009510(param_2);
              lVar3 = FUN_180009510(param_2);
              local_d0 = FUN_1800338d0(param_1,(longlong *)(lVar3 + 0x468),
                                       *(int *)(local_58 + 0x450),local_100);
              if (local_d0 != 0) {
                FUN_180016480((longlong)param_2);
                return local_d0;
              }
              lVar3 = FUN_180009510(param_2);
              local_e0 = *(undefined8 **)(lVar3 + 0x468);
              *(undefined4 *)(local_e0 + 1) = local_128[0];
              *(undefined4 *)((longlong)local_e0 + 0xc) = local_128[0];
              *local_e0 = local_a0;
              *(undefined4 *)(local_e0 + 10) = 0;
              lVar3 = FUN_180009510(param_2);
              *(undefined4 *)(lVar3 + 0x450) = 1;
              local_138 = 0;
            }
          }
        }
      }
    }
  }
  lVar3 = FUN_180009510(param_2);
  if ((*(char *)(lVar3 + 0x448) != '\0') && (param_3 != '\0')) {
    local_50 = FUN_180009510(param_2);
    lVar3 = FUN_180009510(param_2);
    local_138 = FUN_18002f5c0(param_1,*(longlong *)(lVar3 + 0x470),*(int *)(local_50 + 0x450),
                              param_4,param_5);
  }
  local_d4 = local_138;
  FUN_180016480((longlong)param_2);
  return local_d4;
}

