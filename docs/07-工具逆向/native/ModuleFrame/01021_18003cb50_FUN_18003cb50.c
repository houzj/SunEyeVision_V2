
undefined8 *
FUN_18003cb50(undefined8 param_1,undefined8 *param_2,char param_3,longlong *param_4,
             undefined8 param_5,longlong *param_6)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  code *pcVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  
  if (0x492492492492490 < DAT_1802b21a8) {
    operator_delete(param_6);
    std::_Xlength_error("map/set<T> too long");
    pcVar4 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar4)();
    return puVar5;
  }
  DAT_1802b21a8 = DAT_1802b21a8 + 1;
  param_6[1] = (longlong)param_4;
  if (param_4 == DAT_1802b21a0) {
    DAT_1802b21a0[1] = (longlong)param_6;
    *DAT_1802b21a0 = (longlong)param_6;
  }
  else {
    if (param_3 != '\0') {
      *param_4 = (longlong)param_6;
      if (param_4 == (longlong *)*DAT_1802b21a0) {
        *DAT_1802b21a0 = (longlong)param_6;
      }
      goto LAB_18003cbea;
    }
    param_4[2] = (longlong)param_6;
    if (param_4 != (longlong *)DAT_1802b21a0[2]) goto LAB_18003cbea;
  }
  DAT_1802b21a0[2] = (longlong)param_6;
LAB_18003cbea:
  cVar1 = *(char *)(param_6[1] + 0x18);
  plVar7 = DAT_1802b21a0;
  plVar6 = param_6;
  do {
    DAT_1802b21a0 = plVar7;
    if (cVar1 != '\0') {
      *param_2 = param_6;
      *(undefined1 *)(plVar7[1] + 0x18) = 1;
      return param_2;
    }
    plVar7 = (longlong *)plVar6[1];
    plVar8 = *(longlong **)plVar7[1];
    if (plVar7 == plVar8) {
      lVar2 = ((longlong *)plVar7[1])[2];
      if (*(char *)(lVar2 + 0x18) == '\0') {
        *(undefined1 *)(plVar7 + 3) = 1;
        *(undefined1 *)(lVar2 + 0x18) = 1;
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
          if (plVar7 == (longlong *)DAT_1802b21a0[1]) {
            DAT_1802b21a0[1] = (longlong)plVar6;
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
        if (plVar7 == (longlong *)DAT_1802b21a0[1]) {
          DAT_1802b21a0[1] = (longlong)plVar8;
          plVar8[2] = (longlong)plVar7;
        }
        else {
          plVar3 = (longlong *)plVar7[1];
          if (plVar7 == (longlong *)plVar3[2]) {
            plVar3[2] = (longlong)plVar8;
            plVar8[2] = (longlong)plVar7;
          }
          else {
            *plVar3 = (longlong)plVar8;
            plVar8[2] = (longlong)plVar7;
          }
        }
LAB_18003cdee:
        plVar7[1] = (longlong)plVar8;
      }
    }
    else {
      if ((char)plVar8[3] != '\0') {
        if (plVar6 == (longlong *)*plVar7) {
          lVar2 = *plVar7;
          *plVar7 = *(longlong *)(lVar2 + 0x10);
          if (*(char *)(*(longlong *)(lVar2 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar2 + 0x10) + 8) = plVar7;
          }
          *(longlong *)(lVar2 + 8) = plVar7[1];
          if (plVar7 == (longlong *)DAT_1802b21a0[1]) {
            DAT_1802b21a0[1] = lVar2;
          }
          else {
            plVar6 = (longlong *)plVar7[1];
            if (plVar7 == (longlong *)plVar6[2]) {
              plVar6[2] = lVar2;
            }
            else {
              *plVar6 = lVar2;
            }
          }
          *(longlong **)(lVar2 + 0x10) = plVar7;
          plVar7[1] = lVar2;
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
        if (plVar7 == (longlong *)DAT_1802b21a0[1]) {
          DAT_1802b21a0[1] = (longlong)plVar8;
        }
        else {
          puVar5 = (undefined8 *)plVar7[1];
          if (plVar7 == (longlong *)*puVar5) {
            *puVar5 = plVar8;
          }
          else {
            puVar5[2] = plVar8;
          }
        }
        *plVar8 = (longlong)plVar7;
        goto LAB_18003cdee;
      }
      *(undefined1 *)(plVar7 + 3) = 1;
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
      plVar6 = *(longlong **)(plVar6[1] + 8);
    }
    cVar1 = *(char *)(plVar6[1] + 0x18);
    plVar7 = DAT_1802b21a0;
  } while( true );
}

