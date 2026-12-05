
undefined8 *
FUN_180074c70(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             void *param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong *plVar5;
  uint uVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong _Size;
  undefined8 *puVar11;
  bool bVar12;
  longlong *local_res8;
  
  puVar8 = (undefined8 *)*param_1;
  bVar12 = true;
  puVar11 = puVar8;
  local_res8 = param_1;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar10 = (undefined8 *)puVar8[1];
    do {
      puVar11 = puVar10;
      puVar10 = puVar11 + 4;
      uVar4 = puVar11[6];
      if (0xf < (ulonglong)puVar11[7]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      puVar9 = param_4;
      if (0xf < uVar3) {
        puVar9 = (undefined8 *)*param_4;
      }
      _Size = uVar4;
      if (uVar2 < uVar4) {
        _Size = uVar2;
      }
      if (_Size == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = memcmp(puVar9,puVar10,_Size);
      }
      if (uVar6 == 0) {
        if (uVar2 < uVar4) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar2 != uVar4);
        }
      }
      bVar12 = (int)uVar6 < 0;
      if (bVar12) {
        puVar10 = (undefined8 *)*puVar11;
      }
      else {
        puVar10 = (undefined8 *)puVar11[2];
      }
    } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
  }
  plVar5 = local_res8;
  puVar10 = puVar11;
  if (bVar12 != false) {
    if (puVar11 == (undefined8 *)*puVar8) {
      puVar8 = (undefined8 *)FUN_1800749a0(local_res8,&local_res8,1,puVar11);
      *param_2 = *puVar8;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
      puVar10 = (undefined8 *)*puVar11;
      if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
        puVar8 = (undefined8 *)puVar10[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar8[2] + 0x19);
          puVar10 = puVar8;
          puVar8 = (undefined8 *)puVar8[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar11[1] + 0x19);
        puVar8 = (undefined8 *)puVar11[1];
        puVar10 = puVar11;
        while ((puVar9 = puVar8, cVar1 == '\0' && (puVar10 == (undefined8 *)*puVar9))) {
          cVar1 = *(char *)((longlong)puVar9[1] + 0x19);
          puVar8 = (undefined8 *)puVar9[1];
          puVar10 = puVar9;
        }
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          puVar10 = puVar9;
        }
      }
    }
    else {
      puVar10 = (undefined8 *)puVar11[2];
    }
  }
  iVar7 = FUN_180020a60(puVar10 + 4,param_4);
  if (iVar7 < 0) {
    puVar8 = (undefined8 *)FUN_1800749a0(plVar5,&local_res8,bVar12,puVar11);
    *param_2 = *puVar8;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (0xf < *(ulonglong *)((longlong)param_5 + 0x38)) {
      operator_delete(*(void **)((longlong)param_5 + 0x20));
    }
    *(undefined8 *)((longlong)param_5 + 0x38) = 0xf;
    *(undefined8 *)((longlong)param_5 + 0x30) = 0;
    *(undefined1 *)((longlong)param_5 + 0x20) = 0;
    operator_delete(param_5);
    *param_2 = puVar10;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

