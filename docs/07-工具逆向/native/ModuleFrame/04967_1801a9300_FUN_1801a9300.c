
undefined8 FUN_1801a9300(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 auVar1 [16];
  undefined1 (*pauVar2) [16];
  undefined8 uVar3;
  longlong lVar4;
  bool bVar5;
  undefined4 uVar6;
  uint local_160 [2];
  longlong lStack_158;
  undefined4 local_150;
  undefined4 uStack_14c;
  undefined4 uStack_148;
  undefined4 uStack_144;
  undefined4 local_140;
  undefined4 uStack_13c;
  undefined4 uStack_138;
  undefined4 uStack_134;
  undefined8 local_130;
  undefined8 uStack_128;
  undefined8 local_120;
  undefined8 uStack_118;
  undefined4 local_110 [2];
  undefined8 uStack_108;
  undefined8 local_f0;
  undefined8 uStack_e8;
  undefined1 local_e0 [16];
  undefined4 local_d0;
  undefined4 uStack_cc;
  undefined4 uStack_c8;
  undefined4 uStack_c4;
  undefined4 local_c0;
  undefined4 uStack_bc;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  undefined4 local_b0 [2];
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  undefined1 local_78 [8];
  longlong lStack_70;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined1 local_48 [48];
  
  uVar6 = 0;
  if ((int)param_1[6] == 1) {
    FUN_1801940b0(param_1 + 5);
    if ((int)param_1[6] == 1) {
      (**(code **)(*param_1 + 0x50))(param_1);
      *(undefined4 *)(param_1 + 6) = 2;
    }
    FUN_1801941b0(param_1 + 5);
  }
  FUN_1801ae370(param_1 + 7,local_160,param_2,param_4,uVar6);
  if (*(char *)((longlong)param_1 + 0x44) == '\0') {
    local_130 = 0;
    uStack_118 = 0;
    local_b0[0] = 2;
    local_88 = 0;
    pauVar2 = (undefined1 (*) [16])local_b0;
    local_a8 = 0;
    uStack_a0 = uStack_128;
    local_98 = local_120;
    uStack_90 = 0;
  }
  else {
    local_110[0] = 1;
    uStack_108 = 0;
    local_f0 = 0;
    pauVar2 = (undefined1 (*) [16])local_110;
    uStack_e8 = *(undefined8 *)param_1[9];
  }
  local_e0 = *pauVar2;
  local_d0 = *(undefined4 *)pauVar2[1];
  uStack_cc = *(undefined4 *)(pauVar2[1] + 4);
  uStack_c8 = *(undefined4 *)(pauVar2[1] + 8);
  uStack_c4 = *(undefined4 *)(pauVar2[1] + 0xc);
  auVar1 = local_e0;
  local_c0 = *(undefined4 *)pauVar2[2];
  uStack_bc = *(undefined4 *)(pauVar2[2] + 4);
  uStack_b8 = (undefined4)*(longlong *)(pauVar2[2] + 8);
  uStack_b4 = *(undefined4 *)(pauVar2[2] + 0xc);
  if (local_160[0] == local_e0._0_4_) {
    if (local_160[0] != 0) {
      if (local_160[0] == 1) {
        bVar5 = CONCAT44(uStack_134,uStack_138) == *(longlong *)(pauVar2[2] + 8);
      }
      else {
        bVar5 = lStack_158 == local_e0._8_8_;
      }
      if (!bVar5) goto LAB_1801a940c;
    }
    uVar3 = 0;
  }
  else {
LAB_1801a940c:
    *(undefined4 *)(param_1 + 6) = 0;
    if (local_160[0] == 1) {
      lVar4 = *(longlong *)(CONCAT44(uStack_134,uStack_138) + 0x20);
    }
    else {
      lVar4 = *(longlong *)(lStack_158 + 0x10);
    }
    local_e0 = auVar1;
    FUN_1801a9230(lVar4 + 0x10);
    lStack_70 = lStack_158;
    local_68 = local_150;
    uStack_64 = uStack_14c;
    uStack_60 = uStack_148;
    uStack_5c = uStack_144;
    local_58 = local_140;
    uStack_54 = uStack_13c;
    uStack_50 = uStack_138;
    uStack_4c = uStack_134;
    FUN_1801adb50(param_1 + 7,local_48,local_78);
    uVar3 = 1;
  }
  return uVar3;
}

