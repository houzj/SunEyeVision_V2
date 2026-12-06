
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fc780(longlong *param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  ulonglong *puVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined8 *puVar6;
  bool bVar7;
  undefined1 auStack_148 [32];
  undefined4 uStack_128;
  undefined8 uStack_120;
  int iStack_118;
  int iStack_114;
  int iStack_110;
  int iStack_10c;
  int iStack_108;
  int iStack_104;
  int iStack_100;
  int iStack_fc;
  int iStack_f8;
  int iStack_f4;
  int iStack_f0;
  int iStack_ec;
  undefined4 auStack_e8 [2];
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  int aiStack_b8 [2];
  ulonglong uStack_b0;
  ulonglong uStack_90;
  undefined1 auStack_88 [16];
  ulonglong uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  puVar6 = (undefined8 *)0x0;
  uStack_128 = 0;
  lVar1 = (**(code **)(*param_1 + 0x80))();
  FUN_1806ffd10(lVar1,aiStack_b8,param_2);
  if (*(char *)(lVar1 + 0xc) == '\0') {
    uStack_78 = 0;
    uStack_60 = 0;
    auStack_e8[0] = 2;
    uStack_e0 = 0;
    uStack_d8 = uStack_70;
    uStack_d0 = uStack_68;
    uStack_c8 = 0;
    uStack_c0 = 0;
    puVar2 = (ulonglong *)auStack_e8;
  }
  else {
    uStack_78 = CONCAT44(uStack_78._4_4_,1);
    uStack_70 = 0;
    uStack_58 = 0;
    uStack_50 = **(undefined8 **)(lVar1 + 0x10);
    puVar2 = &uStack_78;
  }
  iStack_118 = (int)*puVar2;
  iStack_114 = *(int *)((longlong)puVar2 + 4);
  iStack_110 = (int)puVar2[1];
  iStack_10c = *(int *)((longlong)puVar2 + 0xc);
  iStack_108 = (int)puVar2[2];
  iStack_104 = *(int *)((longlong)puVar2 + 0x14);
  iStack_100 = (int)puVar2[3];
  iStack_fc = *(int *)((longlong)puVar2 + 0x1c);
  iStack_f8 = (int)puVar2[4];
  iStack_f4 = *(int *)((longlong)puVar2 + 0x24);
  iStack_f0 = (int)puVar2[5];
  iStack_ec = *(int *)((longlong)puVar2 + 0x2c);
  if (aiStack_b8[0] != iStack_118) {
code_r0x0001806fc9f8:
    if (aiStack_b8[0] == 1) {
      lVar1 = *(longlong *)(uStack_90 + 0x20);
    }
    else {
      lVar1 = *(longlong *)(uStack_b0 + 0x10);
    }
    *(undefined4 *)(param_3 + 1) = *(undefined4 *)(lVar1 + 0x18);
    *param_3 = *(undefined8 *)(lVar1 + 0x10);
    goto code_r0x0001806fca17;
  }
  if (aiStack_b8[0] != 0) {
    if (aiStack_b8[0] == 1) {
      bVar7 = uStack_90 == puVar2[5];
    }
    else {
      bVar7 = uStack_b0 == puVar2[1];
    }
    if (!bVar7) goto code_r0x0001806fc9f8;
  }
  if (*(char *)(lVar1 + 0xc) == '\0') {
    plVar3 = (longlong *)FUN_1806fa260(*(undefined8 *)(lVar1 + 0x10),param_2);
  }
  else {
    plVar3 = (longlong *)FUN_1806fa190();
  }
  if (*plVar3 == 0) {
    lVar1 = FUN_1806fab10(lVar1,param_2);
    *plVar3 = lVar1;
  }
  lVar1 = *plVar3;
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = uStack_78 & 0xffffffffffffff00;
  FUN_180577de0(&uStack_78,&UNK_1807e7858,5);
  puVar4 = (undefined8 *)
           (**(code **)(*(longlong *)param_1[10] + 0xb0))((longlong *)param_1[10],auStack_88);
  lVar5 = FUN_1806d5a70(*puVar4,&uStack_78);
  if (0xf < uStack_60) {
    func_0x000180745cac(uStack_78);
  }
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = uStack_78 & 0xffffffffffffff00;
  *(undefined4 *)(lVar1 + 0x18) =
       *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar5 + 0x3c) * 4);
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar5 + 0x3c) * 4)) {
  case 1:
  case 3:
  case 6:
  case 8:
    puVar4 = (undefined8 *)func_0x000180745d1e(4);
    if (puVar4 != (undefined8 *)0x0) {
      *(undefined4 *)puVar4 = 0;
      puVar6 = puVar4;
    }
    break;
  case 2:
  case 4:
  case 5:
    puVar4 = (undefined8 *)func_0x000180745d1e(8);
    if (puVar4 != (undefined8 *)0x0) {
      *puVar4 = 0;
      puVar6 = puVar4;
    }
    break;
  case 7:
    puVar4 = (undefined8 *)func_0x000180745d1e(1);
    if (puVar4 != (undefined8 *)0x0) {
      *(undefined1 *)puVar4 = 0;
      puVar6 = puVar4;
    }
    break;
  case 9:
    puVar4 = (undefined8 *)func_0x000180745d1e(0x20);
    if (puVar4 != (undefined8 *)0x0) {
      puVar4[3] = 0xf;
      puVar4[2] = 0;
      *(undefined1 *)puVar4 = 0;
      puVar6 = puVar4;
    }
    break;
  case 10:
    plVar3 = (longlong *)(**(code **)(*(longlong *)param_1[10] + 0xa8))();
    plVar3 = (longlong *)(**(code **)(*plVar3 + 0xd0))(plVar3,param_1[10],lVar5,0);
    puVar6 = (undefined8 *)(**(code **)(*plVar3 + 0x18))(plVar3);
    break;
  default:
    goto code_r0x0001806fc9e6;
  }
  *(undefined8 **)(lVar1 + 0x10) = puVar6;
code_r0x0001806fc9e6:
  *(undefined4 *)(param_3 + 1) = *(undefined4 *)(lVar1 + 0x18);
  *param_3 = *(undefined8 *)(lVar1 + 0x10);
code_r0x0001806fca17:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_148);
  return;
}

