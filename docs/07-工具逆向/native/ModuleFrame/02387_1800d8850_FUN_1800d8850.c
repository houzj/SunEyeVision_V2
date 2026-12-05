
undefined8 *
FUN_1800d8850(longlong *param_1,undefined8 *param_2,undefined8 param_3,int *param_4,void *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  undefined1 local_res8 [8];
  
  puVar2 = (undefined8 *)*param_1;
  puVar4 = (undefined8 *)puVar2[1];
  cVar5 = '\x01';
  puVar3 = puVar2;
  if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
    do {
      puVar3 = puVar4;
      if ((*param_4 < *(int *)(puVar3 + 4)) ||
         ((*param_4 <= *(int *)(puVar3 + 4) && (*(ulonglong *)(param_4 + 2) < (ulonglong)puVar3[5]))
         )) {
        cVar5 = '\x01';
        puVar4 = (undefined8 *)*puVar3;
      }
      else {
        cVar5 = '\0';
        puVar4 = (undefined8 *)puVar3[2];
      }
    } while (*(char *)((longlong)puVar4 + 0x19) == '\0');
  }
  if (cVar5 != '\0') {
    if (puVar3 == (undefined8 *)*puVar2) {
      puVar2 = (undefined8 *)
               FUN_1800d8570(param_1,local_res8,CONCAT71((int7)((ulonglong)puVar4 >> 8),1));
      *param_2 = *puVar2;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar2 = (undefined8 *)*puVar3;
      if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar2[2] + 0x19);
        puVar4 = (undefined8 *)puVar2[2];
        while (puVar3 = puVar2, cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar4[2] + 0x19);
          puVar2 = puVar4;
          puVar4 = (undefined8 *)puVar4[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar2 = (undefined8 *)puVar3[1];
        while ((puVar4 = puVar2, cVar1 == '\0' && (puVar3 == (undefined8 *)*puVar4))) {
          cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar2 = (undefined8 *)puVar4[1];
          puVar3 = puVar4;
        }
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          puVar3 = puVar4;
        }
      }
    }
    else {
      puVar3 = (undefined8 *)puVar3[2];
    }
  }
  if ((*(int *)(puVar3 + 4) < *param_4) ||
     ((*(int *)(puVar3 + 4) <= *param_4 && ((ulonglong)puVar3[5] < *(ulonglong *)(param_4 + 2))))) {
    puVar2 = (undefined8 *)FUN_1800d8570(param_1,local_res8,cVar5);
    *param_2 = *puVar2;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_180092660((longlong)param_5 + 0x30,local_res8,**(undefined8 **)((longlong)param_5 + 0x30),
                  *(undefined8 **)((longlong)param_5 + 0x30));
    operator_delete(*(void **)((longlong)param_5 + 0x30));
    operator_delete(param_5);
    *param_2 = puVar3;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

