
undefined8 FUN_18069a050(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 uVar7;
  longlong **pplVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar11;
  longlong *plStack_40;
  longlong lStack_38;
  
  FUN_1805a1ad0(param_2,*(undefined8 *)(*param_2 + 8));
  *(longlong *)(*param_2 + 8) = *param_2;
  *(longlong *)*param_2 = *param_2;
  *(longlong *)(*param_2 + 0x10) = *param_2;
  param_2[1] = 0;
  cVar6 = FUN_18057a5b0(0);
  uVar11 = extraout_XMM0_Da;
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    uVar11 = FUN_18057a4b0(uVar7,0,&UNK_1807e9f48,&UNK_1807e9f68,0x20c);
  }
  plStack_40 = (longlong *)0x0;
  lStack_38 = 0;
  plStack_40 = (longlong *)FUN_1805a18b0(uVar11,0,0);
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar10 = (longlong *)**(longlong **)(param_1 + 0x30);
  if (plVar10 != *(longlong **)(param_1 + 0x30)) {
    do {
      iVar3 = (int)plVar10[4];
      if (((*(int *)(param_1 + 0x4c) <= iVar3) && (iVar3 <= *(int *)(param_1 + 0x50))) &&
         (plVar10[5] != 0)) {
        plVar9 = (longlong *)*plStack_40;
        *plStack_40 = (longlong)plStack_40;
        plStack_40[1] = (longlong)plStack_40;
        lStack_38 = 0;
        if (plVar9 != plStack_40) {
          do {
            plVar9 = (longlong *)*plVar9;
            __3_YAXPEAX_Z();
          } while (plVar9 != plStack_40);
        }
        (**(code **)(*(longlong *)plVar10[5] + 0x128))((longlong *)plVar10[5],&plStack_40);
        if ((lStack_38 != 0) &&
           (pplVar8 = (longlong **)FUN_18059f550(param_2,plVar10 + 4), pplVar8 != &plStack_40)) {
          FUN_1805a2030(pplVar8,*plStack_40,plStack_40);
        }
      }
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar9 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
          cVar6 = *(char *)(*plVar9 + 0x19);
          plVar10 = plVar9;
          plVar9 = (longlong *)*plVar9;
          while (cVar6 == '\0') {
            cVar6 = *(char *)(*plVar9 + 0x19);
            plVar10 = plVar9;
            plVar9 = (longlong *)*plVar9;
          }
        }
        else {
          cVar6 = *(char *)(plVar10[1] + 0x19);
          plVar5 = (longlong *)plVar10[1];
          plVar9 = plVar10;
          while ((plVar10 = plVar5, cVar6 == '\0' && (plVar9 == (longlong *)plVar10[2]))) {
            cVar6 = *(char *)(plVar10[1] + 0x19);
            plVar5 = (longlong *)plVar10[1];
            plVar9 = plVar10;
          }
        }
      }
    } while (plVar10 != *(longlong **)(param_1 + 0x30));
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
  plVar10 = plRam0000000180879370;
  lVar4 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar4 == 0) {
    if (plVar10 != (longlong *)0x0) {
      LOCK();
      plVar9 = plVar10 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        (**(code **)*plVar10)(plVar10);
        LOCK();
        piVar2 = (int *)((longlong)plVar10 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar10 + 8))(plVar10);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar4 + 0x40);
    if (plVar10 != (longlong *)0x0) {
      LOCK();
      plVar9 = plVar10 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        (**(code **)*plVar10)(plVar10);
        LOCK();
        piVar2 = (int *)((longlong)plVar10 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar10 + 8))(plVar10);
        }
      }
    }
    if (iVar3 < 1) {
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
      FUN_18057a4b0(0x180879360,0,&UNK_1807e9e80,&UNK_1807e9f68,0x224);
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  plVar10 = (longlong *)*plStack_40;
  *plStack_40 = (longlong)plStack_40;
  plStack_40[1] = (longlong)plStack_40;
  lStack_38 = 0;
  if (plVar10 != plStack_40) {
    do {
      plVar10 = (longlong *)*plVar10;
      __3_YAXPEAX_Z();
    } while (plVar10 != plStack_40);
  }
  __3_YAXPEAX_Z(plStack_40);
  return 0;
}

