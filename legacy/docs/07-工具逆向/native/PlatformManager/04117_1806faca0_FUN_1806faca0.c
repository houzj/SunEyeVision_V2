
undefined8 FUN_1806faca0(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 auVar1 [16];
  undefined1 (*pauVar2) [16];
  undefined8 uVar3;
  longlong lVar4;
  bool bVar5;
  uint auStack_160 [2];
  longlong lStack_158;
  undefined4 uStack_150;
  undefined4 uStack_14c;
  undefined4 uStack_148;
  undefined4 uStack_144;
  undefined4 uStack_140;
  undefined4 uStack_13c;
  undefined4 uStack_138;
  undefined4 uStack_134;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined4 auStack_110 [2];
  undefined8 uStack_108;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined1 auStack_e0 [16];
  undefined4 uStack_d0;
  undefined4 uStack_cc;
  undefined4 uStack_c8;
  undefined4 uStack_c4;
  undefined4 uStack_c0;
  undefined4 uStack_bc;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  undefined4 auStack_b0 [2];
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined1 auStack_78 [8];
  longlong lStack_70;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined1 auStack_48 [48];
  
  if ((int)param_1[6] == 1) {
    func_0x0001806e5a40(param_1 + 5,param_2,param_3,param_4,0);
    if ((int)param_1[6] == 1) {
      (**(code **)(*param_1 + 0x50))(param_1);
      *(undefined4 *)(param_1 + 6) = 2;
    }
    func_0x0001806e5b40(param_1 + 5);
  }
  FUN_1806ffd10(param_1 + 7,auStack_160,param_2);
  if (*(char *)((longlong)param_1 + 0x44) == '\0') {
    uStack_130 = 0;
    uStack_118 = 0;
    auStack_b0[0] = 2;
    uStack_88 = 0;
    pauVar2 = (undefined1 (*) [16])auStack_b0;
    uStack_a8 = 0;
    uStack_a0 = uStack_128;
    uStack_98 = uStack_120;
    uStack_90 = 0;
  }
  else {
    auStack_110[0] = 1;
    uStack_108 = 0;
    uStack_f0 = 0;
    pauVar2 = (undefined1 (*) [16])auStack_110;
    uStack_e8 = *(undefined8 *)param_1[9];
  }
  auStack_e0 = *pauVar2;
  uStack_d0 = *(undefined4 *)pauVar2[1];
  uStack_cc = *(undefined4 *)(pauVar2[1] + 4);
  uStack_c8 = *(undefined4 *)(pauVar2[1] + 8);
  uStack_c4 = *(undefined4 *)(pauVar2[1] + 0xc);
  auVar1 = auStack_e0;
  uStack_c0 = *(undefined4 *)pauVar2[2];
  uStack_bc = *(undefined4 *)(pauVar2[2] + 4);
  uStack_b8 = (undefined4)*(longlong *)(pauVar2[2] + 8);
  uStack_b4 = *(undefined4 *)(pauVar2[2] + 0xc);
  if (auStack_160[0] == auStack_e0._0_4_) {
    if (auStack_160[0] != 0) {
      if (auStack_160[0] == 1) {
        bVar5 = CONCAT44(uStack_134,uStack_138) == *(longlong *)(pauVar2[2] + 8);
      }
      else {
        bVar5 = lStack_158 == auStack_e0._8_8_;
      }
      if (!bVar5) goto code_r0x0001806fadac;
    }
    uVar3 = 0;
  }
  else {
code_r0x0001806fadac:
    *(undefined4 *)(param_1 + 6) = 0;
    if (auStack_160[0] == 1) {
      lVar4 = *(longlong *)(CONCAT44(uStack_134,uStack_138) + 0x20);
    }
    else {
      lVar4 = *(longlong *)(lStack_158 + 0x10);
    }
    auStack_e0 = auVar1;
    FUN_1806fabd0(lVar4 + 0x10);
    lStack_70 = lStack_158;
    uStack_68 = uStack_150;
    uStack_64 = uStack_14c;
    uStack_60 = uStack_148;
    uStack_5c = uStack_144;
    uStack_58 = uStack_140;
    uStack_54 = uStack_13c;
    uStack_50 = uStack_138;
    uStack_4c = uStack_134;
    FUN_1806ff4f0(param_1 + 7,auStack_48,auStack_78);
    uVar3 = 1;
  }
  return uVar3;
}

