
int FUN_180627150(ulonglong param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  bool bVar12;
  ulonglong uStackX_8;
  byte abStackX_10 [8];
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar13;
  longlong lStack_40;
  longlong *plStack_38;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  lVar3 = *param_2;
  lVar11 = -1;
  uStackX_8 = param_1;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x40) {
    puVar10 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar7 = atoi(puVar10);
    uStackX_8 = uStackX_8 & 0xffffffffffffff00;
    abStackX_10[0] = 0;
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar8 = FUN_1805e7120(0x180879580,uVar7,&uStackX_8,abStackX_10);
    if (iVar8 == 0) {
      bVar12 = (char)uStackX_8 != '\0';
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805d6520(0x180879580,&lStack_40,uVar7);
      if (lStack_40 != 0) {
        _snprintf(param_3,param_4 + -1,&UNK_1807e1118,&UNK_1807d7774,bVar12,
                  CONCAT44(uVar13,(uint)abStackX_10[0]));
        plVar5 = plStack_38;
        if (plStack_38 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_38 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_38)(plStack_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_38 + 8))();
            }
          }
        }
        goto code_r0x0001806273d7;
      }
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e1058,0x148b,&UNK_1807e1128);
      }
      plVar5 = plStack_38;
      iVar8 = -0x1ffffcfe;
      if (plStack_38 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_38 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_38)(plStack_38);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_38 + 8))();
          }
        }
      }
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        FUN_18057a4b0(uVar9,4,&UNK_1807e1038,&UNK_1807e1058,0x1485);
      }
    }
  }
  else {
    iVar8 = -0x1ffffef7;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807deda0,&UNK_1807e1058,0x147d,CONCAT44(uVar13,2),
                    lVar3 - lVar4 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar8);
code_r0x0001806273d7:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_3 + lVar11) != '\0');
  *param_5 = lVar11;
  return iVar8;
}

