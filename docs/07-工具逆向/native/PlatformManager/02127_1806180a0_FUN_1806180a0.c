
int FUN_1806180a0(ulonglong param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5,
                 longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  int iVar8;
  int iVar9;
  longlong lVar10;
  undefined *puVar11;
  ulonglong uStackX_8;
  longlong lStack_40;
  longlong *plStack_38;
  
  lVar10 = -1;
  uStackX_8 = param_1;
  if (param_2 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807de920,&UNK_1807de968,0x94f);
    }
    iVar8 = -0x1fffffff;
  }
  else {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    cVar4 = FUN_1805f5520(0x180879580);
    if (cVar4 == '\0') {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807cca48,&UNK_1807de968,0x957);
      }
      iVar8 = -0x1ffff8e8;
    }
    else {
      puVar11 = &UNK_1807c90ad;
      iVar8 = 0;
      lVar3 = *param_4;
      if (2 < (ulonglong)(param_4[1] - lVar3 >> 5)) {
        puVar11 = (undefined *)
                  (param_2 + 2 + *(longlong *)(lVar3 + 0x30) + *(longlong *)(lVar3 + 0x10));
        iVar8 = ((param_3 - (int)*(longlong *)(lVar3 + 0x10)) - (int)*(longlong *)(lVar3 + 0x30)) +
                -2;
      }
      plVar7 = (longlong *)(lVar3 + 0x20);
      if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
        plVar7 = (longlong *)*plVar7;
      }
      uVar5 = atoi(plVar7);
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd580(0x180879580,&lStack_40,uVar5);
      if (lStack_40 == 0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18057a310();
          FUN_18057a4b0(uVar6,4,&UNK_1807de8d0,&UNK_1807de968,0x96a,uVar5);
        }
        iVar8 = -0x1ffffcea;
      }
      else {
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
        plVar7 = plRam0000000180879370;
        lVar3 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar3 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar9 = *(int *)(lVar3 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          if (iVar9 < 2) {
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
            FUN_18057a4b0(0x180879360,1,&UNK_1807de7e8,&UNK_1807de968,0x96f,uVar5,puVar11);
          }
        }
        uStackX_8 = uStackX_8 & 0xffffffff00000000;
        iVar8 = FUN_1806a3c70(lStack_40,puVar11,iVar8,&uStackX_8,cVar4);
        if (iVar8 == 0) {
          _snprintf(param_5,param_6 + -1,&UNK_1807dea3c,&UNK_1807d7774,(undefined4)uStackX_8);
          plVar7 = plStack_38;
          iVar9 = 0;
          iVar8 = 0;
          if (plStack_38 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_38 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            iVar8 = iVar9;
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_38)(plStack_38);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_38 + 8))();
              }
            }
          }
          goto code_r0x0001806184f0;
        }
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18057a310();
          FUN_18057a4b0(uVar6,4,&UNK_1807de888,&UNK_1807de968,0x975);
        }
      }
      plVar7 = plStack_38;
      if (plStack_38 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_38 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_38)(plStack_38);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_38 + 8))();
          }
        }
      }
    }
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar8);
code_r0x0001806184f0:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_5 + lVar10) != '\0');
  *param_7 = lVar10;
  return iVar8;
}

