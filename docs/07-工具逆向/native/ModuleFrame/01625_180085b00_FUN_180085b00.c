
longlong *
FUN_180085b00(longlong *param_1,longlong *param_2,char param_3,undefined8 *param_4,
             undefined8 param_5,longlong *param_6)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  ulonglong extraout_RAX;
  ulonglong uVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  
  uVar5 = param_1[1];
  if (0x492492492492490 < uVar5) {
    param_2 = (longlong *)param_6[6];
    if (param_2 != (longlong *)0x0) {
      LOCK();
      plVar7 = param_2 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*param_2)(param_2);
        LOCK();
        piVar1 = (int *)((longlong)param_2 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*param_2 + 8))(param_2);
        }
      }
    }
    operator_delete(param_6);
    std::_Xlength_error("map/set<T> too long");
    uVar5 = extraout_RAX;
  }
  param_1[1] = uVar5 + 1;
  param_6[1] = (longlong)param_4;
  if (param_4 == (undefined8 *)*param_1) {
    ((undefined8 *)*param_1)[1] = param_6;
    *(longlong **)*param_1 = param_6;
    lVar6 = *param_1;
  }
  else {
    if (param_3 != '\0') {
      *param_4 = param_6;
      if (param_4 == *(undefined8 **)*param_1) {
        *(longlong **)*param_1 = param_6;
      }
      goto LAB_180085bc1;
    }
    param_4[2] = param_6;
    lVar6 = *param_1;
    if (param_4 != *(undefined8 **)(lVar6 + 0x10)) goto LAB_180085bc1;
  }
  *(longlong **)(lVar6 + 0x10) = param_6;
LAB_180085bc1:
  cVar2 = *(char *)(param_6[1] + 0x18);
  plVar7 = param_6;
  do {
    if (cVar2 != '\0') {
      lVar6 = *param_1;
      *param_2 = (longlong)param_6;
      *(undefined1 *)(*(longlong *)(lVar6 + 8) + 0x18) = 1;
      return param_2;
    }
    plVar8 = (longlong *)plVar7[1];
    plVar9 = *(longlong **)plVar8[1];
    if (plVar8 == plVar9) {
      lVar6 = ((longlong *)plVar8[1])[2];
      if (*(char *)(lVar6 + 0x18) == '\0') {
        *(undefined1 *)(plVar8 + 3) = 1;
        *(undefined1 *)(lVar6 + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
        plVar7 = *(longlong **)(plVar7[1] + 8);
      }
      else {
        if (plVar7 == (longlong *)plVar8[2]) {
          plVar7 = (longlong *)plVar8[2];
          plVar8[2] = *plVar7;
          if (*(char *)(*plVar7 + 0x19) == '\0') {
            *(longlong **)(*plVar7 + 8) = plVar8;
          }
          plVar7[1] = plVar8[1];
          if (plVar8 == *(longlong **)(*param_1 + 8)) {
            *(longlong **)(*param_1 + 8) = plVar7;
          }
          else {
            plVar9 = (longlong *)plVar8[1];
            if (plVar8 == (longlong *)*plVar9) {
              *plVar9 = (longlong)plVar7;
            }
            else {
              plVar9[2] = (longlong)plVar7;
            }
          }
          *plVar7 = (longlong)plVar8;
          plVar8[1] = (longlong)plVar7;
          plVar7 = plVar8;
        }
        *(undefined1 *)(plVar7[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
        plVar8 = *(longlong **)(plVar7[1] + 8);
        plVar9 = (longlong *)*plVar8;
        *plVar8 = plVar9[2];
        if (*(char *)(plVar9[2] + 0x19) == '\0') {
          *(longlong **)(plVar9[2] + 8) = plVar8;
        }
        plVar9[1] = plVar8[1];
        if (plVar8 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar9;
          plVar9[2] = (longlong)plVar8;
        }
        else {
          plVar3 = (longlong *)plVar8[1];
          if (plVar8 == (longlong *)plVar3[2]) {
            plVar3[2] = (longlong)plVar9;
            plVar9[2] = (longlong)plVar8;
          }
          else {
            *plVar3 = (longlong)plVar9;
            plVar9[2] = (longlong)plVar8;
          }
        }
LAB_180085db0:
        plVar8[1] = (longlong)plVar9;
      }
    }
    else {
      if ((char)plVar9[3] != '\0') {
        if (plVar7 == (longlong *)*plVar8) {
          lVar6 = *plVar8;
          *plVar8 = *(longlong *)(lVar6 + 0x10);
          if (*(char *)(*(longlong *)(lVar6 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar6 + 0x10) + 8) = plVar8;
          }
          *(longlong *)(lVar6 + 8) = plVar8[1];
          if (plVar8 == *(longlong **)(*param_1 + 8)) {
            *(longlong *)(*param_1 + 8) = lVar6;
          }
          else {
            plVar7 = (longlong *)plVar8[1];
            if (plVar8 == (longlong *)plVar7[2]) {
              plVar7[2] = lVar6;
            }
            else {
              *plVar7 = lVar6;
            }
          }
          *(longlong **)(lVar6 + 0x10) = plVar8;
          plVar8[1] = lVar6;
          plVar7 = plVar8;
        }
        *(undefined1 *)(plVar7[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
        plVar8 = *(longlong **)(plVar7[1] + 8);
        plVar9 = (longlong *)plVar8[2];
        plVar8[2] = *plVar9;
        if (*(char *)(*plVar9 + 0x19) == '\0') {
          *(longlong **)(*plVar9 + 8) = plVar8;
        }
        plVar9[1] = plVar8[1];
        if (plVar8 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar9;
        }
        else {
          puVar4 = (undefined8 *)plVar8[1];
          if (plVar8 == (longlong *)*puVar4) {
            *puVar4 = plVar9;
          }
          else {
            puVar4[2] = plVar9;
          }
        }
        *plVar9 = (longlong)plVar8;
        goto LAB_180085db0;
      }
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(plVar9 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
      plVar7 = *(longlong **)(plVar7[1] + 8);
    }
    cVar2 = *(char *)(plVar7[1] + 0x18);
  } while( true );
}

