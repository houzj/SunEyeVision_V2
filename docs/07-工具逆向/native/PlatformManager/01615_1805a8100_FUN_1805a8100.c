
undefined8 FUN_1805a8100(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puStack_20;
  undefined8 *puStack_18;
  undefined8 uStack_10;
  
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,2,&UNK_1807cdfb0,&UNK_1807ce018,0x124);
  }
  puStack_20 = (undefined8 *)0x0;
  puStack_18 = (undefined8 *)0x0;
  uStack_10 = 0;
  FUN_1805a7df0(param_1,&puStack_20);
  puVar6 = puStack_18;
  puVar10 = puStack_20;
  cVar7 = *(char *)(param_1 + 8);
  while (cVar7 == '\0') {
    if ((*(longlong *)(param_1 + 0x18) == 0) ||
       (iVar8 = WaitForSingleObject(*(longlong *)(param_1 + 0x18),30000), puVar3 = puVar10,
       iVar8 != 0)) {
      FUN_1805a9150(param_1);
      FUN_1805a9790(param_1);
    }
    else {
      for (; puVar3 != puVar6; puVar3 = puVar3 + 1) {
        cVar7 = (**(code **)(*(longlong *)*puVar3 + 0x48))();
        if (cVar7 != '\0') {
          iVar8 = (**(code **)(*(longlong *)*puVar3 + 0x38))();
          if (iVar8 == 0) {
            *(undefined1 *)(param_1 + 0xf9) = 0;
          }
          else {
            cVar7 = FUN_18057a5b0(4);
            if (cVar7 != '\0') {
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
              FUN_18057a4b0(0x180879360,4,&UNK_1807cdfd8,&UNK_1807ce018,0x13d);
            }
          }
        }
        cVar7 = (**(code **)(*(longlong *)*puVar3 + 0x40))();
        if (((cVar7 != '\0') && (iVar8 = (**(code **)(*(longlong *)*puVar3 + 0x30))(), iVar8 != 0))
           && (cVar7 = FUN_18057a5b0(4), cVar7 != '\0')) {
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
          FUN_18057a4b0(0x180879360,4,&UNK_1807ce098,&UNK_1807ce018,0x14c);
        }
      }
      if (*(char *)(*(longlong *)(param_1 + 0x20) + 0x2b0) != '\0') {
        FUN_1805bd750();
      }
    }
    cVar7 = *(char *)(param_1 + 8);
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
  plVar5 = plRam0000000180879370;
  lVar4 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
    puVar10 = puStack_20;
  }
  if (lVar4 == 0) {
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      puVar10 = puStack_20;
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        puVar10 = puStack_20;
        if (*piVar2 == 0) {
          (**(code **)(*plVar5 + 8))(plVar5);
          puVar10 = puStack_20;
        }
      }
    }
  }
  else {
    iVar8 = *(int *)(lVar4 + 0x40);
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar5 + 8))(plVar5);
        }
      }
    }
    puVar10 = puStack_20;
    if (iVar8 < 3) {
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
      FUN_18057a4b0(0x180879360,2,&UNK_1807ce0b8,&UNK_1807ce018,0x159);
      puVar10 = puStack_20;
    }
  }
  if (puVar10 != (undefined8 *)0x0) {
    __3_YAXPEAX_Z(puVar10);
  }
  return 0;
}

