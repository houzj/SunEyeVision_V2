
undefined4 FUN_1805975a0(longlong *param_1,longlong param_2,int param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined4 uVar9;
  undefined8 in_stack_ffffffffffffffb0;
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  if ((param_2 == 0) || (param_3 < 1)) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807cc5b8,&UNK_1807cc5e8,0x3d);
    }
    return 0xe0000001;
  }
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807cc610,&UNK_1807cc5e8,0x40);
  }
  puStack_30 = (undefined8 *)0x0;
  puStack_28 = (undefined8 *)0x0;
  uStack_20 = 0;
  iVar4 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_30);
  puVar2 = puStack_28;
  puVar1 = puStack_30;
  if ((iVar4 == 0) && (6 < (ulonglong)((longlong)puStack_28 - (longlong)puStack_30 >> 5))) {
    puVar7 = puStack_30;
    if (0xf < (ulonglong)puStack_30[3]) {
      puVar7 = (undefined8 *)*puStack_30;
    }
    uVar5 = atoi(puVar7);
    *(undefined4 *)(param_1 + 0x2a) = uVar5;
    uVar6 = (**(code **)(*param_1 + 0x60))(param_1);
    cVar3 = FUN_18069aac0(uVar6,uVar5);
    if (cVar3 == '\0') {
      puVar7 = puVar1 + 8;
      if (0xf < (ulonglong)puVar1[0xb]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      uVar5 = atoi(puVar7);
      *(undefined4 *)(param_1 + 0xf) = uVar5;
      if (param_1 + 0xb != puVar1 + 0xc) {
        FUN_180577f30(param_1 + 0xb,puVar1 + 0xc,0,0xffffffffffffffff);
      }
      plVar8 = param_1 + 2;
      if (plVar8 != puVar1 + 0x10) {
        FUN_180577f30(plVar8,puVar1 + 0x10,0,0xffffffffffffffff);
      }
      if (param_1 + 6 != puVar1 + 0x14) {
        FUN_180577f30(param_1 + 6,puVar1 + 0x14,0,0xffffffffffffffff);
      }
      puVar7 = puVar1 + 0x18;
      if (0xf < (ulonglong)puVar1[0x1b]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      iVar4 = atoi(puVar7);
      *(bool *)(param_1 + 10) = iVar4 != 0;
      *(undefined1 *)((longlong)param_1 + 0x7c) = 1;
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      if (lRam0000000180879478 != 0) {
        SetEvent();
      }
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        if (0xf < (ulonglong)param_1[5]) {
          plVar8 = (longlong *)*plVar8;
        }
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        FUN_18057a4b0(0x180879360,2,&UNK_1807cc6c8,&UNK_1807cc5e8,0x73,
                      CONCAT44(uVar9,(int)param_1[0x2a]),plVar8);
      }
      uVar9 = 0;
      for (puVar7 = puVar1; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
    }
    else {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807cc640,&UNK_1807cc5e8,0x55,CONCAT44(uVar9,(int)param_1[0x2a]))
        ;
      }
      uVar9 = 0xe0000333;
      for (puVar7 = puVar1; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807cc670,&UNK_1807cc5e8,0x4a,
                    (longlong)puVar2 - (longlong)puVar1 >> 5);
    }
    uVar9 = 0xe0000109;
    puVar7 = puVar1;
    if (puVar1 == (undefined8 *)0x0) goto code_r0x000180597942;
    for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
      if (0xf < (ulonglong)puVar7[3]) {
        __3_YAXPEAX_Z(*puVar7);
      }
      puVar7[3] = 0xf;
      puVar7[2] = 0;
      *(undefined1 *)puVar7 = 0;
    }
  }
  __3_YAXPEAX_Z(puVar1);
code_r0x000180597942:
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807cc6a0,&UNK_1807cc5e8,0x76);
  }
  return uVar9;
}

