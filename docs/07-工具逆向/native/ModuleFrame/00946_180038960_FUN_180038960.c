
undefined8 *
FUN_180038960(undefined8 *param_1,undefined8 *param_2,ushort *param_3,undefined8 *param_4,
             undefined8 param_5)

{
  char cVar1;
  longlong lVar2;
  ushort *puVar3;
  undefined8 *puVar4;
  ushort *puVar5;
  ushort *puVar6;
  ushort *puVar7;
  ushort *puVar8;
  ushort *puVar9;
  undefined1 local_30 [24];
  
  if (param_1[1] == 0) {
    FUN_180039b50(param_1,param_2,1,*param_1);
    return param_2;
  }
  puVar6 = (ushort *)*param_1;
  if (param_3 == *(ushort **)puVar6) {
    puVar6 = *(ushort **)(param_3 + 0x10);
    for (puVar7 = (ushort *)*param_4; puVar7 != (ushort *)param_4[1]; puVar7 = puVar7 + 1) {
      if (puVar6 == *(ushort **)(param_3 + 0x14)) {
        if (puVar7 != (ushort *)param_4[1]) goto LAB_180038d0c;
        break;
      }
      if (*puVar7 < *puVar6) goto LAB_180038a0e;
      if (*puVar6 < *puVar7) goto LAB_180038d0c;
      puVar6 = puVar6 + 1;
    }
    if (puVar6 != *(ushort **)(param_3 + 0x14)) {
LAB_180038a0e:
      FUN_180039b50(param_1,param_2,1,param_3);
      return param_2;
    }
  }
  else if (param_3 == puVar6) {
    lVar2 = *(longlong *)(puVar6 + 8);
    param_3 = (ushort *)*param_4;
    for (puVar6 = *(ushort **)(lVar2 + 0x20); puVar6 != *(ushort **)(lVar2 + 0x28);
        puVar6 = puVar6 + 1) {
      if (param_3 == (ushort *)param_4[1]) {
        if (puVar6 != *(ushort **)(lVar2 + 0x28)) goto LAB_180038d0c;
        break;
      }
      if (*puVar6 < *param_3) goto LAB_180038a8f;
      if (*param_3 < *puVar6) goto LAB_180038d0c;
      param_3 = param_3 + 1;
    }
    if (param_3 != (ushort *)param_4[1]) {
LAB_180038a8f:
      FUN_180039b50(param_1,param_2,0,lVar2);
      return param_2;
    }
  }
  else {
    puVar7 = *(ushort **)(param_3 + 0x10);
    puVar3 = (ushort *)param_4[1];
    puVar5 = (ushort *)*param_4;
    for (puVar8 = puVar5; puVar8 != puVar3; puVar8 = puVar8 + 1) {
      if (puVar7 == *(ushort **)(param_3 + 0x14)) {
        if (puVar8 != puVar3) goto LAB_180038bf0;
        break;
      }
      if (*puVar8 < *puVar7) goto LAB_180038b0e;
      if (*puVar7 < *puVar8) goto LAB_180038bf0;
      puVar7 = puVar7 + 1;
    }
    if (puVar7 != *(ushort **)(param_3 + 0x14)) {
LAB_180038b0e:
      if (*(char *)((longlong)param_3 + 0x19) == '\0') {
        puVar7 = *(ushort **)param_3;
        if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
          cVar1 = *(char *)((longlong)*(ushort **)(puVar7 + 8) + 0x19);
          puVar8 = *(ushort **)(puVar7 + 8);
          while (cVar1 == '\0') {
            cVar1 = *(char *)((longlong)*(ushort **)(puVar8 + 8) + 0x19);
            puVar7 = puVar8;
            puVar8 = *(ushort **)(puVar8 + 8);
          }
        }
        else {
          cVar1 = *(char *)((longlong)*(ushort **)(param_3 + 4) + 0x19);
          puVar8 = *(ushort **)(param_3 + 4);
          puVar7 = param_3;
          while ((puVar9 = puVar8, cVar1 == '\0' && (puVar7 == *(ushort **)puVar9))) {
            cVar1 = *(char *)((longlong)*(ushort **)(puVar9 + 4) + 0x19);
            puVar8 = *(ushort **)(puVar9 + 4);
            puVar7 = puVar9;
          }
          if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
            puVar7 = puVar9;
          }
        }
      }
      else {
        puVar7 = *(ushort **)(param_3 + 8);
      }
      puVar9 = puVar5;
      for (puVar8 = *(ushort **)(puVar7 + 0x10); puVar8 != *(ushort **)(puVar7 + 0x14);
          puVar8 = puVar8 + 1) {
        if (puVar9 == puVar3) {
          if (puVar8 != *(ushort **)(puVar7 + 0x14)) goto LAB_180038bf0;
          break;
        }
        if (*puVar8 < *puVar9) goto LAB_180038bb0;
        if (*puVar9 < *puVar8) goto LAB_180038bf0;
        puVar9 = puVar9 + 1;
      }
      if (puVar9 != puVar3) {
LAB_180038bb0:
        if (*(char *)(*(longlong *)(puVar7 + 8) + 0x19) != '\0') {
          FUN_180039b50(param_1,param_2,0);
          return param_2;
        }
        FUN_180039b50(param_1,param_2,1,param_3);
        return param_2;
      }
    }
LAB_180038bf0:
    puVar8 = puVar5;
    for (puVar7 = *(ushort **)(param_3 + 0x10); puVar7 != *(ushort **)(param_3 + 0x14);
        puVar7 = puVar7 + 1) {
      if (puVar8 == puVar3) {
        if (puVar7 != *(ushort **)(param_3 + 0x14)) goto LAB_180038d0c;
        break;
      }
      if (*puVar7 < *puVar8) goto LAB_180038c3e;
      if (*puVar8 < *puVar7) goto LAB_180038d0c;
      puVar8 = puVar8 + 1;
    }
    if (puVar8 != puVar3) {
LAB_180038c3e:
      puVar7 = param_3;
      if (*(char *)((longlong)param_3 + 0x19) == '\0') {
        puVar7 = *(ushort **)(param_3 + 8);
        if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
          cVar1 = *(char *)((longlong)*(ushort **)puVar7 + 0x19);
          puVar8 = *(ushort **)puVar7;
          while (cVar1 == '\0') {
            cVar1 = *(char *)((longlong)*(ushort **)puVar8 + 0x19);
            puVar7 = puVar8;
            puVar8 = *(ushort **)puVar8;
          }
        }
        else {
          cVar1 = *(char *)((longlong)*(ushort **)(param_3 + 4) + 0x19);
          puVar9 = *(ushort **)(param_3 + 4);
          puVar8 = param_3;
          while ((puVar7 = puVar9, cVar1 == '\0' && (puVar8 == *(ushort **)(puVar7 + 8)))) {
            cVar1 = *(char *)((longlong)*(ushort **)(puVar7 + 4) + 0x19);
            puVar9 = *(ushort **)(puVar7 + 4);
            puVar8 = puVar7;
          }
        }
      }
      if (puVar7 != puVar6) {
        puVar6 = *(ushort **)(puVar7 + 0x10);
        for (; puVar5 != puVar3; puVar5 = puVar5 + 1) {
          if (puVar6 == *(ushort **)(puVar7 + 0x14)) {
            if (puVar5 != puVar3) goto LAB_180038d0c;
            break;
          }
          if (*puVar5 < *puVar6) goto LAB_180038cd2;
          if (*puVar6 < *puVar5) goto LAB_180038d0c;
          puVar6 = puVar6 + 1;
        }
        if (puVar6 == *(ushort **)(puVar7 + 0x14)) goto LAB_180038d0c;
      }
LAB_180038cd2:
      if (*(char *)(*(longlong *)(param_3 + 8) + 0x19) != '\0') {
        FUN_180039b50(param_1,param_2,0,param_3);
        return param_2;
      }
      FUN_180039b50(param_1,param_2,1);
      return param_2;
    }
  }
LAB_180038d0c:
  puVar4 = (undefined8 *)FUN_18003a040(param_1,local_30,param_3,param_4,param_5);
  *param_2 = *puVar4;
  return param_2;
}

