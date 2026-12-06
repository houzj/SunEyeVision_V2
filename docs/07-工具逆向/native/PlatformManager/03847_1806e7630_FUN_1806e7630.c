
undefined8 * FUN_1806e7630(undefined8 *param_1,longlong *param_2,longlong *param_3)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  
  plVar3 = param_2 + (((longlong)param_3 - (longlong)param_2 >> 3) -
                      ((longlong)param_3 - (longlong)param_2 >> 0x3f) >> 1);
  FUN_1806e7210(param_2,plVar3,param_3 + -1);
  plVar6 = plVar3 + 1;
  while (plVar8 = plVar3, param_2 < plVar8) {
    if ((*(int *)(plVar8[-1] + 0x38) < *(int *)(*plVar8 + 0x38)) ||
       (plVar3 = plVar8 + -1, *(int *)(*plVar8 + 0x38) < *(int *)(plVar8[-1] + 0x38))) break;
  }
  plVar3 = plVar6;
  plVar5 = plVar8;
  if (plVar6 < param_3) {
    do {
      plVar3 = plVar6;
      if ((*(int *)(*plVar6 + 0x38) < *(int *)(*plVar8 + 0x38)) ||
         (*(int *)(*plVar8 + 0x38) < *(int *)(*plVar6 + 0x38))) break;
      plVar6 = plVar6 + 1;
      plVar3 = plVar6;
    } while (plVar6 < param_3);
  }
joined_r0x0001806e76d3:
  do {
    plVar4 = plVar8;
    if (param_3 <= plVar6) {
joined_r0x0001806e7717:
      for (; param_2 < plVar8; plVar8 = plVar8 + -1) {
        plVar4 = plVar4 + -1;
        iVar1 = *(int *)(*plVar4 + 0x38);
        if (*(int *)(*plVar5 + 0x38) <= iVar1) {
          if (*(int *)(*plVar5 + 0x38) < iVar1) break;
          plVar5 = plVar5 + -1;
          if (plVar5 != plVar4) {
            lVar2 = *plVar5;
            *plVar5 = *plVar4;
            *plVar4 = lVar2;
          }
        }
      }
      if (plVar8 == param_2) {
        if (plVar6 == param_3) {
          *param_1 = plVar5;
          param_1[1] = plVar3;
          return param_1;
        }
        if (plVar3 != plVar6) {
          lVar2 = *plVar5;
          *plVar5 = *plVar3;
          *plVar3 = lVar2;
        }
        lVar2 = *plVar5;
        *plVar5 = *plVar6;
        *plVar6 = lVar2;
        plVar6 = plVar6 + 1;
        plVar3 = plVar3 + 1;
        plVar5 = plVar5 + 1;
      }
      else {
        plVar8 = plVar8 + -1;
        if (plVar6 == param_3) {
          plVar5 = plVar5 + -1;
          if (plVar8 != plVar5) {
            lVar2 = *plVar8;
            *plVar8 = *plVar5;
            *plVar5 = lVar2;
          }
          lVar2 = *plVar5;
          *plVar5 = plVar3[-1];
          plVar3[-1] = lVar2;
          plVar3 = plVar3 + -1;
        }
        else {
          lVar2 = *plVar6;
          *plVar6 = *plVar8;
          *plVar8 = lVar2;
          plVar6 = plVar6 + 1;
        }
      }
      goto joined_r0x0001806e76d3;
    }
    iVar1 = *(int *)(*plVar6 + 0x38);
    plVar7 = plVar3;
    if (iVar1 <= *(int *)(*plVar5 + 0x38)) {
      if (iVar1 < *(int *)(*plVar5 + 0x38)) goto joined_r0x0001806e7717;
      plVar7 = plVar3 + 1;
      if (plVar3 != plVar6) {
        lVar2 = *plVar3;
        *plVar3 = *plVar6;
        *plVar6 = lVar2;
      }
    }
    plVar6 = plVar6 + 1;
    plVar3 = plVar7;
  } while( true );
}

