
undefined8 *
FUN_1806f9510(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             undefined8 param_5)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  code *pcVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  
  if (0xfffffffffffffffd < (ulonglong)param_1[1]) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd530);
    pcVar4 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar4)();
    return puVar5;
  }
  plVar6 = (longlong *)FUN_1806f9210(param_1,param_5);
  param_1[1] = param_1[1] + 1;
  plVar6[1] = (longlong)param_4;
  if (param_4 == (undefined8 *)*param_1) {
    ((undefined8 *)*param_1)[1] = plVar6;
    *(longlong **)*param_1 = plVar6;
    *(longlong **)(*param_1 + 0x10) = plVar6;
  }
  else if (param_3 == '\0') {
    param_4[2] = plVar6;
    if (param_4 == *(undefined8 **)(*param_1 + 0x10)) {
      *(longlong **)(*param_1 + 0x10) = plVar6;
    }
  }
  else {
    *param_4 = plVar6;
    if (param_4 == *(undefined8 **)*param_1) {
      *(longlong **)*param_1 = plVar6;
    }
  }
  cVar1 = *(char *)(plVar6[1] + 0x18);
  plVar7 = plVar6;
  do {
    if (cVar1 != '\0') {
      lVar2 = *(longlong *)(*param_1 + 8);
      *param_2 = plVar6;
      *(undefined1 *)(lVar2 + 0x18) = 1;
      return param_2;
    }
    plVar8 = (longlong *)plVar7[1];
    plVar9 = *(longlong **)plVar8[1];
    if (plVar8 == plVar9) {
      lVar2 = ((longlong *)plVar8[1])[2];
      if (*(char *)(lVar2 + 0x18) == '\0') {
        *(undefined1 *)(plVar8 + 3) = 1;
        *(undefined1 *)(lVar2 + 0x18) = 1;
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
code_r0x0001806f978e:
        plVar8[1] = (longlong)plVar9;
      }
    }
    else {
      if ((char)plVar9[3] != '\0') {
        if (plVar7 == (longlong *)*plVar8) {
          lVar2 = *plVar8;
          *plVar8 = *(longlong *)(lVar2 + 0x10);
          if (*(char *)(*(longlong *)(lVar2 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar2 + 0x10) + 8) = plVar8;
          }
          *(longlong *)(lVar2 + 8) = plVar8[1];
          if (plVar8 == *(longlong **)(*param_1 + 8)) {
            *(longlong *)(*param_1 + 8) = lVar2;
          }
          else {
            plVar7 = (longlong *)plVar8[1];
            if (plVar8 == (longlong *)plVar7[2]) {
              plVar7[2] = lVar2;
            }
            else {
              *plVar7 = lVar2;
            }
          }
          *(longlong **)(lVar2 + 0x10) = plVar8;
          plVar8[1] = lVar2;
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
          puVar5 = (undefined8 *)plVar8[1];
          if (plVar8 == (longlong *)*puVar5) {
            *puVar5 = plVar9;
          }
          else {
            puVar5[2] = plVar9;
          }
        }
        *plVar9 = (longlong)plVar8;
        goto code_r0x0001806f978e;
      }
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(plVar9 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
      plVar7 = *(longlong **)(plVar7[1] + 8);
    }
    cVar1 = *(char *)(plVar7[1] + 0x18);
  } while( true );
}

