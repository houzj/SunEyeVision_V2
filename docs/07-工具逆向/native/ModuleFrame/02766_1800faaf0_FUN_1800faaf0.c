
undefined8 *
FUN_1800faaf0(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             undefined8 param_5,longlong *param_6)

{
  char cVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  ulonglong extraout_RAX;
  ulonglong uVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  
  uVar4 = param_1[1];
  if (0x333333333333331 < uVar4) {
    FUN_18001ee90(param_6 + 8);
    operator_delete((void *)param_6[8]);
    if (0xf < (ulonglong)param_6[7]) {
      operator_delete((void *)param_6[4]);
    }
    param_6[7] = 0xf;
    param_6[6] = 0;
    *(undefined1 *)(param_6 + 4) = 0;
    operator_delete(param_6);
    std::_Xlength_error("map/set<T> too long");
    uVar4 = extraout_RAX;
  }
  param_1[1] = uVar4 + 1;
  param_6[1] = (longlong)param_4;
  if (param_4 == (undefined8 *)*param_1) {
    ((undefined8 *)*param_1)[1] = param_6;
    *(longlong **)*param_1 = param_6;
    lVar5 = *param_1;
  }
  else {
    if (param_3 != '\0') {
      *param_4 = param_6;
      if (param_4 == *(undefined8 **)*param_1) {
        *(longlong **)*param_1 = param_6;
      }
      goto LAB_1800fabb9;
    }
    param_4[2] = param_6;
    lVar5 = *param_1;
    if (param_4 != *(undefined8 **)(lVar5 + 0x10)) goto LAB_1800fabb9;
  }
  *(longlong **)(lVar5 + 0x10) = param_6;
LAB_1800fabb9:
  cVar1 = *(char *)(param_6[1] + 0x18);
  plVar6 = param_6;
  do {
    if (cVar1 != '\0') {
      lVar5 = *param_1;
      *param_2 = param_6;
      *(undefined1 *)(*(longlong *)(lVar5 + 8) + 0x18) = 1;
      return param_2;
    }
    plVar7 = (longlong *)plVar6[1];
    plVar8 = *(longlong **)plVar7[1];
    if (plVar7 == plVar8) {
      lVar5 = ((longlong *)plVar7[1])[2];
      if (*(char *)(lVar5 + 0x18) == '\0') {
        *(undefined1 *)(plVar7 + 3) = 1;
        *(undefined1 *)(lVar5 + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
        plVar6 = *(longlong **)(plVar6[1] + 8);
      }
      else {
        if (plVar6 == (longlong *)plVar7[2]) {
          plVar6 = (longlong *)plVar7[2];
          plVar7[2] = *plVar6;
          if (*(char *)(*plVar6 + 0x19) == '\0') {
            *(longlong **)(*plVar6 + 8) = plVar7;
          }
          plVar6[1] = plVar7[1];
          if (plVar7 == *(longlong **)(*param_1 + 8)) {
            *(longlong **)(*param_1 + 8) = plVar6;
          }
          else {
            plVar8 = (longlong *)plVar7[1];
            if (plVar7 == (longlong *)*plVar8) {
              *plVar8 = (longlong)plVar6;
            }
            else {
              plVar8[2] = (longlong)plVar6;
            }
          }
          *plVar6 = (longlong)plVar7;
          plVar7[1] = (longlong)plVar6;
          plVar6 = plVar7;
        }
        *(undefined1 *)(plVar6[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
        plVar7 = *(longlong **)(plVar6[1] + 8);
        plVar8 = (longlong *)*plVar7;
        *plVar7 = plVar8[2];
        if (*(char *)(plVar8[2] + 0x19) == '\0') {
          *(longlong **)(plVar8[2] + 8) = plVar7;
        }
        plVar8[1] = plVar7[1];
        if (plVar7 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar8;
          plVar8[2] = (longlong)plVar7;
        }
        else {
          plVar2 = (longlong *)plVar7[1];
          if (plVar7 == (longlong *)plVar2[2]) {
            plVar2[2] = (longlong)plVar8;
            plVar8[2] = (longlong)plVar7;
          }
          else {
            *plVar2 = (longlong)plVar8;
            plVar8[2] = (longlong)plVar7;
          }
        }
LAB_1800fadae:
        plVar7[1] = (longlong)plVar8;
      }
    }
    else {
      if ((char)plVar8[3] != '\0') {
        if (plVar6 == (longlong *)*plVar7) {
          lVar5 = *plVar7;
          *plVar7 = *(longlong *)(lVar5 + 0x10);
          if (*(char *)(*(longlong *)(lVar5 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar5 + 0x10) + 8) = plVar7;
          }
          *(longlong *)(lVar5 + 8) = plVar7[1];
          if (plVar7 == *(longlong **)(*param_1 + 8)) {
            *(longlong *)(*param_1 + 8) = lVar5;
          }
          else {
            plVar6 = (longlong *)plVar7[1];
            if (plVar7 == (longlong *)plVar6[2]) {
              plVar6[2] = lVar5;
            }
            else {
              *plVar6 = lVar5;
            }
          }
          *(longlong **)(lVar5 + 0x10) = plVar7;
          plVar7[1] = lVar5;
          plVar6 = plVar7;
        }
        *(undefined1 *)(plVar6[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
        plVar7 = *(longlong **)(plVar6[1] + 8);
        plVar8 = (longlong *)plVar7[2];
        plVar7[2] = *plVar8;
        if (*(char *)(*plVar8 + 0x19) == '\0') {
          *(longlong **)(*plVar8 + 8) = plVar7;
        }
        plVar8[1] = plVar7[1];
        if (plVar7 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar8;
        }
        else {
          puVar3 = (undefined8 *)plVar7[1];
          if (plVar7 == (longlong *)*puVar3) {
            *puVar3 = plVar8;
          }
          else {
            puVar3[2] = plVar8;
          }
        }
        *plVar8 = (longlong)plVar7;
        goto LAB_1800fadae;
      }
      *(undefined1 *)(plVar7 + 3) = 1;
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
      plVar6 = *(longlong **)(plVar6[1] + 8);
    }
    cVar1 = *(char *)(plVar6[1] + 0x18);
  } while( true );
}

