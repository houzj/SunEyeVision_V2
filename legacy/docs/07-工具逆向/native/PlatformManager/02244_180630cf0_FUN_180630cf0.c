
int FUN_180630cf0(undefined4 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar11;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  lVar10 = -1;
  if ((param_2[1] - *param_2 & 0xffffffffffffffe0U) == 0x40) {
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
      param_1 = FUN_180745c88(&UNK_18075e4e0);
    }
    plVar5 = plRam0000000180879370;
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          param_1 = (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            param_1 = (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar3 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          param_1 = (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            param_1 = (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar7 < 3) {
        puVar9 = (undefined8 *)(*param_2 + 0x20);
        if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
          puVar9 = (undefined8 *)*puVar9;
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
        param_1 = FUN_18057a4b0(0x180879360,2,&UNK_1807e2b80,&UNK_1807e2b98,0x1bc1,puVar9);
      }
    }
    iVar7 = FUN_1806a8910(param_1,*param_2 + 0x20);
    if (iVar7 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto DAT_180630f83;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2b98,0x1bc4,&UNK_1807e2c38);
    }
  }
  else {
    iVar7 = -0x1ffffef7;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807deda0,&UNK_1807e2b98,0x1bc0,CONCAT44(uVar11,2),
                    lVar3 - lVar4 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar7);
DAT_180630f83:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_3 + lVar10) != '\0');
  *param_5 = lVar10;
  return iVar7;
}

