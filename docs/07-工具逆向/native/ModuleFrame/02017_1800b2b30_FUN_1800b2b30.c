
undefined8 *
FUN_1800b2b30(longlong *param_1,undefined8 *param_2,undefined8 param_3,int *param_4,void *param_5)

{
  char cVar1;
  bool bVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 local_res8 [8];
  
  puVar4 = (undefined8 *)*param_1;
  bVar2 = true;
  puVar5 = puVar4;
  if (*(char *)((longlong)puVar4[1] + 0x19) == '\0') {
    puVar3 = (undefined8 *)puVar4[1];
    do {
      puVar5 = puVar3;
      bVar2 = *param_4 < *(int *)(puVar5 + 4);
      if (bVar2) {
        puVar3 = (undefined8 *)*puVar5;
      }
      else {
        puVar3 = (undefined8 *)puVar5[2];
      }
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if (bVar2) {
    if (puVar5 == (undefined8 *)*puVar4) {
      puVar4 = (undefined8 *)FUN_1800b2850(param_1,local_res8,1);
      *param_2 = *puVar4;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar4 = (undefined8 *)*puVar5;
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar4[2] + 0x19);
        puVar3 = (undefined8 *)puVar4[2];
        while (puVar5 = puVar4, cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
          puVar4 = puVar3;
          puVar3 = (undefined8 *)puVar3[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar4 = (undefined8 *)puVar5[1];
        while ((puVar3 = puVar4, cVar1 == '\0' && (puVar5 == (undefined8 *)*puVar3))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar4 = (undefined8 *)puVar3[1];
          puVar5 = puVar3;
        }
        if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
          puVar5 = puVar3;
        }
      }
    }
    else {
      puVar5 = (undefined8 *)puVar5[2];
    }
  }
  if (*(int *)(puVar5 + 4) < *param_4) {
    puVar4 = (undefined8 *)FUN_1800b2850();
    *param_2 = *puVar4;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_1800b34c0((longlong)param_5 + 0x28,local_res8,**(undefined8 **)((longlong)param_5 + 0x28),
                  *(undefined8 **)((longlong)param_5 + 0x28));
    operator_delete(*(void **)((longlong)param_5 + 0x28));
    operator_delete(param_5);
    *param_2 = puVar5;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

