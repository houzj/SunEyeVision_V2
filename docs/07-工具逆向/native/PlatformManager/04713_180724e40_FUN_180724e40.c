
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180724e40(longlong param_1,undefined8 param_2,longlong *param_3,ulonglong param_4,
                  undefined8 param_5,undefined8 param_6)

{
  char cVar1;
  longlong *plVar2;
  undefined1 uVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  undefined1 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined1 auStack_288 [32];
  undefined1 *puStack_268;
  undefined8 *puStack_258;
  undefined8 uStack_250;
  undefined8 uStack_248;
  undefined1 uStack_240;
  undefined7 uStack_23f;
  undefined8 uStack_230;
  ulonglong uStack_228;
  undefined1 uStack_220;
  undefined7 uStack_21f;
  undefined8 uStack_210;
  ulonglong uStack_208;
  undefined1 uStack_200;
  undefined7 uStack_1ff;
  undefined8 uStack_1f0;
  ulonglong uStack_1e8;
  undefined1 uStack_1e0;
  undefined7 uStack_1df;
  undefined8 uStack_1d0;
  ulonglong uStack_1c8;
  undefined1 uStack_1c0;
  undefined7 uStack_1bf;
  undefined8 uStack_1b0;
  ulonglong uStack_1a8;
  undefined1 uStack_1a0;
  undefined7 uStack_19f;
  undefined8 uStack_190;
  ulonglong uStack_188;
  undefined1 uStack_180;
  undefined7 uStack_17f;
  undefined8 uStack_170;
  ulonglong uStack_168;
  undefined8 auStack_160 [3];
  ulonglong uStack_148;
  undefined8 auStack_140 [3];
  ulonglong uStack_128;
  undefined8 auStack_120 [3];
  ulonglong uStack_108;
  undefined8 auStack_100 [3];
  ulonglong uStack_e8;
  undefined8 auStack_e0 [3];
  ulonglong uStack_c8;
  undefined8 auStack_c0 [3];
  ulonglong uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_248 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_288;
  uStack_250 = *(undefined8 *)(param_1 + 0x18);
  puVar8 = *(undefined8 **)(param_1 + 0x20);
  cVar1 = *(char *)((longlong)puVar8[1] + 0x19);
  puStack_258 = puVar8;
  puVar7 = (undefined8 *)puVar8[1];
  while (cVar1 == '\0') {
    if ((ulonglong)puVar7[4] < param_4) {
      puVar5 = (undefined8 *)puVar7[2];
      puVar7 = puStack_258;
    }
    else {
      puVar5 = (undefined8 *)*puVar7;
    }
    puStack_258 = puVar7;
    puVar7 = puVar5;
    cVar1 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((puStack_258 == puVar8) || (param_4 < (ulonglong)puStack_258[4])) {
    puStack_258 = puVar8;
  }
  puVar7 = &uStack_250;
  if (puStack_258 != puVar8) {
    puVar7 = puStack_258 + 5;
  }
  plVar2 = (longlong *)*puVar7;
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4)) {
  case 1:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x148))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0x80))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x10))(plVar2,auStack_100,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_e8) {
      func_0x000180745cac(auStack_100[0]);
    }
    break;
  case 2:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar9 = (**(code **)(*param_3 + 0x150))();
    }
    else {
      uVar9 = (**(code **)(*param_3 + 0x88))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x20))(plVar2,auStack_c0,uVar9);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_a8) {
      func_0x000180745cac(auStack_c0[0]);
    }
    break;
  case 3:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x158))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0x90))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x18))(plVar2,auStack_160,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_148) {
      func_0x000180745cac(auStack_160[0]);
    }
    break;
  case 4:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar9 = (**(code **)(*param_3 + 0x160))();
    }
    else {
      uVar9 = (**(code **)(*param_3 + 0x98))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x28))(plVar2,auStack_80,uVar9);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_68) {
      func_0x000180745cac(auStack_80[0]);
    }
    break;
  case 5:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x170))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0xa8))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x38))(plVar2,auStack_120,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_108) {
      func_0x000180745cac(auStack_120[0]);
    }
    break;
  case 6:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x168))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0xa0))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x30))(plVar2,auStack_140,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_128) {
      func_0x000180745cac(auStack_140[0]);
    }
    break;
  case 7:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar3 = (**(code **)(*param_3 + 0x178))();
    }
    else {
      uVar3 = (**(code **)(*param_3 + 0xb0))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 8))(plVar2,auStack_e0,uVar3);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_180723fb0(param_6,puVar7,*puVar8);
    if (0xf < uStack_c8) {
      func_0x000180745cac(auStack_e0[0]);
    }
    break;
  case 8:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 400))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 200))(param_3,param_2,param_4);
    }
    puVar8 = (undefined8 *)func_0x0001806d6200(*(undefined8 *)(param_4 + 0x70),uVar4);
    if (puVar8 == (undefined8 *)0x0) {
      uVar9 = FUN_18072b6f0(auStack_60,&UNK_1807c90b0,uVar4);
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x50))(plVar2,&uStack_200,uVar4,uVar9);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_180723fb0(param_6,puVar7,*puVar8);
      if (0xf < uStack_1e8) {
        func_0x000180745cac(CONCAT71(uStack_1ff,uStack_200));
      }
      uStack_1e8 = 0xf;
      uStack_1f0 = 0;
      uStack_200 = 0;
      if (0xf < uStack_48) {
        func_0x000180745cac(auStack_60[0]);
      }
    }
    else {
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x50))(plVar2,auStack_a0,uVar4,*puVar8);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_180723fb0(param_6,puVar7,*puVar8);
      if (0xf < uStack_88) {
        func_0x000180745cac(auStack_a0[0]);
      }
    }
    break;
  case 9:
    uStack_208 = 0xf;
    uStack_210 = 0;
    uStack_220 = 0;
    if (*(int *)(param_4 + 0x40) == 3) {
      puStack_268 = &uStack_220;
      puVar6 = (undefined1 *)(**(code **)(*param_3 + 0x1a0))(param_3);
    }
    else {
      puVar6 = (undefined1 *)(**(code **)(*param_3 + 0xd8))(param_3,param_2,param_4,&uStack_220);
    }
    uStack_228 = 0xf;
    uStack_230 = 0;
    uStack_240 = 0;
    if ((0 < (longlong)*(ulonglong *)(param_1 + 0x10)) &&
       (*(ulonglong *)(param_1 + 0x10) < *(ulonglong *)(puVar6 + 0x10))) {
      uVar9 = FUN_1805815f0(puVar6,&uStack_1a0,0);
      puVar6 = (undefined1 *)FUN_180583260(&uStack_180,uVar9,&UNK_1807709d0);
      if (&uStack_240 != puVar6) {
        if (0xf < uStack_228) {
          func_0x000180745cac(CONCAT71(uStack_23f,uStack_240));
        }
        uStack_228 = 0xf;
        uStack_230 = 0;
        uStack_240 = 0;
        FUN_180581c90(&uStack_240,puVar6);
      }
      if (0xf < uStack_168) {
        func_0x000180745cac(CONCAT71(uStack_17f,uStack_180));
      }
      uStack_168 = 0xf;
      uStack_170 = 0;
      uStack_180 = 0;
      if (0xf < uStack_188) {
        func_0x000180745cac(CONCAT71(uStack_19f,uStack_1a0));
      }
      uStack_188 = 0xf;
      uStack_190 = 0;
      uStack_1a0 = 0;
      puVar6 = &uStack_240;
    }
    if (*(int *)(param_4 + 0x3c) == 9) {
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x40))(plVar2,&uStack_1e0);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_180723fb0(param_6,puVar7,*puVar8);
      if (0xf < uStack_1c8) {
        func_0x000180745cac(CONCAT71(uStack_1df,uStack_1e0));
      }
      uStack_1c8 = 0xf;
      uStack_1d0 = 0;
      uStack_1e0 = 0;
    }
    else {
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x48))(plVar2,&uStack_1c0,puVar6);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_180723fb0(param_6,puVar7,*puVar8);
      if (0xf < uStack_1a8) {
        func_0x000180745cac(CONCAT71(uStack_1bf,uStack_1c0));
      }
      uStack_1a8 = 0xf;
      uStack_1b0 = 0;
      uStack_1c0 = 0;
    }
    if (0xf < uStack_228) {
      func_0x000180745cac(CONCAT71(uStack_23f,uStack_240));
    }
    uStack_228 = 0xf;
    uStack_230 = 0;
    uStack_240 = 0;
    if (0xf < uStack_208) {
      func_0x000180745cac(CONCAT71(uStack_21f,uStack_220));
    }
    break;
  case 10:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar9 = (**(code **)(*param_3 + 0x198))();
    }
    else {
      uVar9 = (**(code **)(*param_3 + 0xd0))(param_3,param_2,param_4,0);
    }
    FUN_180723de0(param_1,uVar9,param_6);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_288);
  return;
}

