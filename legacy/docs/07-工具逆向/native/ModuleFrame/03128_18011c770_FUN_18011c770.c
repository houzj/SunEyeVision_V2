
undefined8 *
FUN_18011c770(longlong *param_1,undefined8 *param_2,undefined8 param_3,int *param_4,void *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 local_res8 [8];
  
  puVar2 = (undefined8 *)*param_1;
  puVar5 = (undefined8 *)puVar2[1];
  cVar3 = '\x01';
  puVar4 = puVar2;
  if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
    do {
      puVar4 = puVar5;
      if ((*param_4 < *(int *)((longlong)puVar4 + 0x1c)) ||
         ((*param_4 <= *(int *)((longlong)puVar4 + 0x1c) && (param_4[1] < *(int *)(puVar4 + 4))))) {
        cVar3 = '\x01';
        puVar5 = (undefined8 *)*puVar4;
      }
      else {
        cVar3 = '\0';
        puVar5 = (undefined8 *)puVar4[2];
      }
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  if (cVar3 != '\0') {
    if (puVar4 == (undefined8 *)*puVar2) {
      puVar2 = (undefined8 *)
               FUN_1800745b0(param_1,local_res8,CONCAT71((int7)((ulonglong)puVar5 >> 8),1));
      *param_2 = *puVar2;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar2 = (undefined8 *)*puVar4;
      if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar2[2] + 0x19);
        puVar5 = (undefined8 *)puVar2[2];
        while (puVar4 = puVar2, cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar5[2] + 0x19);
          puVar2 = puVar5;
          puVar5 = (undefined8 *)puVar5[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar2 = (undefined8 *)puVar4[1];
        while ((puVar5 = puVar2, cVar1 == '\0' && (puVar4 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar2 = (undefined8 *)puVar5[1];
          puVar4 = puVar5;
        }
        if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
          puVar4 = puVar5;
        }
      }
    }
    else {
      puVar4 = (undefined8 *)puVar4[2];
    }
  }
  if ((*(int *)((longlong)puVar4 + 0x1c) < *param_4) ||
     ((*(int *)((longlong)puVar4 + 0x1c) <= *param_4 && (*(int *)(puVar4 + 4) < param_4[1])))) {
    puVar2 = (undefined8 *)FUN_1800745b0(param_1,local_res8,cVar3);
    *param_2 = *puVar2;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    operator_delete(param_5);
    *param_2 = puVar4;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

