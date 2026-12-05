
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ca5d0(longlong param_1,longlong param_2,longlong *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  ulonglong uVar7;
  undefined1 auStack_168 [32];
  undefined8 *puStack_148;
  undefined8 *puStack_140;
  undefined8 uStack_138;
  undefined8 uStack_128;
  undefined8 uStack_120;
  longlong lStack_118;
  ulonglong uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 *puStack_f8;
  ulonglong uStack_f0;
  longlong *plStack_e8;
  longlong lStack_e0;
  undefined8 uStack_d8;
  undefined8 *puStack_d0;
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  uVar3 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  *param_4 = uVar3;
  *(undefined4 *)(param_4 + 2) = *(undefined4 *)(param_2 + 0x28);
  param_4[3] = param_3;
  puVar4 = (undefined8 *)FUN_1806ca240(*(undefined8 *)(param_1 + 8),param_3[1]);
  uVar1 = puVar4[2];
  uVar7 = uVar1 - *(longlong *)(*param_3 + 0x10);
  if (uVar1 < uVar7) {
    FUN_180581f70(puVar4,uVar7 - uVar1,0);
  }
  else {
    puVar4[2] = uVar7;
    puVar5 = puVar4;
    if (0xf < (ulonglong)puVar4[3]) {
      puVar5 = (undefined8 *)*puVar4;
    }
    *(undefined1 *)((longlong)puVar5 + uVar7) = 0;
  }
  FUN_180581d00(puVar4,*param_4,0,0xffffffffffffffff);
  param_4[1] = puVar4;
  FUN_1806de590(param_1,*(undefined8 *)(param_2 + 0x18),puVar4,param_2);
  if ((*(uint *)(param_2 + 0x10) >> 2 & 1) == 0) {
    param_4[4] = 0;
  }
  else {
    lVar6 = *(longlong *)(param_2 + 0x20);
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(lRam000000018085cef8 + 0x20);
    }
    puStack_148 = param_4;
    FUN_1806c11b0(param_1,param_4[1],param_4[1],lVar6);
  }
  uStack_108 = (longlong *)CONCAT44(uStack_108._4_4_,5);
  uStack_128._0_4_ = 5;
  uStack_128._4_4_ = uStack_108._4_4_;
  puStack_140 = &uStack_128;
  puStack_148 = (undefined8 *)param_2;
  uStack_120 = param_4;
  uStack_100 = param_4;
  cVar2 = FUN_1806c96c0(param_1,param_4[1],param_3[3],*param_4);
  uStack_128 = CONCAT44(uStack_128._4_4_,5);
  uStack_100 = (longlong *)*param_4;
  if (0xf < (ulonglong)uStack_100[3]) {
    uStack_100 = (longlong *)*uStack_100;
  }
  uStack_d8 = CONCAT44(uStack_128._4_4_,5);
  uStack_120 = param_4;
  uStack_108 = param_3;
  plStack_e8 = param_3;
  lStack_e0 = (longlong)uStack_100;
  puStack_d0 = param_4;
  FUN_1806c3a60(*(undefined8 *)(param_1 + 0x60),&uStack_128,&plStack_e8,uRam000000018085cdcc);
  if (((char)uStack_120 != '\0') && (cVar2 == '\0')) {
    uStack_110 = 0xf;
    lStack_118 = 0;
    uStack_128 = uStack_128 & 0xffffffffffffff00;
    lVar6 = param_3[3];
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(param_1 + 0x58);
    }
    if ((&uStack_128 == *(undefined8 **)(lVar6 + 8)) ||
       (FUN_180577f30(&uStack_128,*(undefined8 **)(lVar6 + 8),0,0xffffffffffffffff), lStack_118 == 0
       )) {
      FUN_180577de0(&uStack_128,&UNK_1807662f0,0x10);
    }
    else {
      uVar3 = FUN_1805fb7b0(&plStack_e8,&UNK_1807ec9e8,&uStack_128);
      puVar4 = (undefined8 *)FUN_180583260(&uStack_108,uVar3,&UNK_1807ec9e8);
      if (&uStack_128 != puVar4) {
        if (0xf < uStack_110) {
          func_0x000180745cac(uStack_128);
        }
        uStack_110 = 0xf;
        lStack_118 = 0;
        uStack_128 = uStack_128 & 0xffffffffffffff00;
        FUN_180581c90(&uStack_128,puVar4);
      }
      if (0xf < uStack_f0) {
        func_0x000180745cac(uStack_108);
      }
      uStack_f0 = 0xf;
      puStack_f8 = (undefined8 *)0x0;
      uStack_108 = (longlong *)((ulonglong)uStack_108 & 0xffffffffffffff00);
      if ((undefined8 *)0xf < puStack_d0) {
        func_0x000180745cac(plStack_e8);
      }
    }
    uVar3 = FUN_1805fb7b0(auStack_68,&UNK_180766340,*param_4);
    uVar3 = FUN_180583260(&plStack_e8,uVar3,&UNK_180766320);
    uVar3 = FUN_1806c0350(&uStack_88,uVar3,&uStack_128);
    uVar3 = FUN_180583260(&uStack_a8,uVar3,&UNK_180766308);
    uVar3 = FUN_1806c0350(&uStack_c8,uVar3,*param_3);
    puStack_148 = (undefined8 *)FUN_180583260(&uStack_108,uVar3,&UNK_180765bd0);
    FUN_1806c8710(param_1,param_4[1],param_2,0);
    if (0xf < uStack_f0) {
      func_0x000180745cac(uStack_108);
    }
    uStack_f0 = 0xf;
    puStack_f8 = (undefined8 *)0x0;
    uStack_108 = (longlong *)((ulonglong)uStack_108 & 0xffffffffffffff00);
    if (0xf < uStack_b0) {
      func_0x000180745cac(CONCAT71(uStack_c7,uStack_c8));
    }
    uStack_b0 = 0xf;
    uStack_b8 = 0;
    uStack_c8 = 0;
    if (0xf < uStack_90) {
      func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
    }
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    if (0xf < uStack_70) {
      func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if ((undefined8 *)0xf < puStack_d0) {
      func_0x000180745cac(plStack_e8);
    }
    puStack_d0 = (undefined8 *)0xf;
    uStack_d8 = 0;
    plStack_e8 = (longlong *)((ulonglong)plStack_e8 & 0xffffffffffffff00);
    if (0xf < uStack_50) {
      func_0x000180745cac(auStack_68[0]);
    }
    if (0xf < uStack_110) {
      func_0x000180745cac(uStack_128);
    }
  }
  uStack_128 = param_4[3];
  uStack_120 = (undefined8 *)CONCAT44(uStack_120._4_4_,*(undefined4 *)(param_4 + 2));
  uStack_100 = (longlong *)CONCAT44(uStack_120._4_4_,*(undefined4 *)(param_4 + 2));
  uStack_108 = (longlong *)uStack_128;
  puStack_f8 = param_4;
  FUN_1806c3690(*(longlong *)(param_1 + 0x60) + 0x100,&uStack_128,&uStack_108,uRam000000018085cdcc);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
}

