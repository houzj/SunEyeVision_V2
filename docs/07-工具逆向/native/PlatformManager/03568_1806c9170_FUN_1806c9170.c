
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c9170(longlong param_1,undefined8 *param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  int iVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined1 auStack_118 [32];
  undefined8 uStack_f8;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  longlong lStack_d8;
  longlong lStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  uStack_e8 = (undefined8 *)CONCAT44(uStack_e8._4_4_,8);
  uStack_e0 = param_4;
  lStack_d8 = param_1;
  lStack_d0 = param_4;
  uStack_c8 = param_3;
  cVar2 = FUN_1806c9b30(*(undefined8 *)(param_1 + 8),param_2,&uStack_e8);
  if (cVar2 == '\0') {
    lVar1 = *(longlong *)(param_1 + 8);
    uStack_e8 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      uStack_e8 = (undefined8 *)*param_2;
    }
    FUN_1806e3900(lVar1 + 0x138,&lStack_d0,&uStack_e8);
    iVar5 = iRam000000018085cdd0;
    uVar6 = uRam000000018085cdd4;
    uVar7 = uRam000000018085cdd8;
    uVar8 = uRam000000018085cddc;
    if ((lStack_d0 != *(longlong *)(lVar1 + 0x138)) && ((int *)(lStack_d0 + 0x18) != (int *)0x0)) {
      iVar5 = *(int *)(lStack_d0 + 0x18);
      uVar6 = *(undefined4 *)(lStack_d0 + 0x1c);
      uVar7 = *(undefined4 *)(lStack_d0 + 0x20);
      uVar8 = *(undefined4 *)(lStack_d0 + 0x24);
    }
    uStack_e8 = (undefined8 *)CONCAT44(uVar6,iVar5);
    uStack_e0 = CONCAT44(uVar8,uVar7);
    if (iVar5 == 8) goto code_r0x0001806c9435;
    uVar3 = FUN_1805fb7b0(auStack_58,&UNK_1807ec9e8,param_2);
    uVar3 = FUN_180583260(&uStack_98,uVar3,&UNK_180765c20);
    puVar4 = (undefined8 *)0x0;
    switch(iVar5) {
    default:
      break;
    case 1:
    case 4:
    case 6:
      puVar4 = *(undefined8 **)(uStack_e0 + 0x10);
      break;
    case 2:
      puVar4 = *(undefined8 **)(uStack_e0 + 0x30);
      break;
    case 3:
    case 7:
      puVar4 = *(undefined8 **)(*(longlong *)(uStack_e0 + 0x10) + 0x10);
      break;
    case 5:
      puVar4 = *(undefined8 **)(*(longlong *)(uStack_e0 + 0x18) + 0x10);
    }
    uVar3 = FUN_1806c0350(&uStack_78,uVar3,*puVar4);
    uStack_f8 = FUN_180583260(&uStack_b8,uVar3,&UNK_180765bd0);
    FUN_1806c8710(lStack_d8,param_2,uStack_c8,0);
    if (0xf < uStack_a0) {
      func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    if (0xf < uStack_60) {
      func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    if (0xf < uStack_80) {
      func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
    }
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    if (uStack_40 < 0x10) goto code_r0x0001806c9435;
  }
  else {
    uStack_e8 = (undefined8 *)FUN_180581560(param_2,0x2e,0xffffffffffffffff);
    if (uStack_e8 == (undefined8 *)0xffffffffffffffff) {
      FUN_1806de590(param_1,param_2,param_2,param_3);
      goto code_r0x0001806c9435;
    }
    uVar3 = FUN_1805815f0(param_2,&uStack_b8,0,uStack_e8);
    lStack_d8 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar3);
    if (0xf < uStack_a0) {
      func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_1806c9170(param_1,lStack_d8,uStack_c8,lStack_d0);
    uVar3 = FUN_1805815f0(param_2,&uStack_98,(longlong)uStack_e8 + 1,0xffffffffffffffff);
    FUN_1806de590(param_1,uVar3,param_2,uStack_c8);
    if (uStack_80 < 0x10) goto code_r0x0001806c9435;
    auStack_58[0] = CONCAT71(uStack_97,uStack_98);
  }
  func_0x000180745cac(auStack_58[0]);
code_r0x0001806c9435:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
}

