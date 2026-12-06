
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b4ed0(undefined8 param_1,char param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  uint uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar12;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  uint uStack_70;
  undefined4 uStack_68;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined8 *puStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  ulonglong uStack_20;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  cVar6 = FUN_18057a5b0(2);
  uVar12 = extraout_XMM0_Da;
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_78 = 0x10b;
    uVar12 = FUN_18057a4b0(uVar8,2,&UNK_1807cf808,&UNK_1807cf7d8);
  }
  if (param_2 != '\0') {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    cVar6 = FUN_18057a5b0(2);
    uVar12 = extraout_XMM0_Da_00;
    if (cVar6 != '\0') {
      uVar9 = (uint)bRam0000000180879558;
      uVar8 = FUN_18057a310();
      uStack_78 = 0x1c7;
      uStack_70 = uVar9;
      uVar12 = FUN_18057a4b0(uVar8,2,&UNK_1807ce2d8,&UNK_1807ce378);
    }
    if (bRam0000000180879558 != 0) {
      bRam0000000180879558 = 0;
      uVar12 = ResetEvent(lRam00000001808794d0);
    }
  }
  uStack_40 = 0;
  puStack_48 = (undefined8 *)FUN_1805a18b0(uVar12,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd870(0x180879580,&puStack_48);
  puVar10 = puStack_48;
  puVar3 = (undefined8 *)*puStack_48;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_78 = 0x117;
    FUN_18057a4b0(uVar8,2,&UNK_1807cf768,&UNK_1807cf7d8);
  }
  for (; puVar3 != puVar10; puVar3 = (undefined8 *)*puVar3) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    FUN_180617100(0x1808f6af0,puVar3 + 2);
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    uStack_30 = 0;
    uStack_28 = 0;
    uStack_78 = *(undefined4 *)(puVar3 + 2);
    _snprintf(&uStack_30,0xf,&UNK_1807cc7a0,0x7da);
    lVar5 = -1;
    do {
      lVar11 = lVar5;
      lVar5 = lVar11 + 1;
    } while (*(char *)((longlong)&uStack_30 + lVar11 + 1) != '\0');
    iVar7 = FUN_1806203a0(0x1808f6af0,&uStack_30,lVar11 + 2,1);
    if ((iVar7 != 0) && (cVar6 = FUN_18057a5b0(4), cVar6 != '\0')) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_70 = *(uint *)(puVar3 + 2);
      uStack_78 = 0x84e;
      FUN_18057a4b0(0x180879360,4,&UNK_1807de550,&UNK_1807de588);
    }
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805e56a0(0x180879580);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805d7a60(0x180879580);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd3a0(0x180879580);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805e6b70(0x180879580);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  FUN_180600010(0x1808f6d18);
  if ((uRam0000000180879458 & 1) == 0) {
    uRam0000000180879458 = uRam0000000180879458 | 1;
    uStack_58 = 0xdabd8f1f;
    uStack_54 = 0xcc1671b3;
    uStack_50 = 0x52530baf;
    uStack_4c = 0xdc30d29f;
    uRam0000000180879448 = 0xdabd8f1f;
    uRam000000018087944c = 0xcc1671b3;
    uRam0000000180879450 = 0x52530baf;
    uRam0000000180879454 = 0xdc30d29f;
    FUN_180745c88(&UNK_18075e6c0);
  }
  if ((uRam00000001808793b0 & 1) == 0) {
    uRam00000001808793b0 = uRam00000001808793b0 | 1;
    uRam0000000180879360 = 1;
    lRam0000000180879368 = 0;
    plRam0000000180879370 = (longlong *)0x0;
    uRam0000000180879378 = 0;
    uRam0000000180879380 = 0;
    uRam0000000180879388 = 0;
    uRam0000000180879390 = 0;
    uRam0000000180879398 = 0;
    uRam00000001808793a0 = 0;
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar4 = plRam0000000180879370;
  lVar5 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
    puVar10 = puStack_48;
  }
  if (lVar5 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      puVar10 = puStack_48;
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        puVar10 = puStack_48;
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
          puVar10 = puStack_48;
        }
      }
    }
  }
  else {
    iVar7 = *(int *)(lVar5 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    puVar10 = puStack_48;
    if (iVar7 < 3) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_78 = 0x108;
      FUN_18057a4b0(0x180879360,2,&UNK_1807cb400,&UNK_1807cb3a0);
      puVar10 = puStack_48;
    }
  }
  uStack_58 = 0xdabd8f1f;
  uStack_54 = 0xcc1671b3;
  uStack_50 = 0x52530baf;
  uStack_4c = 0xdc30d29f;
  uRam0000000180879448 = 0xdabd8f1f;
  uRam000000018087944c = 0xcc1671b3;
  uRam0000000180879450 = 0x52530baf;
  uRam0000000180879454 = 0xdc30d29f;
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    plRam0000000180976950 = (longlong *)0x0;
    uRam0000000180976958 = 0;
    FUN_180745c88(FUN_18075fac0);
  }
  if (plRam0000000180976950 != (longlong *)0x0) {
    (**(code **)(*plRam0000000180976950 + 0x20))();
  }
  if (param_2 != '\0') {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    if ((lRam00000001808794d0 == 0) ||
       (iVar7 = WaitForSingleObject(lRam00000001808794d0,1800000), uVar9 = uRam00000001808794e0,
       iVar7 != 0)) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar12 = GetLastError();
        uVar8 = FUN_18057a310();
        uStack_70 = 1800000;
        uStack_78 = 0x1d7;
        uStack_68 = uVar12;
        FUN_18057a4b0(uVar8,4,&UNK_1807ce428,&UNK_1807ce310);
      }
      uVar9 = 0xe0000009;
    }
    cVar6 = FUN_18057a5b0(2);
    if (cVar6 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_78 = 0x137;
      uStack_70 = uVar9;
      FUN_18057a4b0(0x180879360,2,&UNK_1807cf7a8,&UNK_1807cf7d8);
    }
  }
  puVar3 = (undefined8 *)*puVar10;
  *puVar10 = puVar10;
  puVar10[1] = puVar10;
  while (puVar3 != puVar10) {
    puVar3 = (undefined8 *)*puVar3;
    __3_YAXPEAX_Z();
  }
  __3_YAXPEAX_Z(puVar10);
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
  return;
}

