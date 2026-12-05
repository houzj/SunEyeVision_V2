
void FUN_18009e590(longlong *param_1,longlong *param_2)

{
  int *piVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  ulonglong _Size;
  
  plVar9 = (longlong *)*param_1;
  plVar7 = (longlong *)*plVar9;
  if (plVar7 != plVar9) {
    do {
      plVar8 = plVar9;
      if ((int)plVar7[9] == (int)param_2[7]) {
        uVar2 = param_2[5];
        plVar6 = param_2 + 3;
        plVar5 = plVar7 + 5;
        if (0xf < (ulonglong)param_2[6]) {
          plVar6 = (longlong *)*plVar6;
        }
        uVar3 = plVar7[7];
        if (0xf < (ulonglong)plVar7[8]) {
          plVar5 = (longlong *)*plVar5;
        }
        _Size = uVar2;
        if (uVar3 < uVar2) {
          _Size = uVar3;
        }
        uVar4 = 0;
        if (_Size != 0) {
          uVar4 = memcmp(plVar5,plVar6,_Size);
        }
        if (uVar4 == 0) {
          if (uVar3 < uVar2) goto LAB_18009e64a;
          uVar4 = (uint)(uVar3 != uVar2);
        }
        if ((((uVar4 != 0) || ((int)plVar7[4] != (int)param_2[2])) || (plVar7[2] != *param_2)) ||
           (plVar8 = plVar7, plVar7 + 2 == param_2)) goto LAB_18009e64a;
        plVar6 = (longlong *)*plVar7;
        *(longlong **)plVar7[1] = plVar6;
        *(longlong *)(*plVar7 + 8) = plVar7[1];
        param_1[1] = param_1[1] + -1;
        if (0xf < (ulonglong)plVar7[8]) {
          operator_delete((void *)plVar7[5]);
        }
        plVar7[8] = 0xf;
        plVar7[7] = 0;
        *(undefined1 *)(plVar7 + 5) = 0;
        plVar8 = (longlong *)plVar7[3];
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar5 = plVar8 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar1 = (int *)((longlong)plVar8 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
        operator_delete(plVar7);
      }
      else {
LAB_18009e64a:
        plVar6 = (longlong *)*plVar7;
        plVar9 = plVar8;
      }
      plVar7 = plVar6;
    } while (plVar6 != (longlong *)*param_1);
  }
  if (plVar9 != (longlong *)*param_1) {
    *(longlong *)plVar9[1] = *plVar9;
    *(longlong *)(*plVar9 + 8) = plVar9[1];
    param_1[1] = param_1[1] + -1;
    FUN_18009dd10(plVar9 + 2);
    operator_delete(plVar9);
  }
  return;
}

