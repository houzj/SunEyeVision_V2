// rea decompile_all
// name: FUN_18002d200
// address: 0x18002d200
// body: available
// range: 0x18002d200-0x18002dcaf inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18002d200(longlong param_1,undefined8 *param_2,int *param_3,undefined4 param_4)

{
  byte bVar1;
  uint uVar2;
  longlong lVar3;
  longlong lVar4;
  byte *pbVar5;
  int local_138;
  int local_134;
  ulonglong local_130;
  _Container_base0 local_118 [24];
  _Container_base0 local_100 [24];
  _Container_base0 local_e8 [24];
  _Container_base0 local_d0 [24];
  _Container_base0 local_b8 [24];
  _Container_base0 local_a0 [24];
  _Container_base0 local_88 [24];
  _Container_base0 local_70 [24];
  _Container_base0 local_58 [24];
  _Container_base0 local_40 [24];
  _Container_base0 local_28 [24];
  undefined8 local_10;
  
  local_10 = 0xfffffffffffffffe;
  local_134 = 0;
  local_138 = 0;
  lVar3 = FUN_180009510(param_2);
  lVar3 = *(longlong *)(lVar3 + 0x470);
  lVar4 = FUN_180009510(param_2);
  if (*(char *)(lVar4 + 0x448) == '\0') {
    lVar3 = FUN_180009510(param_2);
    pbVar5 = (byte *)(lVar3 + 0x129);
    lVar3 = (longlong)&DAT_180057bb4 - (longlong)pbVar5;
    do {
      bVar1 = *pbVar5;
      if (bVar1 != pbVar5[lVar3]) {
        uVar2 = -(uint)(bVar1 < pbVar5[lVar3]) | 1;
        goto LAB_18002d7db;
      }
      pbVar5 = pbVar5 + 1;
    } while (bVar1 != 0);
    uVar2 = 0;
LAB_18002d7db:
    if (uVar2 == 0) {
      vector<>((undefined8 *)local_d0);
      lVar3 = FUN_180009510(param_2);
      local_134 = FUN_18002eb10(param_1,lVar3 + 0x29,local_d0);
      if ((local_134 == 0) && (lVar3 = FUN_180035220((longlong *)local_d0), lVar3 != 0)) {
        FUN_1800353c0((_Container_base0 *)(param_3 + 0x44),local_d0);
        param_3[0x42] = 0;
        local_138 = 1;
      }
      FUN_1800351b0(local_d0);
    }
    else {
      lVar3 = FUN_180009510(param_2);
      pbVar5 = (byte *)(lVar3 + 0x129);
      lVar3 = (longlong)"float" - (longlong)pbVar5;
      do {
        bVar1 = *pbVar5;
        if (bVar1 != pbVar5[lVar3]) {
          uVar2 = -(uint)(bVar1 < pbVar5[lVar3]) | 1;
          goto LAB_18002d8d3;
        }
        pbVar5 = pbVar5 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18002d8d3:
      if (uVar2 == 0) {
        vector<>((undefined8 *)local_88);
        lVar3 = FUN_180009510(param_2);
        local_134 = FUN_18002ec20(param_1,lVar3 + 0x29,local_88);
        if ((local_134 == 0) && (lVar3 = FUN_180035220((longlong *)local_88), lVar3 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + 0x4a),local_88);
          param_3[0x42] = 1;
          local_138 = 1;
        }
        FUN_1800351b0(local_88);
      }
      else {
        lVar3 = FUN_180009510(param_2);
        pbVar5 = (byte *)(lVar3 + 0x129);
        lVar3 = (longlong)"string" - (longlong)pbVar5;
        do {
          bVar1 = *pbVar5;
          if (bVar1 != pbVar5[lVar3]) {
            uVar2 = -(uint)(bVar1 < pbVar5[lVar3]) | 1;
            goto LAB_18002d9cb;
          }
          pbVar5 = pbVar5 + 1;
        } while (bVar1 != 0);
        uVar2 = 0;
LAB_18002d9cb:
        if (uVar2 == 0) {
          vector<>((undefined8 *)local_58);
          lVar3 = FUN_180009510(param_2);
          local_134 = FUN_18002ed30(param_1,lVar3 + 0x29,local_58);
          if ((local_134 == 0) && (lVar3 = FUN_1800047a0((longlong *)local_58), lVar3 != 0)) {
            FUN_1800353c0((_Container_base0 *)(param_3 + 0x50),local_58);
            param_3[0x42] = 2;
            local_138 = 1;
          }
          FUN_180004780(local_58);
        }
        else {
          lVar3 = FUN_180009510(param_2);
          pbVar5 = (byte *)(lVar3 + 0x129);
          lVar3 = (longlong)&DAT_1800590c4 - (longlong)pbVar5;
          do {
            bVar1 = *pbVar5;
            if (bVar1 != pbVar5[lVar3]) {
              uVar2 = -(uint)(bVar1 < pbVar5[lVar3]) | 1;
              goto LAB_18002dac3;
            }
            pbVar5 = pbVar5 + 1;
          } while (bVar1 != 0);
          uVar2 = 0;
LAB_18002dac3:
          if (uVar2 == 0) {
            vector<>((undefined8 *)local_28);
            lVar3 = FUN_180009510(param_2);
            local_134 = FUN_18002f130(param_1,lVar3 + 0x29,local_28);
            if ((local_134 == 0) && (lVar3 = FUN_1800047a0((longlong *)local_28), lVar3 != 0)) {
              FUN_1800353c0((_Container_base0 *)(param_3 + 0x56),local_28);
              param_3[0x42] = 3;
              local_138 = 1;
            }
            FUN_180004780(local_28);
          }
          else {
            lVar3 = FUN_180009510(param_2);
            pbVar5 = (byte *)(lVar3 + 0x129);
            lVar3 = (longlong)"pointset" - (longlong)pbVar5;
            do {
              bVar1 = *pbVar5;
              if (bVar1 != pbVar5[lVar3]) {
                uVar2 = -(uint)(bVar1 < pbVar5[lVar3]) | 1;
                goto LAB_18002dbbb;
              }
              pbVar5 = pbVar5 + 1;
            } while (bVar1 != 0);
            uVar2 = 0;
LAB_18002dbbb:
            if (uVar2 == 0) {
              vector<>((undefined8 *)local_a0);
              lVar3 = FUN_180009510(param_2);
              local_134 = FUN_18002f330(param_1,lVar3 + 0x29,local_a0,param_4);
              if ((local_134 == 0) && (lVar3 = FUN_1800047a0((longlong *)local_a0), lVar3 != 0)) {
                FUN_1800353c0((_Container_base0 *)(param_3 + 0x56),local_a0);
                param_3[0x42] = 5;
                local_138 = 1;
              }
              FUN_180004780(local_a0);
            }
          }
        }
      }
    }
  }
  else {
    for (local_130 = 0; lVar4 = FUN_180009510(param_2), local_130 < *(uint *)(lVar4 + 0x450);
        local_130 = local_130 + 1) {
      if (*(int *)(lVar3 + 0x100 + local_130 * 0x130) == 0) {
        vector<>((undefined8 *)local_e8);
        local_134 = FUN_18002eb10(param_1,lVar3 + local_130 * 0x130,local_e8);
        if ((local_134 == 0) && (lVar4 = FUN_180035220((longlong *)local_e8), lVar4 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + (longlong)local_138 * 0x5a + 0x44),local_e8);
          param_3[(longlong)local_138 * 0x5a + 0x42] = 0;
          local_138 = local_138 + 1;
        }
        FUN_1800351b0(local_e8);
      }
      else if (*(int *)(lVar3 + 0x100 + local_130 * 0x130) == 1) {
        vector<>((undefined8 *)local_70);
        local_134 = FUN_18002ec20(param_1,lVar3 + local_130 * 0x130,local_70);
        if ((local_134 == 0) && (lVar4 = FUN_180035220((longlong *)local_70), lVar4 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + (longlong)local_138 * 0x5a + 0x4a),local_70);
          param_3[(longlong)local_138 * 0x5a + 0x42] = 1;
          local_138 = local_138 + 1;
        }
        FUN_1800351b0(local_70);
      }
      else if (*(int *)(lVar3 + 0x100 + local_130 * 0x130) == 2) {
        vector<>((undefined8 *)local_118);
        local_134 = FUN_18002ed30(param_1,lVar3 + local_130 * 0x130,local_118);
        if ((local_134 == 0) && (lVar4 = FUN_1800047a0((longlong *)local_118), lVar4 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + (longlong)local_138 * 0x5a + 0x50),local_118)
          ;
          param_3[(longlong)local_138 * 0x5a + 0x42] = 2;
          local_138 = local_138 + 1;
        }
        FUN_180004780(local_118);
      }
      else if (*(int *)(lVar3 + 0x100 + local_130 * 0x130) == 4) {
        vector<>((undefined8 *)local_b8);
        local_134 = FUN_18002f220(param_1,lVar3 + local_130 * 0x130,local_b8,param_4);
        if ((local_134 == 0) && (lVar4 = FUN_1800047a0((longlong *)local_b8), lVar4 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + (longlong)local_138 * 0x5a + 0x56),local_b8);
          param_3[(longlong)local_138 * 0x5a + 0x42] = 4;
          local_138 = local_138 + 1;
        }
        FUN_180004780(local_b8);
      }
      else if (*(int *)(lVar3 + 0x100 + local_130 * 0x130) == 5) {
        vector<>((undefined8 *)local_40);
        local_134 = FUN_18002f330(param_1,lVar3 + local_130 * 0x130,local_40,param_4);
        if ((local_134 == 0) && (lVar4 = FUN_1800047a0((longlong *)local_40), lVar4 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + (longlong)local_138 * 0x5a + 0x56),local_40);
          param_3[(longlong)local_138 * 0x5a + 0x42] = 5;
          local_138 = local_138 + 1;
        }
        FUN_180004780(local_40);
      }
      else if (*(int *)(lVar3 + 0x100 + local_130 * 0x130) == 3) {
        vector<>((undefined8 *)local_100);
        local_134 = FUN_18002f130(param_1,lVar3 + local_130 * 0x130,local_100);
        if ((local_134 == 0) && (lVar4 = FUN_1800047a0((longlong *)local_100), lVar4 != 0)) {
          FUN_1800353c0((_Container_base0 *)(param_3 + (longlong)local_138 * 0x5a + 0x56),local_100)
          ;
          param_3[(longlong)local_138 * 0x5a + 0x42] = 3;
          local_138 = local_138 + 1;
        }
        FUN_180004780(local_100);
      }
    }
  }
  *param_3 = local_138;
  FUN_180016480((longlong)param_2);
  return local_134;
}

