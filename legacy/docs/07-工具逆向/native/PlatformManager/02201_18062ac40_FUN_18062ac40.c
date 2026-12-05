
int FUN_18062ac40(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5
                 ,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  int iVar13;
  undefined8 in_stack_ffffffffffffff80;
  undefined4 uVar14;
  undefined1 auStack_60 [8];
  longlong *plStack_58;
  undefined1 auStack_50 [8];
  longlong *plStack_48;
  undefined8 *puStack_40;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff80 >> 0x20);
  lVar12 = param_2 + 1 + *(longlong *)(*param_4 + 0x10);
  iVar13 = (param_3 - (int)*(longlong *)(*param_4 + 0x10)) + -1;
  puStack_40 = (undefined8 *)0x0;
  puStack_38 = (undefined8 *)0x0;
  uStack_30 = 0;
  iVar7 = FUN_18058ce70(lVar12,iVar13,&UNK_1807cc60c,&puStack_40);
  puVar10 = puStack_40;
  lVar11 = -1;
  if ((iVar7 == 0) && (5 < (ulonglong)((longlong)puStack_38 - (longlong)puStack_40 >> 5))) {
    puVar8 = puStack_40;
    if (0xf < (ulonglong)puStack_40[3]) {
      puVar8 = (undefined8 *)*puStack_40;
    }
    iVar7 = atoi(puVar8);
    if (iVar7 == 100000) {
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
      plVar3 = plRam0000000180879370;
      lVar5 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        puVar10 = puStack_40;
      }
      if (lVar5 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar10 = puStack_40;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar10 = puStack_40;
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
              puVar10 = puStack_40;
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar5 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        puVar10 = puStack_40;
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
          FUN_18057a4b0(0x180879360,2,&UNK_1807e1cf8,&UNK_1807e1d18,0x173f);
          puVar10 = puStack_40;
        }
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar8 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_60);
      iVar7 = (**(code **)(*(longlong *)*puVar8 + 0x28))((longlong *)*puVar8,lVar12,iVar13);
      if (plStack_58 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_58 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        puVar10 = puStack_40;
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_58)(plStack_58);
code_r0x00018062b06a:
          LOCK();
          piVar2 = (int *)((longlong)plStack_58 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar10 = puStack_40;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_58 + 8))(plStack_58);
            puVar10 = puStack_40;
          }
        }
      }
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
      plVar3 = plRam0000000180879370;
      lVar5 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        puVar10 = puStack_40;
      }
      if (lVar5 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar10 = puStack_40;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar10 = puStack_40;
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
              puVar10 = puStack_40;
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar5 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        puVar10 = puStack_40;
        if (iVar4 < 3) {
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
          FUN_18057a4b0(0x180879360,2,&UNK_1807e1e30,&UNK_1807e1d18,0x1744,CONCAT44(uVar14,iVar7));
          puVar10 = puStack_40;
        }
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar8 = (undefined8 *)FUN_1805a8040(0x180879460,auStack_50);
      iVar7 = (**(code **)(*(longlong *)*puVar8 + 0x28))((longlong *)*puVar8,lVar12,iVar13);
      if (plStack_48 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_48 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        puVar10 = puStack_40;
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_48)(plStack_48);
          plStack_58 = plStack_48;
          goto code_r0x00018062b06a;
        }
      }
    }
    puVar8 = puVar10;
    if (puVar10 != puStack_38) {
      do {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
        puVar8 = puVar8 + 4;
      } while (puVar8 != puStack_38);
    }
    __3_YAXPEAX_Z(puVar10);
    if (iVar7 == 0) {
      _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
      goto code_r0x00018062b193;
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar12 = (longlong)puStack_38 - (longlong)puVar10;
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807cca18,&UNK_1807e1d18,0x1738,lVar12 >> 5,6);
    }
    iVar7 = -0x1ffffef7;
    if (puVar10 != (undefined8 *)0x0) {
      puVar8 = puVar10;
      if (puVar10 != puStack_38) {
        do {
          if (0xf < (ulonglong)puVar8[3]) {
            __3_YAXPEAX_Z(*puVar8);
          }
          puVar8[3] = 0xf;
          puVar8[2] = 0;
          *(undefined1 *)puVar8 = 0;
          puVar8 = puVar8 + 4;
        } while (puVar8 != puStack_38);
      }
      __3_YAXPEAX_Z(puVar10);
    }
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar7);
code_r0x00018062b193:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_5 + lVar11) != '\0');
  *param_7 = lVar11;
  cVar6 = FUN_18057a5b0(0);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,0,&UNK_1807e1e08,&UNK_1807e1d18,0x1749);
  }
  return iVar7;
}

