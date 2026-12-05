
undefined8 *
FUN_1800384f0(undefined8 *param_1,undefined8 *param_2,char *param_3,undefined8 *param_4,
             undefined8 param_5)

{
  char cVar1;
  longlong lVar2;
  char *pcVar3;
  undefined8 *puVar4;
  char *pcVar5;
  char *pcVar6;
  char *pcVar7;
  char *pcVar8;
  char *pcVar9;
  undefined1 local_30 [24];
  
  if (param_1[1] == 0) {
    FUN_180039b50(param_1,param_2,1,*param_1);
    return param_2;
  }
  pcVar7 = (char *)*param_1;
  if (param_3 == *(char **)pcVar7) {
    pcVar7 = *(char **)(param_3 + 0x20);
    for (pcVar5 = (char *)*param_4; pcVar5 != (char *)param_4[1]; pcVar5 = pcVar5 + 1) {
      if (pcVar7 == *(char **)(param_3 + 0x28)) {
        if (pcVar5 != (char *)param_4[1]) goto LAB_180038898;
        break;
      }
      if (*pcVar5 < *pcVar7) goto LAB_18003859a;
      if (*pcVar7 < *pcVar5) goto LAB_180038898;
      pcVar7 = pcVar7 + 1;
    }
    if (pcVar7 != *(char **)(param_3 + 0x28)) {
LAB_18003859a:
      FUN_180039b50(param_1,param_2,1,param_3);
      return param_2;
    }
  }
  else if (param_3 == pcVar7) {
    lVar2 = *(longlong *)(pcVar7 + 0x10);
    param_3 = (char *)*param_4;
    for (pcVar7 = *(char **)(lVar2 + 0x20); pcVar7 != *(char **)(lVar2 + 0x28); pcVar7 = pcVar7 + 1)
    {
      if (param_3 == (char *)param_4[1]) {
        if (pcVar7 != *(char **)(lVar2 + 0x28)) goto LAB_180038898;
        break;
      }
      if (*pcVar7 < *param_3) goto LAB_18003861a;
      if (*param_3 < *pcVar7) goto LAB_180038898;
      param_3 = param_3 + 1;
    }
    if (param_3 != (char *)param_4[1]) {
LAB_18003861a:
      FUN_180039b50(param_1,param_2,0,lVar2);
      return param_2;
    }
  }
  else {
    pcVar5 = *(char **)(param_3 + 0x20);
    pcVar3 = (char *)param_4[1];
    pcVar6 = (char *)*param_4;
    for (pcVar8 = pcVar6; pcVar8 != pcVar3; pcVar8 = pcVar8 + 1) {
      if (pcVar5 == *(char **)(param_3 + 0x28)) {
        if (pcVar8 != pcVar3) goto LAB_18003877e;
        break;
      }
      if (*pcVar8 < *pcVar5) goto LAB_18003869a;
      if (*pcVar5 < *pcVar8) goto LAB_18003877e;
      pcVar5 = pcVar5 + 1;
    }
    if (pcVar5 != *(char **)(param_3 + 0x28)) {
LAB_18003869a:
      if (param_3[0x19] == '\0') {
        pcVar5 = *(char **)param_3;
        if (pcVar5[0x19] == '\0') {
          cVar1 = (*(char **)(pcVar5 + 0x10))[0x19];
          pcVar8 = *(char **)(pcVar5 + 0x10);
          while (cVar1 == '\0') {
            cVar1 = (*(char **)(pcVar8 + 0x10))[0x19];
            pcVar5 = pcVar8;
            pcVar8 = *(char **)(pcVar8 + 0x10);
          }
        }
        else {
          cVar1 = (*(char **)(param_3 + 8))[0x19];
          pcVar8 = *(char **)(param_3 + 8);
          pcVar5 = param_3;
          while ((pcVar9 = pcVar8, cVar1 == '\0' && (pcVar5 == *(char **)pcVar9))) {
            cVar1 = (*(char **)(pcVar9 + 8))[0x19];
            pcVar8 = *(char **)(pcVar9 + 8);
            pcVar5 = pcVar9;
          }
          if (pcVar5[0x19] == '\0') {
            pcVar5 = pcVar9;
          }
        }
      }
      else {
        pcVar5 = *(char **)(param_3 + 0x10);
      }
      pcVar9 = pcVar6;
      for (pcVar8 = *(char **)(pcVar5 + 0x20); pcVar8 != *(char **)(pcVar5 + 0x28);
          pcVar8 = pcVar8 + 1) {
        if (pcVar9 == pcVar3) {
          if (pcVar8 != *(char **)(pcVar5 + 0x28)) goto LAB_18003877e;
          break;
        }
        if (*pcVar8 < *pcVar9) goto LAB_18003873e;
        if (*pcVar9 < *pcVar8) goto LAB_18003877e;
        pcVar9 = pcVar9 + 1;
      }
      if (pcVar9 != pcVar3) {
LAB_18003873e:
        if (*(char *)(*(longlong *)(pcVar5 + 0x10) + 0x19) != '\0') {
          FUN_180039b50(param_1,param_2,0);
          return param_2;
        }
        FUN_180039b50(param_1,param_2,1,param_3);
        return param_2;
      }
    }
LAB_18003877e:
    pcVar8 = pcVar6;
    for (pcVar5 = *(char **)(param_3 + 0x20); pcVar5 != *(char **)(param_3 + 0x28);
        pcVar5 = pcVar5 + 1) {
      if (pcVar8 == pcVar3) {
        if (pcVar5 != *(char **)(param_3 + 0x28)) goto LAB_180038898;
        break;
      }
      if (*pcVar5 < *pcVar8) goto LAB_1800387ca;
      if (*pcVar8 < *pcVar5) goto LAB_180038898;
      pcVar8 = pcVar8 + 1;
    }
    if (pcVar8 != pcVar3) {
LAB_1800387ca:
      pcVar5 = param_3;
      if (param_3[0x19] == '\0') {
        pcVar5 = *(char **)(param_3 + 0x10);
        if (pcVar5[0x19] == '\0') {
          cVar1 = (*(char **)pcVar5)[0x19];
          pcVar8 = *(char **)pcVar5;
          while (cVar1 == '\0') {
            cVar1 = (*(char **)pcVar8)[0x19];
            pcVar5 = pcVar8;
            pcVar8 = *(char **)pcVar8;
          }
        }
        else {
          cVar1 = (*(char **)(param_3 + 8))[0x19];
          pcVar9 = *(char **)(param_3 + 8);
          pcVar8 = param_3;
          while ((pcVar5 = pcVar9, cVar1 == '\0' && (pcVar8 == *(char **)(pcVar5 + 0x10)))) {
            cVar1 = (*(char **)(pcVar5 + 8))[0x19];
            pcVar9 = *(char **)(pcVar5 + 8);
            pcVar8 = pcVar5;
          }
        }
      }
      if (pcVar5 != pcVar7) {
        pcVar7 = *(char **)(pcVar5 + 0x20);
        for (; pcVar6 != pcVar3; pcVar6 = pcVar6 + 1) {
          if (pcVar7 == *(char **)(pcVar5 + 0x28)) {
            if (pcVar6 != pcVar3) goto LAB_180038898;
            break;
          }
          if (*pcVar6 < *pcVar7) goto LAB_18003885e;
          if (*pcVar7 < *pcVar6) goto LAB_180038898;
          pcVar7 = pcVar7 + 1;
        }
        if (pcVar7 == *(char **)(pcVar5 + 0x28)) goto LAB_180038898;
      }
LAB_18003885e:
      if (*(char *)(*(longlong *)(param_3 + 0x10) + 0x19) != '\0') {
        FUN_180039b50(param_1,param_2,0,param_3);
        return param_2;
      }
      FUN_180039b50(param_1,param_2,1);
      return param_2;
    }
  }
LAB_180038898:
  puVar4 = (undefined8 *)FUN_180039e20(param_1,local_30,param_3,param_4,param_5);
  *param_2 = *puVar4;
  return param_2;
}

