
undefined8 *
FUN_180173aa0(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,void *param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  uint uVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  bool bVar12;
  undefined8 *local_38;
  undefined8 local_30;
  
  local_30 = 0xfffffffffffffffe;
  puVar8 = (undefined8 *)*param_1;
  bVar12 = true;
  local_38 = puVar8;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar2 = param_4[3];
    puVar9 = (undefined8 *)puVar8[1];
    do {
      puVar8 = puVar9;
      if (param_3 == '\0') {
        puVar9 = puVar8 + 4;
        uVar3 = puVar8[6];
        if (0xf < (ulonglong)puVar8[7]) {
          puVar9 = (undefined8 *)*puVar9;
        }
        uVar4 = param_4[2];
        puVar10 = param_4;
        if (0xf < uVar2) {
          puVar10 = (undefined8 *)*param_4;
        }
        uVar11 = uVar3;
        if (uVar4 < uVar3) {
          uVar11 = uVar4;
        }
        if (uVar11 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar10,puVar9,uVar11);
        }
        if (uVar6 == 0) {
          if (uVar4 < uVar3) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar4 != uVar3);
          }
        }
        bVar12 = (int)uVar6 < 0;
      }
      else {
        puVar9 = puVar8 + 4;
        uVar3 = param_4[2];
        puVar10 = param_4;
        if (0xf < uVar2) {
          puVar10 = (undefined8 *)*param_4;
        }
        uVar4 = puVar8[6];
        if (0xf < (ulonglong)puVar8[7]) {
          puVar9 = (undefined8 *)*puVar9;
        }
        uVar11 = uVar3;
        if (uVar4 < uVar3) {
          uVar11 = uVar4;
        }
        if (uVar11 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar9,puVar10,uVar11);
        }
        if (uVar6 == 0) {
          if (uVar4 < uVar3) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar4 != uVar3);
          }
        }
        bVar12 = -1 < (int)uVar6;
      }
      if (bVar12 == false) {
        puVar9 = (undefined8 *)puVar8[2];
      }
      else {
        puVar9 = (undefined8 *)*puVar8;
      }
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
  }
  puVar9 = puVar8;
  if (bVar12 != false) {
    if (puVar8 == (undefined8 *)*local_38) {
      puVar8 = (undefined8 *)FUN_180172880(param_1,&local_38,1,puVar8,param_4,param_5);
      *param_2 = *puVar8;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
      puVar9 = (undefined8 *)*puVar8;
      if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar9[2] + 0x19);
        puVar10 = (undefined8 *)puVar9[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
          puVar9 = puVar10;
          puVar10 = (undefined8 *)puVar10[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar8[1] + 0x19);
        puVar10 = (undefined8 *)puVar8[1];
        puVar9 = puVar8;
        while ((puVar5 = puVar10, cVar1 == '\0' && (puVar9 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar10 = (undefined8 *)puVar5[1];
          puVar9 = puVar5;
        }
        if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
          puVar9 = puVar5;
        }
      }
    }
    else {
      puVar9 = (undefined8 *)puVar8[2];
    }
  }
  iVar7 = FUN_180020a60(puVar9 + 4,param_4);
  if (iVar7 < 0) {
    puVar8 = (undefined8 *)FUN_180172880(param_1,&local_38,bVar12,puVar8,param_4,param_5);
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
    *param_2 = puVar9;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

