
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c96c0(longlong param_1,undefined8 *param_2,ulonglong param_3,undefined8 *param_4,
                  undefined8 param_5,longlong *param_6)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined1 auStack_158 [32];
  undefined8 uStack_138;
  undefined1 auStack_128 [8];
  undefined8 *puStack_120;
  undefined8 uStack_118;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  ulonglong uStack_e8;
  undefined8 *puStack_e0;
  longlong lStack_d8;
  ulonglong uStack_d0;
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
  ulonglong auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_30;
  
  uStack_118 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  if (param_3 == 0) {
    param_3 = *(ulonglong *)(param_1 + 0x58);
  }
  uStack_108 = *param_6;
  uStack_100 = (undefined8 *)param_6[1];
  cVar1 = FUN_1806c9b30(*(undefined8 *)(param_1 + 8),param_2,&uStack_108);
  if (cVar1 == '\0') {
    lVar4 = *(longlong *)(param_1 + 8);
    puStack_120 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puStack_120 = (undefined8 *)*param_2;
    }
    FUN_1806e3900(lVar4 + 0x138,&uStack_108,&puStack_120);
    uVar6 = uRam000000018085cdd0;
    uVar7 = uRam000000018085cdd4;
    uVar8 = uRam000000018085cdd8;
    uVar9 = uRam000000018085cddc;
    if ((uStack_108 != *(longlong *)(lVar4 + 0x138)) &&
       ((undefined4 *)(uStack_108 + 0x18) != (undefined4 *)0x0)) {
      uVar6 = *(undefined4 *)(uStack_108 + 0x18);
      uVar7 = *(undefined4 *)(uStack_108 + 0x1c);
      uVar8 = *(undefined4 *)(uStack_108 + 0x20);
      uVar9 = *(undefined4 *)(uStack_108 + 0x24);
    }
    uStack_108 = CONCAT44(uVar7,uVar6);
    uStack_100 = (undefined8 *)CONCAT44(uVar9,uVar8);
    puVar3 = (undefined8 *)func_0x0001806d6840(&uStack_108);
    if (puVar3 == *(undefined8 **)(param_1 + 0x58)) {
      lVar4 = FUN_180581560(param_2,0x2e,0xffffffffffffffff);
      if (lVar4 == -1) {
        uVar2 = FUN_1805fb7b0(&uStack_e8,&UNK_1807ec9e8,param_2);
        uStack_138 = FUN_180583260(&uStack_108,uVar2,&UNK_180765bb8);
        FUN_1806c8710(param_1,param_2,param_5,0);
        if (0xf < uStack_f0) {
          func_0x000180745cac(uStack_108);
        }
        uStack_f0 = 0xf;
        uStack_f8 = 0;
        uStack_108 = uStack_108 & 0xffffffffffffff00;
        auStack_68[0] = uStack_e8;
        uStack_50 = uStack_d0;
      }
      else {
        uVar2 = FUN_1805815f0(param_2,auStack_68,0,lVar4);
        uVar5 = FUN_1805815f0(param_2,&uStack_e8,lVar4 + 1,0xffffffffffffffff);
        uVar5 = FUN_180596dd0(&uStack_a8,&UNK_1807ec9e8,uVar5);
        uVar5 = FUN_180583260(&uStack_c8,uVar5,&UNK_180765bd8);
        uVar2 = FUN_1805a1e80(&uStack_88,uVar5,uVar2);
        uStack_138 = FUN_180583260(&uStack_108,uVar2,&UNK_180765bd0);
        FUN_1806c8710(param_1,param_2,param_5,0);
        if (0xf < uStack_f0) {
          func_0x000180745cac(uStack_108);
        }
        uStack_f0 = 0xf;
        uStack_f8 = 0;
        uStack_108 = uStack_108 & 0xffffffffffffff00;
        if (0xf < uStack_70) {
          func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
        }
        uStack_70 = 0xf;
        uStack_78 = 0;
        uStack_88 = 0;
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
        if (0xf < uStack_d0) {
          func_0x000180745cac(uStack_e8);
        }
        uStack_d0 = 0xf;
        lStack_d8 = 0;
        uStack_e8 = uStack_e8 & 0xffffffffffffff00;
      }
    }
    else {
      uVar2 = FUN_1805fb7b0(auStack_68,&UNK_1807ec9e8,param_2);
      uVar2 = FUN_180583260(&uStack_c8,uVar2,&UNK_180765bf8);
      uVar2 = FUN_1806c0350(&uStack_a8,uVar2,*puVar3);
      uStack_138 = FUN_180583260(&uStack_e8,uVar2,&UNK_180765bd0);
      FUN_1806c8710(param_1,param_2,param_5,0);
      if (0xf < uStack_d0) {
        func_0x000180745cac(uStack_e8);
      }
      uStack_d0 = 0xf;
      lStack_d8 = 0;
      uStack_e8 = uStack_e8 & 0xffffffffffffff00;
      if (0xf < uStack_90) {
        func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
      }
      uStack_90 = 0xf;
      uStack_98 = 0;
      uStack_a8 = 0;
      if (0xf < uStack_b0) {
        func_0x000180745cac(CONCAT71(uStack_c7,uStack_c8));
      }
      uStack_b0 = 0xf;
      uStack_b8 = 0;
      uStack_c8 = 0;
    }
    if (0xf < uStack_50) {
      func_0x000180745cac(auStack_68[0]);
    }
  }
  else {
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    lStack_d8 = *param_6;
    uStack_d0 = param_6[1];
    uStack_108 = param_3;
    uStack_100 = param_4;
    uStack_e8 = param_3;
    puStack_e0 = param_4;
    FUN_1806c3a60(*(undefined8 *)(param_1 + 0x60),&uStack_108,&uStack_e8,uRam000000018085cdcc);
    if ((char)uStack_100 == '\0') {
      auStack_128[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_68,2,&UNK_1807655f8,0xe0f);
      uVar2 = FUN_1806e5700(uVar2,&UNK_1807ec9e8);
      uVar2 = FUN_1806e5640(uVar2,param_2);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180765b40);
      func_0x0001806e5630(auStack_128,uVar2);
      FUN_1806e55d0(auStack_68);
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_158);
  return;
}

