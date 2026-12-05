
undefined8 *
FUN_1805a4570(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 *param_4,
             undefined8 param_5,longlong *param_6)

{
  longlong *plVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  char cVar7;
  longlong *plVar8;
  
  cVar7 = (char)param_3;
  uVar3 = param_1[1];
  if (0x492492492492490 < uVar3) {
    plVar5 = (longlong *)param_6[5];
    plVar6 = (longlong *)*plVar5;
    *plVar5 = (longlong)plVar5;
    *(longlong *)(param_6[5] + 8) = param_6[5];
    param_6[6] = 0;
    if (plVar6 != (longlong *)param_6[5]) {
      do {
        plVar6 = (longlong *)*plVar6;
        __3_YAXPEAX_Z();
        cVar7 = (char)param_3;
        param_2 = plVar6;
      } while (plVar6 != (longlong *)param_6[5]);
    }
    __3_YAXPEAX_Z(param_6[5]);
    __3_YAXPEAX_Z(param_6);
    uVar3 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd530);
  }
  param_1[1] = uVar3 + 1;
  param_6[1] = (longlong)param_4;
  if (param_4 == (undefined8 *)*param_1) {
    ((undefined8 *)*param_1)[1] = param_6;
    *(longlong **)*param_1 = param_6;
    lVar4 = *param_1;
  }
  else {
    if (cVar7 != '\0') {
      *param_4 = param_6;
      if (param_4 == *(undefined8 **)*param_1) {
        *(longlong **)*param_1 = param_6;
      }
      goto code_r0x0001805a4644;
    }
    param_4[2] = param_6;
    lVar4 = *param_1;
    if (param_4 != *(undefined8 **)(lVar4 + 0x10)) goto code_r0x0001805a4644;
  }
  *(longlong **)(lVar4 + 0x10) = param_6;
code_r0x0001805a4644:
  cVar7 = *(char *)(param_6[1] + 0x18);
  plVar5 = param_6;
  do {
    if (cVar7 != '\0') {
      lVar4 = *param_1;
      *param_2 = (longlong)param_6;
      *(undefined1 *)(*(longlong *)(lVar4 + 8) + 0x18) = 1;
      return param_2;
    }
    plVar6 = (longlong *)plVar5[1];
    plVar8 = *(longlong **)plVar6[1];
    if (plVar6 == plVar8) {
      lVar4 = ((longlong *)plVar6[1])[2];
      if (*(char *)(lVar4 + 0x18) == '\0') {
        *(undefined1 *)(plVar6 + 3) = 1;
        *(undefined1 *)(lVar4 + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar5[1] + 8) + 0x18) = 0;
        plVar5 = *(longlong **)(plVar5[1] + 8);
      }
      else {
        if (plVar5 == (longlong *)plVar6[2]) {
          plVar5 = (longlong *)plVar6[2];
          plVar6[2] = *plVar5;
          if (*(char *)(*plVar5 + 0x19) == '\0') {
            *(longlong **)(*plVar5 + 8) = plVar6;
          }
          plVar5[1] = plVar6[1];
          if (plVar6 == *(longlong **)(*param_1 + 8)) {
            *(longlong **)(*param_1 + 8) = plVar5;
          }
          else {
            plVar8 = (longlong *)plVar6[1];
            if (plVar6 == (longlong *)*plVar8) {
              *plVar8 = (longlong)plVar5;
            }
            else {
              plVar8[2] = (longlong)plVar5;
            }
          }
          *plVar5 = (longlong)plVar6;
          plVar6[1] = (longlong)plVar5;
          plVar5 = plVar6;
        }
        *(undefined1 *)(plVar5[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar5[1] + 8) + 0x18) = 0;
        plVar6 = *(longlong **)(plVar5[1] + 8);
        plVar8 = (longlong *)*plVar6;
        *plVar6 = plVar8[2];
        if (*(char *)(plVar8[2] + 0x19) == '\0') {
          *(longlong **)(plVar8[2] + 8) = plVar6;
        }
        plVar8[1] = plVar6[1];
        if (plVar6 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar8;
          plVar8[2] = (longlong)plVar6;
        }
        else {
          plVar1 = (longlong *)plVar6[1];
          if (plVar6 == (longlong *)plVar1[2]) {
            plVar1[2] = (longlong)plVar8;
            plVar8[2] = (longlong)plVar6;
          }
          else {
            *plVar1 = (longlong)plVar8;
            plVar8[2] = (longlong)plVar6;
          }
        }
code_r0x0001805a483e:
        plVar6[1] = (longlong)plVar8;
      }
    }
    else {
      if ((char)plVar8[3] != '\0') {
        if (plVar5 == (longlong *)*plVar6) {
          lVar4 = *plVar6;
          *plVar6 = *(longlong *)(lVar4 + 0x10);
          if (*(char *)(*(longlong *)(lVar4 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar4 + 0x10) + 8) = plVar6;
          }
          *(longlong *)(lVar4 + 8) = plVar6[1];
          if (plVar6 == *(longlong **)(*param_1 + 8)) {
            *(longlong *)(*param_1 + 8) = lVar4;
          }
          else {
            plVar5 = (longlong *)plVar6[1];
            if (plVar6 == (longlong *)plVar5[2]) {
              plVar5[2] = lVar4;
            }
            else {
              *plVar5 = lVar4;
            }
          }
          *(longlong **)(lVar4 + 0x10) = plVar6;
          plVar6[1] = lVar4;
          plVar5 = plVar6;
        }
        *(undefined1 *)(plVar5[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar5[1] + 8) + 0x18) = 0;
        plVar6 = *(longlong **)(plVar5[1] + 8);
        plVar8 = (longlong *)plVar6[2];
        plVar6[2] = *plVar8;
        if (*(char *)(*plVar8 + 0x19) == '\0') {
          *(longlong **)(*plVar8 + 8) = plVar6;
        }
        plVar8[1] = plVar6[1];
        if (plVar6 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar8;
        }
        else {
          puVar2 = (undefined8 *)plVar6[1];
          if (plVar6 == (longlong *)*puVar2) {
            *puVar2 = plVar8;
          }
          else {
            puVar2[2] = plVar8;
          }
        }
        *plVar8 = (longlong)plVar6;
        goto code_r0x0001805a483e;
      }
      *(undefined1 *)(plVar6 + 3) = 1;
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar5[1] + 8) + 0x18) = 0;
      plVar5 = *(longlong **)(plVar5[1] + 8);
    }
    cVar7 = *(char *)(plVar5[1] + 0x18);
  } while( true );
}

