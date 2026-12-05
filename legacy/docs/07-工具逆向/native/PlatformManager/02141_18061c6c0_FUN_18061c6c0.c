
int FUN_18061c6c0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar13;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar14;
  
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  lVar4 = *param_2;
  lVar12 = -1;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0x40) {
    puVar11 = (undefined8 *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    iVar8 = atoi(puVar11);
    if (iVar8 - 1U < 9000) {
      uVar13 = extraout_XMM0_Da;
      if ((uRam000000018087945c & 1) == 0) {
        uRam000000018087945c = uRam000000018087945c | 1;
        uVar13 = FUN_180745c88(&UNK_18075e740);
      }
      iVar9 = FUN_1805910f0(uVar13,iVar8);
      if (iVar9 == 0) {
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
        plVar6 = plRam0000000180879370;
        lVar4 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar4 == 0) {
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar4 + 0x40);
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
          if (iVar3 < 3) {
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
            FUN_18057a4b0(0x180879360,2,&UNK_1807df780,&UNK_1807df6d0,0xc89,iVar8);
          }
        }
        _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
        goto DAT_18061c9e5;
      }
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807df7b0,&UNK_1807df6d0,0xc85,iVar8,CONCAT44(uVar14,iVar9));
      }
    }
    else {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807df7f0,&UNK_1807df6d0,0xc7d,iVar8,CONCAT44(uVar14,9000));
      }
      iVar9 = -0x1ffffcff;
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      lVar4 = param_2[1];
      lVar5 = *param_2;
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807df6d0,0xc79,2,lVar4 - lVar5 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar9);
DAT_18061c9e5:
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(lVar12 + param_3) != '\0');
  *param_5 = lVar12;
  return iVar9;
}

