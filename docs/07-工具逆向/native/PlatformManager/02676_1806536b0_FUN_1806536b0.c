
void FUN_1806536b0(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  code *pcVar7;
  longlong *plVar8;
  char cVar9;
  undefined8 uVar10;
  longlong lVar11;
  int aiStackX_10 [2];
  
  aiStackX_10[0] = param_2;
  cVar9 = FUN_18057a5b0(1);
  if (cVar9 != '\0') {
    uVar10 = FUN_18057a310();
    FUN_18057a4b0(uVar10,1,&UNK_1807e5bd0,&UNK_1807e5ba8,0xe2,*(undefined4 *)(param_1 + 0x50),
                  param_2);
  }
  lVar3 = param_1 + 0x140;
  if (lVar3 != 0) {
    EnterCriticalSection(lVar3);
  }
  puVar5 = *(undefined8 **)(param_1 + 0x130);
  puVar6 = (undefined8 *)*puVar5;
  do {
    if (puVar6 == puVar5) {
      lVar11 = FUN_1805a2b50(puVar5,puVar5,puVar5[1],aiStackX_10);
      if (*(longlong *)(param_1 + 0x138) == 0xaaaaaaaaaaaaaa9) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar7 = (code *)swi(3);
        (*pcVar7)();
        return;
      }
      *(longlong *)(param_1 + 0x138) = *(longlong *)(param_1 + 0x138) + 1;
      puVar5[1] = lVar11;
      **(longlong **)(lVar11 + 8) = lVar11;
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
      plVar8 = plRam0000000180879370;
      lVar11 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar11 == 0) {
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar11 + 0x40);
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
        if (iVar4 < 2) {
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
          FUN_18057a4b0(0x180879360,1,&UNK_1807e5ab8,&UNK_1807e5ba8,0xef);
        }
      }
code_r0x000180653992:
      if (lVar3 != 0) {
        LeaveCriticalSection(lVar3);
      }
      return;
    }
    if (param_2 == *(int *)(puVar6 + 2)) {
      cVar9 = FUN_18057a5b0(3);
      if (cVar9 != '\0') {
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
        FUN_18057a4b0(0x180879360,3,&UNK_1807e5a70,&UNK_1807e5ba8,0xe9,param_2);
      }
      goto code_r0x000180653992;
    }
    puVar6 = (undefined8 *)*puVar6;
  } while( true );
}

