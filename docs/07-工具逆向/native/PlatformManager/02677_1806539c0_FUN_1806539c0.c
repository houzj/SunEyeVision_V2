
void FUN_1806539c0(longlong param_1,int param_2)

{
  int *piVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  undefined8 uVar7;
  longlong *plVar8;
  
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,2,&UNK_1807e5b00,&UNK_1807e5ad8,0xf4,*(undefined4 *)(param_1 + 0x50),param_2
                 );
  }
  lVar2 = param_1 + 0x108;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  plVar4 = *(longlong **)(param_1 + 0xf8);
  plVar8 = (longlong *)*plVar4;
  if (plVar8 != plVar4) {
    do {
      if (param_2 == (int)plVar8[2]) break;
      plVar8 = (longlong *)*plVar8;
    } while (plVar8 != plVar4);
    if (plVar8 != plVar4) {
      *(longlong *)plVar8[1] = *plVar8;
      *(longlong *)(*plVar8 + 8) = plVar8[1];
      *(longlong *)(param_1 + 0x100) = *(longlong *)(param_1 + 0x100) + -1;
      __3_YAXPEAX_Z();
      goto code_r0x000180653bdc;
    }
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
  }
  if (lVar5 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar8 = plVar4 + 1;
      *(int *)plVar8 = (int)*plVar8 + -1;
      UNLOCK();
      if ((int)*plVar8 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar5 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar8 = plVar4 + 1;
      *(int *)plVar8 = (int)*plVar8 + -1;
      UNLOCK();
      if ((int)*plVar8 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar3 < 5) {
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
      FUN_18057a4b0(0x180879360,4,&UNK_1807e5cd8,&UNK_1807e5ad8,0x105);
    }
  }
code_r0x000180653bdc:
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  return;
}

