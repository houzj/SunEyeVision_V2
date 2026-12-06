
undefined8 *
FUN_1800d6ec0(longlong *param_1,undefined8 *param_2,undefined8 param_3,int *param_4,
             undefined1 param_5)

{
  char cVar1;
  bool bVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined1 local_res8 [8];
  
  puVar3 = (undefined8 *)*param_1;
  puVar5 = (undefined8 *)puVar3[1];
  bVar2 = true;
  puVar6 = puVar3;
  if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
    do {
      puVar6 = puVar5;
      if ((*param_4 < *(int *)(puVar6 + 4)) ||
         ((*param_4 <= *(int *)(puVar6 + 4) && (*(ulonglong *)(param_4 + 2) < (ulonglong)puVar6[5]))
         )) {
        bVar2 = true;
        puVar5 = (undefined8 *)*puVar6;
      }
      else {
        bVar2 = false;
        puVar5 = (undefined8 *)puVar6[2];
      }
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  puVar4 = puVar6;
  if (bVar2) {
    if (puVar6 == (undefined8 *)*puVar3) {
      puVar3 = (undefined8 *)
               FUN_1800d7df0(param_1,local_res8,CONCAT71((int7)((ulonglong)puVar5 >> 8),1),puVar6,
                             param_4,param_5,0xfffffffffffffffe);
      *param_2 = *puVar3;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
      puVar4 = (undefined8 *)*puVar6;
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar4[2] + 0x19);
        puVar3 = (undefined8 *)puVar4[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
          puVar4 = puVar3;
          puVar3 = (undefined8 *)puVar3[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar3 = (undefined8 *)puVar6[1];
        puVar4 = puVar6;
        while ((puVar5 = puVar3, cVar1 == '\0' && (puVar4 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar3 = (undefined8 *)puVar5[1];
          puVar4 = puVar5;
        }
        if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
          puVar4 = puVar5;
        }
      }
    }
    else {
      puVar4 = (undefined8 *)puVar6[2];
    }
  }
  if ((*(int *)(puVar4 + 4) < *param_4) ||
     ((*(int *)(puVar4 + 4) <= *param_4 && ((ulonglong)puVar4[5] < *(ulonglong *)(param_4 + 2))))) {
    puVar3 = (undefined8 *)
             FUN_1800d7df0(param_1,local_res8,bVar2,puVar6,param_4,param_5,0xfffffffffffffffe);
    *param_2 = *puVar3;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    *param_2 = puVar4;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

