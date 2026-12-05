
undefined8 *
FUN_18003ce20(ulonglong param_1,undefined8 *param_2,undefined8 param_3,uint *param_4,void *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  bool bVar6;
  ulonglong local_res8;
  
  bVar6 = true;
  uVar5 = param_1;
  puVar4 = DAT_1802b21a0;
  if (*(char *)((longlong)DAT_1802b21a0[1] + 0x19) == '\0') {
    uVar5 = (ulonglong)*param_4;
    puVar3 = (undefined8 *)DAT_1802b21a0[1];
    do {
      puVar4 = puVar3;
      bVar6 = (int)*param_4 < *(int *)(puVar4 + 4);
      if (bVar6) {
        puVar3 = (undefined8 *)*puVar4;
      }
      else {
        puVar3 = (undefined8 *)puVar4[2];
      }
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  local_res8 = param_1;
  if (bVar6) {
    if (puVar4 == (undefined8 *)*DAT_1802b21a0) {
      puVar4 = (undefined8 *)FUN_18003cb50(uVar5,&local_res8,1);
      *param_2 = *puVar4;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar3 = (undefined8 *)*puVar4;
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
        puVar2 = (undefined8 *)puVar3[2];
        while (puVar4 = puVar3, cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar2[2] + 0x19);
          puVar3 = puVar2;
          puVar2 = (undefined8 *)puVar2[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar3 = (undefined8 *)puVar4[1];
        while ((puVar2 = puVar3, cVar1 == '\0' && (puVar4 == (undefined8 *)*puVar2))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar3 = (undefined8 *)puVar2[1];
          puVar4 = puVar2;
        }
        if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
          puVar4 = puVar2;
        }
      }
    }
    else {
      puVar4 = (undefined8 *)puVar4[2];
    }
  }
  if (*(int *)(puVar4 + 4) < (int)*param_4) {
    puVar4 = (undefined8 *)FUN_18003cb50(uVar5,&local_res8);
    *param_2 = *puVar4;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    operator_delete(param_5);
    *param_2 = puVar4;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

