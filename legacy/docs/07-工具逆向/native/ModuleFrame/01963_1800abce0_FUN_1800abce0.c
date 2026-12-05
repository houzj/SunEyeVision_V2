
undefined8 *
FUN_1800abce0(longlong *param_1,undefined8 *param_2,undefined8 param_3,ushort *param_4,void *param_5
             )

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  uint uVar5;
  int iVar6;
  undefined8 *puVar7;
  ushort *puVar8;
  ushort *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  bool bVar13;
  longlong *local_res8;
  undefined1 local_30 [8];
  
  puVar7 = (undefined8 *)*param_1;
  bVar13 = true;
  puVar11 = puVar7;
  if (*(char *)((longlong)puVar7[1] + 0x19) == '\0') {
    uVar2 = *(ulonglong *)(param_4 + 8);
    puVar10 = (undefined8 *)puVar7[1];
    do {
      puVar11 = puVar10;
      puVar8 = (ushort *)(puVar11 + 4);
      uVar3 = puVar11[6];
      if (7 < (ulonglong)puVar11[7]) {
        puVar8 = *(ushort **)puVar8;
      }
      puVar9 = param_4;
      if (7 < *(ulonglong *)(param_4 + 0xc)) {
        puVar9 = *(ushort **)param_4;
      }
      uVar12 = uVar3;
      if (uVar2 < uVar3) {
        uVar12 = uVar2;
      }
      for (; uVar5 = 0, uVar12 != 0; uVar12 = uVar12 - 1) {
        if (*puVar9 != *puVar8) {
          uVar5 = 1;
          if (*puVar9 < *puVar8) {
            uVar5 = 0xffffffff;
          }
          break;
        }
        puVar9 = puVar9 + 1;
        puVar8 = puVar8 + 1;
      }
      if (uVar5 == 0) {
        if (uVar2 < uVar3) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar2 != uVar3);
        }
      }
      bVar13 = (int)uVar5 < 0;
      if (bVar13) {
        puVar10 = (undefined8 *)*puVar11;
      }
      else {
        puVar10 = (undefined8 *)puVar11[2];
      }
    } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
  }
  puVar10 = puVar11;
  local_res8 = param_1;
  if (bVar13 != false) {
    if (puVar11 == (undefined8 *)*puVar7) {
      puVar7 = (undefined8 *)FUN_1800aba10(param_1,&local_res8,1,puVar11);
      *param_2 = *puVar7;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
      puVar10 = (undefined8 *)*puVar11;
      if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
        puVar7 = (undefined8 *)puVar10[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar7[2] + 0x19);
          puVar10 = puVar7;
          puVar7 = (undefined8 *)puVar7[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar11[1] + 0x19);
        puVar7 = (undefined8 *)puVar11[1];
        puVar10 = puVar11;
        while ((puVar4 = puVar7, cVar1 == '\0' && (puVar10 == (undefined8 *)*puVar4))) {
          cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar7 = (undefined8 *)puVar4[1];
          puVar10 = puVar4;
        }
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          puVar10 = puVar4;
        }
      }
    }
    else {
      puVar10 = (undefined8 *)puVar11[2];
    }
  }
  iVar6 = FUN_1800ab630(puVar10 + 4,param_4);
  if (iVar6 < 0) {
    puVar7 = (undefined8 *)FUN_1800aba10(local_res8,local_30,bVar13,puVar11);
    *param_2 = *puVar7;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (7 < *(ulonglong *)((longlong)param_5 + 0x38)) {
      operator_delete(*(void **)((longlong)param_5 + 0x20));
    }
    *(undefined8 *)((longlong)param_5 + 0x38) = 7;
    *(undefined8 *)((longlong)param_5 + 0x30) = 0;
    *(undefined2 *)((longlong)param_5 + 0x20) = 0;
    operator_delete(param_5);
    *param_2 = puVar10;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

